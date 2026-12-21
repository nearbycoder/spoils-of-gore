using System.IO; using System.Linq; using UnityEditor; using UnityEditor.Build; using UnityEditor.SceneManagement; using UnityEngine; using UnityEngine.Rendering; using UnityEngine.Rendering.Universal; using UnityEngine.UIElements;
namespace Spoils
{
    /// <summary>Creates every project asset from code, so the repo never holds a setting nobody can explain. Run from the menu or `tools/setup.sh`.</summary>
    public static class Setup
    {
        const string Dir = "Assets/Settings";
        [MenuItem("Spoils/Set up project")] public static void Run()
        {
            Directory.CreateDirectory(Dir); Directory.CreateDirectory("Assets/Scenes"); Directory.CreateDirectory("Assets/Resources/UI"); AssetDatabase.Refresh();
            var rd = Asset<UniversalRendererData>(Dir + "/Renderer.asset"); rd.postProcessData = AssetDatabase.LoadAssetAtPath<PostProcessData>("Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset"); rd.renderingMode = RenderingMode.Forward; EditorUtility.SetDirty(rd);
            var rp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(Dir + "/Pipeline.asset"); if (!rp) { rp = UniversalRenderPipelineAsset.Create(rd); AssetDatabase.CreateAsset(rp, Dir + "/Pipeline.asset"); }
            rp.supportsHDR = true; rp.msaaSampleCount = 4; rp.shadowDistance = 90; rp.shadowCascadeCount = 2; rp.supportsCameraDepthTexture = false; rp.supportsCameraOpaqueTexture = false; rp.colorGradingMode = ColorGradingMode.LowDynamicRange; var so = new SerializedObject(rp); so.FindProperty("m_MainLightShadowmapResolution").intValue = 2048; so.FindProperty("m_AdditionalLightsRenderingMode").intValue = 0; so.FindProperty("m_SoftShadowsSupported").boolValue = true; so.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(rp);
            GraphicsSettings.defaultRenderPipeline = rp; for (int i = 0; i < QualitySettings.names.Length; i++) { QualitySettings.SetQualityLevel(i); QualitySettings.renderPipeline = rp; }
            var vp = AssetDatabase.LoadAssetAtPath<VolumeProfile>(Dir + "/Look.asset"); if (vp) AssetDatabase.DeleteAsset(Dir + "/Look.asset"); vp = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(vp, Dir + "/Look.asset");
            T Fx<T>() where T : VolumeComponent { var c = vp.Add<T>(true); AssetDatabase.AddObjectToAsset(c, vp); return c; }
            var bl = Fx<Bloom>(); bl.threshold.value = 1.15f; bl.intensity.value = .55f; bl.scatter.value = .55f; bl.highQualityFiltering.value = false; var vg = Fx<Vignette>(); vg.intensity.value = .27f; vg.smoothness.value = .4f; vg.color.value = Color.black; var tm = Fx<Tonemapping>(); tm.mode.value = TonemappingMode.None; EditorUtility.SetDirty(vp);
            // UI Toolkit
            var ps = Asset<PanelSettings>("Assets/Resources/UI/Panel.asset"); ps.scaleMode = PanelScaleMode.ScaleWithScreenSize; ps.referenceResolution = new Vector2Int(1600, 900); ps.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight; ps.match = 1; ps.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>("Assets/Resources/UI/Spoils.tss"); EditorUtility.SetDirty(ps);
            // scene
            var sc = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); var g = new GameObject("Spoils of Gore"); g.AddComponent<Game>(); var v = new GameObject("Look").AddComponent<Volume>(); v.isGlobal = true; v.sharedProfile = vp; EditorSceneManager.SaveScene(sc, "Assets/Scenes/Spoils.unity"); EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/Spoils.unity", true) };
            // shaders are only ever found by name
            var gs = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset")[0]); var inc = gs.FindProperty("m_AlwaysIncludedShaders"); var have = Enumerable.Range(0, inc.arraySize).Select(i => inc.GetArrayElementAtIndex(i).objectReferenceValue).ToList();
            foreach (var guid in AssetDatabase.FindAssets("t:Shader", new[] { "Assets/Shaders" })) { var s = AssetDatabase.LoadAssetAtPath<Shader>(AssetDatabase.GUIDToAssetPath(guid)); if (have.Contains(s)) continue; inc.arraySize++; inc.GetArrayElementAtIndex(inc.arraySize - 1).objectReferenceValue = s; } gs.FindProperty("m_InstancingStripping").intValue = 2; gs.ApplyModifiedPropertiesWithoutUndo();
            // player
            PlayerSettings.companyName = "nearbycoder"; PlayerSettings.productName = "Spoils of Gore"; PlayerSettings.bundleVersion = Game.Version; PlayerSettings.colorSpace = ColorSpace.Linear; PlayerSettings.runInBackground = true;
            foreach (var t in new[] { NamedBuildTarget.Standalone, NamedBuildTarget.Android, NamedBuildTarget.iOS, NamedBuildTarget.WebGL }) { PlayerSettings.SetApplicationIdentifier(t, "com.nearbycoder.spoilsofgore"); PlayerSettings.SetManagedStrippingLevel(t, ManagedStrippingLevel.Medium); }
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation; PlayerSettings.allowedAutorotateToPortrait = PlayerSettings.allowedAutorotateToPortraitUpsideDown = false; PlayerSettings.allowedAutorotateToLandscapeLeft = PlayerSettings.allowedAutorotateToLandscapeRight = true; PlayerSettings.statusBarHidden = true;
            PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow; PlayerSettings.resizableWindow = true; PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26; PlayerSettings.iOS.targetOSVersionString = "15.0"; PlayerSettings.iOS.appleDeveloperTeamID = ""; PlayerSettings.SplashScreen.show = true; PlayerSettings.SplashScreen.backgroundColor = new Color(.055f, .05f, .065f); PlayerSettings.SplashScreen.unityLogoStyle = PlayerSettings.SplashScreen.UnityLogoStyle.LightOnDark; PlayerSettings.SplashScreen.showUnityLogo = false; PlayerSettings.SplashScreen.show = false;
            var ic = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Icon/appicon.png"); if (ic) PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { ic }, IconKind.Any);
            var ps2 = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]); ps2.FindProperty("activeInputHandler").intValue = 1; ps2.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets(); Debug.Log("Setup complete");
        }
        static T Asset<T>(string p) where T : ScriptableObject { var a = AssetDatabase.LoadAssetAtPath<T>(p); if (!a) { a = ScriptableObject.CreateInstance<T>(); AssetDatabase.CreateAsset(a, p); } return a; }
    }
}
