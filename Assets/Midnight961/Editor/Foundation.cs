using System;
using System.IO;
using System.Linq;
using Midnight961.Rules;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;

namespace Midnight961.Editor
{
    public static class Foundation
    {
        public const string BootPath = "Assets/Midnight961/Scenes/Boot.unity";
        public const string EditorVersion = "6000.3.31f1";
        private const string Folder = "Assets/Midnight961/Data";
        private const string RenderPath = Folder + "/CoastForward.asset";

        [InitializeOnLoadMethod]
        private static void FirstImport()
        {
            if (Application.isBatchMode || Application.unityVersion != EditorVersion) return;
            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode || GraphicsSettings.defaultRenderPipeline) return;
                if (File.Exists(BootPath) && !File.Exists(RenderPath)) Configure();
            };
        }

        [MenuItem("961/Phase 0/Configure and verify")]
        public static void Configure()
        {
            Require(Application.unityVersion == EditorVersion, $"Use Unity {EditorVersion}.");
            Require(!EditorApplication.isPlayingOrWillChangePlaymode, "Exit Play Mode before configuration.");
            Require(QualitySettings.names.SequenceEqual(new[] { "Coast 30", "Coast 60" }),
                "The two Coast quality tiers must be in their original order.");
            if (!AssetDatabase.IsValidFolder(Folder))
                AssetDatabase.CreateFolder("Assets/Midnight961", "Data");

            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RenderPath);
            if (!renderer)
            {
                Require(!File.Exists(RenderPath), "Inspect unreadable renderer before continuing.");
                renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                renderer.renderingMode = RenderingMode.Forward;
                AssetDatabase.CreateAsset(renderer, RenderPath);
                ResourceReloader.ReloadAllNullIn(renderer, "Packages/com.unity.render-pipelines.universal");
                EditorUtility.SetDirty(renderer);
            }

            var low = Pipeline("Coast30", renderer, 0.8f, 28, 1);
            var high = Pipeline("Coast60", renderer, 1f, 50, 2);
            GraphicsSettings.defaultRenderPipeline = low;
            var quality = new SerializedObject(QualitySettings.GetQualitySettings());
            var tiers = quality.FindProperty("m_QualitySettings");
            tiers.GetArrayElementAtIndex(0).FindPropertyRelative("customRenderPipeline").objectReferenceValue = low;
            tiers.GetArrayElementAtIndex(1).FindPropertyRelative("customRenderPipeline").objectReferenceValue = high;
            quality.ApplyModifiedPropertiesWithoutUndo();
            PlayerSettings.stripUnusedMeshComponents = false;
            EditorSettings.serializationMode = SerializationMode.ForceText;
            AssetDatabase.SaveAssets();
            Validate();
            Debug.Log("[961] Configuration verified. Open Boot and press Play.");
        }

        private static UniversalRenderPipelineAsset Pipeline(string name, UniversalRendererData renderer,
            float scale, float distance, int msaa)
        {
            string path = $"{Folder}/{name}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(path);
            if (asset) return asset;
            Require(!File.Exists(path), $"Check asset type at {path}.");
            asset = UniversalRenderPipelineAsset.Create(renderer);
            asset.renderScale = scale;
            asset.supportsHDR = false;
            asset.shadowDistance = distance;
            asset.msaaSampleCount = msaa;
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        [MenuItem("961/Phase 0/Verify only")]
        public static void Validate()
        {
            Require(Application.unityVersion == EditorVersion, "Unexpected Unity version.");
            Require(File.Exists("Packages/packages-lock.json"), "Package Manager has not written the lockfile.");
            var packages = PackageInfo.GetAllRegisteredPackages().ToDictionary(p => p.name, p => p.version);
            void Package(string name, string version = null)
            {
                Require(packages.TryGetValue("com.unity." + name, out string actual), $"Missing {name}.");
                Require(version == null || version == actual, $"{name} resolved to {actual}, expected {version}.");
                Debug.Log($"[961] {name} {actual}");
            }
            Package("inputsystem", "1.20.2");
            Package("cinemachine", "3.1.8");
            Package("splines", "2.9.2");
            Package("addressables", "2.10.4");
            Package("render-pipelines.universal");
            Package("test-framework");
            Package("ugui");
#if !ENABLE_INPUT_SYSTEM
            throw new InvalidOperationException("Enable the Input System package in Player Settings and restart.");
#else
            Require(PlayerSettings.defaultInterfaceOrientation == UIOrientation.AutoRotation &&
                PlayerSettings.allowedAutorotateToLandscapeLeft && PlayerSettings.allowedAutorotateToLandscapeRight &&
                !PlayerSettings.allowedAutorotateToPortrait && !PlayerSettings.allowedAutorotateToPortraitUpsideDown,
                "Enable the two landscape orientations only.");
            Require(!PlayerSettings.stripUnusedMeshComponents, "Disable Optimize Mesh Data for this patch.");
            Require(EditorSettings.serializationMode == SerializationMode.ForceText, "Enable Force Text.");
            Require(Mathf.Abs(Time.fixedDeltaTime - MobileBudget.StepSeconds) < 0.000001f, "Use a 60 Hz fixed step.");
            Require(GraphicsSettings.defaultRenderPipeline is UniversalRenderPipelineAsset, "Configure URP.");
            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RenderPath);
            Require(renderer && renderer.renderingMode == RenderingMode.Forward, "Expected the Forward renderer.");
            for (int i = 0; i < 2; ++i)
            {
                var pipeline = QualitySettings.GetRenderPipelineAssetAt(i) as UniversalRenderPipelineAsset;
                Require(pipeline && pipeline.name == "Coast" + MobileBudget.FrameCap(i), $"Unexpected pipeline on tier {i}.");
                var list = new SerializedObject(pipeline).FindProperty("m_RendererDataList");
                Require(list != null && list.arraySize > 0 && list.GetArrayElementAtIndex(0).objectReferenceValue == renderer,
                    $"Renderer is missing from {pipeline.name}.");
            }
            var first = EditorBuildSettings.scenes.FirstOrDefault(s => s.enabled);
            Require(first != null && first.path == BootPath && AssetDatabase.LoadAssetAtPath<SceneAsset>(BootPath),
                "Boot must be the first enabled build scene.");
            var dependencies = AssetDatabase.GetDependencies(BootPath);
            Require(dependencies.Contains("Assets/Midnight961/Runtime/Bootstrap/GameBoot.cs") &&
                dependencies.Contains("Assets/Midnight961/Art/Jounieh.jpg"), "Boot script or backdrop missing.");
#endif
        }

        private static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException("[961] " + message);
        }
    }
}
