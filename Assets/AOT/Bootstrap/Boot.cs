using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;
using YooAsset;
using HybridCLR;

/// <summary>
/// 项目启动器
/// 主要负责热更新资源的加载与场景的调用
/// </summary>
public sealed class Boot : MonoBehaviour
{
    private static Boot instance;

    public static Boot Instance => instance;

    private bool isLoadingScene;

    public const string BeginSceneLocation = "Scenes_BeginScene";
    public const string GameSceneLocation = "Scenes_GameScene";

    private const string PackageName = "GamePackage";
    private const string DllLocation = "Code_HotUpdate.dll";

    private ResourcePackage package;
    private SceneHandle activeSceneHandle;

    public Action BeforeSceneLoad { get; set; }

    private void Awake()
    {
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private IEnumerator Start()
    {
        // 初始化 YooAssets
        YooAssets.Initialize();
        package = YooAssets.CreatePackage(PackageName);

        // 根据不同的运行模式，创建不同的初始化参数
#if UNITY_EDITOR
        var result = EditorSimulateBuildInvoker.Build(PackageName, (int)EBundleType.VirtualAssetBundle);
        var fileSystem = FileSystemParameters
            .CreateDefaultEditorFileSystemParameters(result.PackageRootDirectory);
        var options = new EditorSimulateModeOptions
        {
            EditorFileSystemParameters = fileSystem
        };
#else
        var fileSystem = FileSystemParameters.CreateDefaultBuiltinFileSystemParameters();
        var options = new OfflinePlayModeOptions
        {
            BuiltinFileSystemParameters = fileSystem
        };
#endif
        var initialize = package.InitializePackageAsync(options);
        yield return initialize;

        var version = package.RequestPackageVersionAsync();
        yield return version;

        var manifest = package.LoadPackageManifestAsync(new LoadPackageManifestOptions(version.PackageVersion, 60));
        yield return manifest;

        Debug.Log($"[Boot] Package ready: {PackageName}, " + $"version={version.PackageVersion}");

#if !UNITY_EDITOR
        yield return LoadAotMetadata(package);
#endif

        var dllHandle = package.LoadAssetAsync<TextAsset>(DllLocation);

        yield return dllHandle;

        Assembly hotAssembly;

#if UNITY_EDITOR
        hotAssembly = AppDomain.CurrentDomain.GetAssemblies().First(x => x.GetName().Name == "HotUpdate");
#else
        TextAsset dllAsset = dllHandle.GetAssetObject<TextAsset>();

        hotAssembly = Assembly.Load(dllAsset.bytes);
#endif

        dllHandle.Release();

        hotAssembly
            .GetType("HotUpdate.Entry")
            .GetMethod("Run", BindingFlags.Public | BindingFlags.Static)
            .Invoke(null, null);

        yield return LoadSceneRoutine(BeginSceneLocation);
    }

    private void OnDestroy()
    {
        BeforeSceneLoad = null;
        instance = null;
    }

    private IEnumerator LoadAotMetadata(ResourcePackage package)
    {
        foreach (string dllName in AOTGenericReferences.PatchedAOTAssemblyList)
        {
            string location = $"Code_{dllName}";

            var handle = package.LoadAssetAsync<TextAsset>(location);

            yield return handle;

            TextAsset metadataAsset = handle.GetAssetObject<TextAsset>();

            RuntimeApi.LoadMetadataForAOTAssembly(metadataAsset.bytes, HomologousImageMode.SuperSet);

            handle.Release();

            Debug.Log($"[Boot] Loaded metadata: {dllName}");
        }
    }

    public void LoadScene(string location)
    {
        if (isLoadingScene) return;

        Time.timeScale = 1f;
        BeforeSceneLoad?.Invoke();

        StartCoroutine(LoadSceneRoutine(location));
    }

    private IEnumerator LoadSceneRoutine(string location)
    {
        isLoadingScene = true;

        SceneHandle previousSceneHandle = activeSceneHandle;
        SceneHandle nextSceneHandle = package.LoadSceneAsync(location, LoadSceneMode.Single);

        yield return nextSceneHandle;

        if (nextSceneHandle.Status != EOperationStatus.Succeeded)
        {
            Debug.LogError($"[Boot] Scene load failed: {location}\n" + nextSceneHandle.Error);

            nextSceneHandle.Release();
            isLoadingScene = false;
            yield break;
        }

        activeSceneHandle = nextSceneHandle;
        previousSceneHandle?.Release();

        isLoadingScene = false;

        Debug.Log($"[Boot] Scene loaded: {nextSceneHandle.SceneName}");
    }
}
