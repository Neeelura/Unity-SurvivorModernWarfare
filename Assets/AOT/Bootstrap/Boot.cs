using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;
using YooAsset;
using HybridCLR;

#if UNITY_EDITOR
using YooAsset.Editor;
#endif

public sealed class Boot : MonoBehaviour
{
    private const string PackageName = "GamePackage";
    private const string DllLocation = "Code_HotUpdate.dll";
    private const string BeginSceneLocation = "Scenes_BeginScene";

    private SceneHandle activeSceneHandle;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    private IEnumerator Start()
    {
        YooAssets.Initialize();

        ResourcePackage package = YooAssets.CreatePackage(PackageName);

#if UNITY_EDITOR
        var result = EditorSimulateBuildInvoker.Build(PackageName, (int)EBundleType.VirtualAssetBundle);
        var fileSystem = FileSystemParameters
            .CreateDefaultEditorFileSystemParameters(result.PackageRootDirectory);
        var options = new EditorSimulateModeOptions
        {
            EditorFileSystemParameters = fileSystem
        };
#else
        var fileSystem = FileSystemParameters
            .CreateDefaultBuiltinFileSystemParameters();
        var options = new OfflinePlayModeOptions
        {
            BuiltinFileSystemParameters = fileSystem
        };
#endif

        var initialize = package.InitializePackageAsync(options);
        yield return initialize;

        var version = package.RequestPackageVersionAsync();
        yield return version;

        var manifest = package.LoadPackageManifestAsync(
            new LoadPackageManifestOptions(version.PackageVersion, 60));
        yield return manifest;

        Debug.Log(
            $"[Boot] Package ready: {PackageName}, " + $"version={version.PackageVersion}");

#if !UNITY_EDITOR
        yield return LoadAotMetadata(package);
#endif

        var dllHandle = package.LoadAssetAsync<TextAsset>(DllLocation);

        yield return dllHandle;

        Assembly hotAssembly;

#if UNITY_EDITOR
        hotAssembly = AppDomain.CurrentDomain.GetAssemblies()
            .First(x => x.GetName().Name == "HotUpdate");
#else
        TextAsset dllAsset =
            dllHandle.GetAssetObject<TextAsset>();

        hotAssembly = Assembly.Load(dllAsset.bytes);
#endif

        dllHandle.Release();

        hotAssembly
            .GetType("HotUpdate.Entry")
            .GetMethod("Run", BindingFlags.Public | BindingFlags.Static)
            .Invoke(null, null);

        activeSceneHandle = package.LoadSceneAsync(BeginSceneLocation, LoadSceneMode.Single);
        yield return activeSceneHandle;

        Debug.Log($"[Boot] Scene loaded: {activeSceneHandle.SceneName}");
    }

    private IEnumerator LoadAotMetadata(
        ResourcePackage package)
    {
        foreach (string dllName in AOTGenericReferences.PatchedAOTAssemblyList)
        {
            string location = $"Code_{dllName}";

            var handle = package.LoadAssetAsync<TextAsset>(location);

            yield return handle;

            TextAsset metadataAsset = handle.GetAssetObject<TextAsset>();

            RuntimeApi.LoadMetadataForAOTAssembly(
                metadataAsset.bytes,
                HomologousImageMode.SuperSet);

            handle.Release();

            Debug.Log($"[Boot] Loaded metadata: {dllName}");
        }
    }
}
