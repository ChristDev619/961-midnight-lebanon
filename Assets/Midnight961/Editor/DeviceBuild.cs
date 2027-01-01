using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

namespace Midnight961.Editor
{
    public static class DeviceBuild
    {
        [MenuItem("961/Phase 0/Build development APK")]
        public static void Android() => Build(BuildTarget.Android);

        [MenuItem("961/Phase 0/Export development Xcode project")]
        public static void Ios() => Build(BuildTarget.iOS);

        private static void Build(BuildTarget target)
        {
            Foundation.Validate();
            var android = target == BuildTarget.Android;
            var platform = android ? NamedBuildTarget.Android : NamedBuildTarget.iOS;
            if (!BuildPipeline.IsBuildTargetSupported(BuildPipeline.GetBuildTargetGroup(target), target) ||
                EditorUserBuildSettings.activeBuildTarget != target)
                throw new BuildFailedException($"Install {target} Build Support and switch to {target} first.");

            if (PlayerSettings.GetScriptingBackend(platform) != ScriptingImplementation.IL2CPP)
                throw new BuildFailedException("Expected IL2CPP.");
            if (android && PlayerSettings.Android.targetArchitectures != AndroidArchitecture.ARM64)
                throw new BuildFailedException("Expected ARM64 Android build.");
            var expected = android ? new[] { GraphicsDeviceType.Vulkan, GraphicsDeviceType.OpenGLES3 }
                : new[] { GraphicsDeviceType.Metal };
            if (!PlayerSettings.GetGraphicsAPIs(target).SequenceEqual(expected))
                throw new BuildFailedException($"Check graphics APIs for {target}. Expected {string.Join(", ", expected)}.");

            string path = Path.Combine("Builds", target.ToString(), DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff"));
            if (Directory.Exists(path)) throw new BuildFailedException("Build directory already exists.");
            Directory.CreateDirectory(path);
            string output = Path.Combine(path, android ? "Midnight961.apk" : "Xcode");
            bool previousBundle = android && EditorUserBuildSettings.buildAppBundle;
            bool previousExport = android && EditorUserBuildSettings.exportAsGoogleAndroidProject;
            try
            {
                if (android)
                {
                    EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
                    EditorUserBuildSettings.buildAppBundle = false;
                }
                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { Foundation.BootPath },
                    target = target,
                    locationPathName = output,
                    options = BuildOptions.Development | BuildOptions.StrictMode
                });
                if (report.summary.result != BuildResult.Succeeded)
                    throw new BuildFailedException($"Build {report.summary.result}. See the editor log.");
                Debug.Log($"[961] Development output at {output}");
            }
            finally
            {
                if (android)
                {
                    EditorUserBuildSettings.buildAppBundle = previousBundle;
                    EditorUserBuildSettings.exportAsGoogleAndroidProject = previousExport;
                }
            }
        }
    }
}
