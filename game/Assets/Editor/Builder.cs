using System; using System.IO; using UnityEditor; using UnityEditor.Build; using UnityEditor.Build.Reporting; using UnityEngine; using UnityEngine.Rendering;
namespace Spoils
{
    /// <summary>One method per platform: `-executeMethod Spoils.Builder.Web` and friends. See tools/build.sh.</summary>
    public static class Builder
    {
        static string Out => Path.GetFullPath(Path.Combine(Application.dataPath, "../../builds"));
        static void Go(BuildTarget t, string path, BuildOptions o = BuildOptions.None)
        {
            // Stores and installers compare these, so they always follow Game.Version: 1.2.3 is build 10203.
            var v = Version.Parse(Game.Version); PlayerSettings.bundleVersion = Game.Version; PlayerSettings.Android.bundleVersionCode = v.Major * 10000 + v.Minor * 100 + v.Build; PlayerSettings.macOS.buildNumber = PlayerSettings.iOS.buildNumber = PlayerSettings.Android.bundleVersionCode.ToString();
            Directory.CreateDirectory(Path.GetDirectoryName(Path.Combine(Out, path))); var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { "Assets/Scenes/Spoils.unity" }, target = t, targetGroup = BuildPipeline.GetBuildTargetGroup(t), locationPathName = Path.Combine(Out, path), options = o });
            Debug.Log($"BUILD {t} {r.summary.result} {r.summary.totalSize / 1048576f:0.0} MB in {r.summary.totalTime.TotalSeconds:0}s, {r.summary.totalErrors} errors"); if (r.summary.result != BuildResult.Succeeded) { if (Application.isBatchMode) EditorApplication.Exit(1); else throw new Exception("build failed"); }
        }
        static void Mono(bool on) => PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, on ? ScriptingImplementation.Mono2x : ScriptingImplementation.IL2CPP);
        public static void Test() { Mono(true); Go(BuildTarget.StandaloneOSX, "test/Spoils.app", BuildOptions.Development); }
        public static void Mac() { Mono(true); UnityEditor.OSXStandalone.UserBuildSettings.architecture = UnityEditor.Build.OSArchitecture.x64ARM64; Go(BuildTarget.StandaloneOSX, "mac/Spoils of Gore.app"); }
        public static void Windows() { Mono(true); Go(BuildTarget.StandaloneWindows64, "windows/SpoilsOfGore/SpoilsOfGore.exe"); }
        public static void Linux() { Mono(true); Go(BuildTarget.StandaloneLinux64, "linux/SpoilsOfGore/SpoilsOfGore.x86_64"); }
        public static void Web()
        {
            PlayerSettings.WebGL.template = "PROJECT:Spoils"; PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip; PlayerSettings.WebGL.decompressionFallback = true; PlayerSettings.WebGL.dataCaching = true; PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly; PlayerSettings.WebGL.nameFilesAsHashes = false; PlayerSettings.WebGL.initialMemorySize = 128; PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.WebGL, Il2CppCodeGeneration.OptimizeSize);
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.WebGL, false); PlayerSettings.SetGraphicsAPIs(BuildTarget.WebGL, new[] { GraphicsDeviceType.OpenGLES3 }); Go(BuildTarget.WebGL, "web");
        }
        public static void Android()
        {
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP); PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7; EditorUserBuildSettings.buildAppBundle = false;
            string ks = Environment.GetEnvironmentVariable("SPOILS_KEYSTORE"); if (!string.IsNullOrEmpty(ks)) { PlayerSettings.Android.useCustomKeystore = true; PlayerSettings.Android.keystoreName = ks; PlayerSettings.Android.keystorePass = PlayerSettings.Android.keyaliasPass = Environment.GetEnvironmentVariable("SPOILS_KEYSTORE_PASS"); PlayerSettings.Android.keyaliasName = "spoils"; }
            try { Go(BuildTarget.Android, "android/SpoilsOfGore.apk"); } finally { PlayerSettings.Android.useCustomKeystore = false; PlayerSettings.Android.keystoreName = PlayerSettings.Android.keyaliasName = ""; AssetDatabase.SaveAssets(); }
        }
        public static void IOS() { PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK; PlayerSettings.iOS.appleEnableAutomaticSigning = false; Go(BuildTarget.iOS, "ios/xcode"); }
        public static void IOSSim() { PlayerSettings.iOS.sdkVersion = iOSSdkVersion.SimulatorSDK; Go(BuildTarget.iOS, "ios-sim/xcode"); PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK; }
    }
}
