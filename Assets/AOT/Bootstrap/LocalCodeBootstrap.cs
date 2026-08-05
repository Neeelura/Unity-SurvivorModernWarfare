using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using UnityEngine;
using YooAsset;
using HybridCLR;

#if UNITY_EDITOR
using YooAsset.Editor;
#endif

public sealed class LocalCodeBootstrap : MonoBehaviour
{
    private const string PackageName = "CodePackage";
    private const string DllLocation =
        "Assets/HotUpdateAssets/HotUpdate.dll.bytes";

    private IEnumerator Start()
    {
        YooAssets.Initialize();

        if (!YooAssets.TryGetPackage(PackageName, out var package))
            package = YooAssets.CreatePackage(PackageName);

#if UNITY_EDITOR
        var result = EditorSimulateBuildInvoker.Build(
            PackageName, (int)EBundleType.VirtualRawBundle);
        var fileSystem = FileSystemParameters
            .CreateDefaultEditorFileSystemParameters(
                result.PackageRootDirectory);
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
        RequireSuccess(initialize.Status, initialize.Error);

        var version = package.RequestPackageVersionAsync();
        yield return version;
        RequireSuccess(version.Status, version.Error);

        var manifest = package.LoadPackageManifestAsync(
            new LoadPackageManifestOptions(version.PackageVersion, 60));
        yield return manifest;
        RequireSuccess(manifest.Status, manifest.Error);

#if !UNITY_EDITOR
yield return LoadAotMetadata(package);
#endif

        var handle = package.LoadAssetAsync<RawFileObject>(DllLocation);
        yield return handle;
        RequireSuccess(handle.Status, handle.Error);

#if UNITY_EDITOR
        Assembly hotAssembly = AppDomain.CurrentDomain.GetAssemblies()
            .FirstOrDefault(x => x.GetName().Name == "HotUpdate");
#else
        byte[] dllBytes =
            handle.GetAssetObject<RawFileObject>().GetBytes();
        Assembly hotAssembly = Assembly.Load(dllBytes);
        dllBytes = null;
#endif

        handle.Release();

        Type entryType = hotAssembly?.GetType("HotUpdate.Entry");
        MethodInfo runMethod = entryType?.GetMethod(
            "Run", BindingFlags.Public | BindingFlags.Static);

        if (runMethod == null)
            throw new MissingMethodException("HotUpdate.Entry.Run");

        runMethod.Invoke(null, null);
    }

    private static void RequireSuccess(
        EOperationStatus status, string error)
    {
        if (status != EOperationStatus.Succeeded)
            throw new InvalidOperationException(error);
    }

    private IEnumerator LoadAotMetadata(ResourcePackage package)
    {
        const string root =
            "Assets/HotUpdateAssets/AOTMetadata/";

        foreach (string dllName
                 in AOTGenericReferences.PatchedAOTAssemblyList)
        {
            string location = $"{root}{dllName}.bytes";
            var handle =
                package.LoadAssetAsync<RawFileObject>(location);

            yield return handle;
            RequireSuccess(handle.Status, handle.Error);

            byte[] dllBytes = handle
                .GetAssetObject<RawFileObject>()
                .GetBytes();

            LoadImageErrorCode result =
                RuntimeApi.LoadMetadataForAOTAssembly(
                    dllBytes,
                    HomologousImageMode.SuperSet);

            handle.Release();
            dllBytes = null;

            if (result != LoadImageErrorCode.OK)
            {
                throw new InvalidOperationException(
                    $"Load AOT metadata failed: " +
                    $"{dllName}, result={result}");
            }

            Debug.Log(
                $"[AOTMetadata] Loaded {dllName}: {result}");
        }
    }
}
