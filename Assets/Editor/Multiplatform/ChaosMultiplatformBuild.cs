#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.PackageManager;
using UnityEngine;

public static class ChaosMultiplatformBuild
{
    private const string ProfileArgument = "-chaosProfile";
    private const string OutputArgument = "-releaseOutputPath";
    private const string ForeignDefine = "CHAOS_PLATFORM_FOREIGN";
    private const string ExcludedSdkBundle = "chaos-platform-excluded";

    private static readonly string[] ProfileDefines =
    {
        ForeignDefine,
        "CHAOS_PLATFORM_NEUTRAL",
        "CHAOS_PLATFORM_CRAZYGAMES",
        "CHAOS_PLATFORM_PLAYGAMA",
        "CHAOS_PLATFORM_GAMEPIX",
        "CHAOS_PLATFORM_GAMEMONETIZE"
    };

    public static void EmbedPlaygamaPackage()
    {
        var exitCode = 1;
        try
        {
            var request = Client.Embed("com.playgama.bridge");
            while (!request.IsCompleted)
                Thread.Sleep(100);
            if (request.Status != StatusCode.Success)
                throw new InvalidOperationException(request.Error?.message ?? "Playgama package embed failed.");

            var installType = Type.GetType("Playgama.Editor.InstallFilesWindow, Playgama.Bridge.Editor");
            var installMethod = installType?.GetMethod(
                "InstallAllSilently",
                BindingFlags.Public | BindingFlags.Static);
            if (installMethod == null)
                throw new MissingMethodException("Playgama template installer was not found.");
            installMethod.Invoke(null, null);
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            exitCode = 0;
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
        finally
        {
            if (Application.isBatchMode)
                EditorApplication.Exit(exitCode);
        }
    }

    public static void ConfigureFromCommandLine()
    {
        var exitCode = 1;
        try
        {
            var profile = ReadArgument(ProfileArgument);
            Configure(profile);
            exitCode = 0;
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
        finally
        {
            if (Application.isBatchMode)
                EditorApplication.Exit(exitCode);
        }
    }

    public static void BuildStandardFromCommandLine()
    {
        var profile = ReadArgument(ProfileArgument);
        RequireConfiguredProfile(profile);
        if (profile is not ("neutral" or "playgama" or "gamemonetize"))
            throw new ArgumentException($"{profile} is not a standard WebGL profile.");
        if (profile == "gamemonetize")
            RequireGameMonetizeUnconfigured();
        ReleaseWebGlBuild.Build();
    }

#if CHAOS_PLATFORM_CRAZYGAMES
    public static void BuildCrazyGamesFromCommandLine()
    {
        var exitCode = 1;
        try
        {
            RequireConfiguredProfile("crazygames");
            new CrazyGames.Builder().DoReleaseBuild(
                new CrazyGames.AdditionalBuildOptions { supportsMobile = true });
            var reportPath = Path.Combine(
                "Builds",
                "CrazyGamesRelease",
                "crazygames_build_report.json");
            if (!File.Exists(reportPath))
                throw new FileNotFoundException("CrazyGames Custom Build did not produce its release report.", reportPath);
            exitCode = 0;
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
        finally
        {
            if (Application.isBatchMode)
                EditorApplication.Exit(exitCode);
        }
    }
#endif

#if CHAOS_PLATFORM_GAMEPIX
    public static void BuildGamePixFromCommandLine()
    {
        var exitCode = 1;
        try
        {
            RequireConfiguredProfile("gamepix");
            var output = Path.GetFullPath(ReadArgument(OutputArgument));
            GamePix.Editor.UnityConfigurator.SetWebGLSettings(
                safeMode: true,
                GamePix.Editor.AssetsCompression.NoOverride);
            RequireNeutralTemplate();
            PlayerSettings.WebGL.template = "PROJECT:ChaosNeutral";
            AssetDatabase.SaveAssets();
            var succeeded = GamePix.Editor.Builder.BuildArchive(
                output,
                GamePix.Editor.AssetsCompression.NoOverride,
                GamePix.Editor.DataFileCompression.Uncompressed,
                autoRunPlayer: false);
            if (!succeeded)
                throw new InvalidOperationException("GamePix 6.3 builder reported failure.");
            exitCode = 0;
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
        finally
        {
            if (Application.isBatchMode)
                EditorApplication.Exit(exitCode);
        }
    }
#endif

    private static void Configure(string profile)
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL &&
            !EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL))
            throw new InvalidOperationException("Could not select the WebGL build target.");

        var defines = new HashSet<string>(
            PlayerSettings.GetScriptingDefineSymbols(NamedBuildTarget.WebGL)
                .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries));
        foreach (var known in ProfileDefines)
            defines.Remove(known);

        switch (profile)
        {
            case "yandex":
                PlayerSettings.WebGL.template = "PROJECT:Yandex";
                break;
            case "neutral":
                AddProfileDefines(defines, "CHAOS_PLATFORM_NEUTRAL");
                RequireNeutralTemplate();
                PlayerSettings.WebGL.template = "PROJECT:ChaosNeutral";
                break;
            case "crazygames":
                AddProfileDefines(defines, "CHAOS_PLATFORM_CRAZYGAMES");
                PlayerSettings.WebGL.template = "APPLICATION:Default";
                break;
            case "playgama":
                AddProfileDefines(defines, "CHAOS_PLATFORM_PLAYGAMA");
                RequireFile("Assets/WebGLTemplates/Bridge/index.html");
                RequireFile("Assets/WebGLTemplates/Bridge/playgama-bridge-config.json");
                PlayerSettings.WebGL.template = "PROJECT:Bridge";
                break;
            case "gamepix":
                AddProfileDefines(defines, "CHAOS_PLATFORM_GAMEPIX");
                RequireNeutralTemplate();
                PlayerSettings.WebGL.template = "PROJECT:ChaosNeutral";
                break;
            case "gamemonetize":
                AddProfileDefines(defines, "CHAOS_PLATFORM_GAMEMONETIZE");
                RequireNeutralTemplate();
                PlayerSettings.WebGL.template = "PROJECT:ChaosNeutral";
                RequireGameMonetizeUnconfigured();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(profile), profile, "Unknown platform profile.");
        }

