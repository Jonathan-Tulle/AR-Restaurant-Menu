using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace ARMenu.EditorTools
{
    public static class URPSetupTool
    {
        private const string SettingsDir = "Assets/Settings";
        private const string RendererPath = "Assets/Settings/URP_ARMenu_Renderer.asset";
        private const string UrpAssetPath = "Assets/Settings/URP_ARMenu_PipelineAsset.asset";
        private const string BurgerModelPath = "Assets/Models/Food_01_Burger.fbx";

        [MenuItem("ARMenu/Upgrade & Configure URP")]
        public static void ConfigureURPAndRebuildScene()
        {
            if (!AssetDatabase.IsValidFolder(SettingsDir))
            {
                AssetDatabase.CreateFolder("Assets", "Settings");
            }

            // 1. Load or create UniversalRendererData
            UniversalRendererData rendererData = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererPath);
            if (rendererData == null)
            {
                rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
                PostProcessData ppData = AssetDatabase.LoadAssetAtPath<PostProcessData>(
                    "Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset");
                if (ppData != null)
                {
                    rendererData.postProcessData = ppData;
                }
                AssetDatabase.CreateAsset(rendererData, RendererPath);
            }

            // 2. Load or create UniversalRenderPipelineAsset
            UniversalRenderPipelineAsset urpAsset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(UrpAssetPath);
            if (urpAsset == null)
            {
                urpAsset = UniversalRenderPipelineAsset.Create(rendererData);
                urpAsset.shadowDistance = 15f; // Optimal for tabletop AR
                AssetDatabase.CreateAsset(urpAsset, UrpAssetPath);
            }

            // 3. Assign to GraphicsSettings & all QualitySettings levels
            GraphicsSettings.defaultRenderPipeline = urpAsset;

            int originalLevel = QualitySettings.GetQualityLevel();
            int levelCount = QualitySettings.names.Length;
            for (int i = 0; i < levelCount; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = urpAsset;
            }
            QualitySettings.SetQualityLevel(originalLevel, false);

            AssetDatabase.SaveAssets();

            // 4. Reimport Food_01_Burger.fbx so embedded materials resolve to URP/Lit
            if (File.Exists(BurgerModelPath))
            {
                AssetDatabase.ImportAsset(BurgerModelPath, ImportAssetOptions.ForceUpdate);
            }

            // 5. Rebuild MainARScene cleanly under URP
            ARMenuSceneSetup.BuildFoundationScene();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[URPSetupTool] SUCCESS: Proyek berhasil di-upgrade ke URP 17.5.0 dan MainARScene diperbarui!");
        }
    }
}