        PlayerSettings.SetScriptingDefineSymbols(
            NamedBuildTarget.WebGL,
            string.Join(";", defines.OrderBy(value => value, StringComparer.Ordinal)));
        ConfigureCommonReleaseSettings(profile);
        ConfigureCrazyResources(profile == "crazygames");
        AssetDatabase.SaveAssets();
        Debug.Log($"Configured Chaos Arena profile: {profile}");
    }

    private static void ConfigureCommonReleaseSettings(string profile)
    {
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Brotli;
        PlayerSettings.WebGL.decompressionFallback =
            string.Equals(profile, "playgama", StringComparison.Ordinal);
        PlayerSettings.WebGL.dataCaching = true;
        PlayerSettings.WebGL.debugSymbolMode = WebGLDebugSymbolMode.Off;
        PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
        PlayerSettings.stripEngineCode = true;
        PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, ManagedStrippingLevel.Low);
    }

    private static void ConfigureCrazyResources(bool included)
    {
        SetAssetBundleExclusion("Assets/CrazySDK/Resources/CrazyGamesSettings.asset", included);
        SetAssetBundleExclusion("Assets/CrazySDK/Resources/CrazyBanner.prefab", included);
    }

    private static void SetAssetBundleExclusion(string path, bool included)
    {
        var importer = AssetImporter.GetAtPath(path);
        if (importer == null)
            throw new FileNotFoundException("SDK resource importer is missing.", path);
        importer.SetAssetBundleNameAndVariant(included ? string.Empty : ExcludedSdkBundle, string.Empty);
    }

    private static void AddProfileDefines(ISet<string> defines, string profileDefine)
    {
        defines.Add(ForeignDefine);
        defines.Add(profileDefine);
    }

    private static void RequireConfiguredProfile(string profile)
    {
        var define = profile switch
        {
            "neutral" => "CHAOS_PLATFORM_NEUTRAL",
            "crazygames" => "CHAOS_PLATFORM_CRAZYGAMES",
            "playgama" => "CHAOS_PLATFORM_PLAYGAMA",
            "gamepix" => "CHAOS_PLATFORM_GAMEPIX",
            "gamemonetize" => "CHAOS_PLATFORM_GAMEMONETIZE",
            _ => throw new ArgumentOutOfRangeException(nameof(profile), profile, null)
        };
        var symbols = PlayerSettings.GetScriptingDefineSymbols(NamedBuildTarget.WebGL)
            .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
        if (!symbols.Contains(ForeignDefine) || !symbols.Contains(define))
            throw new InvalidOperationException($"Profile {profile} is not the active compiled source profile.");
    }

    private static void RequireGameMonetizeUnconfigured()
    {
        if (File.Exists("Assets/Resources/Platform/GameMonetizeGameId.txt"))
            throw new InvalidOperationException(
                "This local wave permits only LOCAL_UNCONFIGURED_NOT_UPLOADABLE GameMonetize builds.");
    }

    private static void RequireFile(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException("Required profile file is missing.", path);
    }

    private static void RequireNeutralTemplate()
    {
        RequireFile("Assets/WebGLTemplates/ChaosNeutral/index.html");
    }

    private static string ReadArgument(string name)
    {
        var arguments = Environment.GetCommandLineArgs();
        for (var index = 0; index + 1 < arguments.Length; index++)
            if (string.Equals(arguments[index], name, StringComparison.Ordinal))
                return arguments[index + 1].Trim().ToLowerInvariant();
        throw new ArgumentException($"Missing command-line argument: {name}");
    }
}
#endif
