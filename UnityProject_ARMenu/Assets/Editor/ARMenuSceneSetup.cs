using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;
using ARMenu.Core;
using ARMenu.Data;
using ARMenu.Interaction;
using ARMenu.UI;

namespace ARMenu.EditorTools
{
    /// <summary>
    /// Editor tool: Builds MainARScene.unity using UIDesignTokens (Warm Natural Minimalist Bistro).
    /// All colors, spacing (4/8/12/16/24), radii (8/12/20), and font sizes (11/12/14/16/18/24)
    /// are sourced exclusively from UIDesignTokens.
    /// </summary>
    public static class ARMenuSceneSetup
    {
        private const string ScenePath = "Assets/Scenes/MainARScene.unity";
        private const string BurgerModelPath = "Assets/Models/Food_01_Burger.fbx";

        private const string PanelSpritePath = "Assets/UI/UI_Radius12.png";
        private const string Radius8SpritePath = "Assets/UI/UI_Radius8.png";
        private const string ChipPillSpritePath = "Assets/UI/UI_ChipPill.png";
        private const string OutlineControlSpritePath = "Assets/UI/UI_OutlineControl.png";
        private const string DividerSpritePath = "Assets/UI/UI_Divider.png";
        private const string StageVignettePath = "Assets/UI/UI_StageVignette.png";

        private const string IconMainPath = "Assets/UI/UI_Icon_Main.png";
        private const string IconDessertPath = "Assets/UI/UI_Icon_Dessert.png";
        private const string IconDrinkPath = "Assets/UI/UI_Icon_Drink.png";
        private const string IconCheckPath = "Assets/UI/UI_Icon_Check.png";
        private const string IconFlamePath = "Assets/UI/UI_Icon_Flame.png";
        private const string IconChiliPath = "Assets/UI/UI_Icon_Chili.png";
        private const string IconClosePath = "Assets/UI/UI_Icon_Close.png";
        private const string CirclePinPath = "Assets/UI/UI_Circle.png";

        [MenuItem("ARMenu/Build Foundation Scene (MainARScene)")]
        public static void BuildFoundationScene()
        {
            Sprite panelSprite = EnsureCrispSprite(PanelSpritePath, new Vector4(16, 16, 16, 16));
            Sprite radius8Sprite = EnsureCrispSprite(Radius8SpritePath, new Vector4(12, 12, 12, 12));
            Sprite chipPillSprite = EnsureCrispSprite(ChipPillSpritePath, new Vector4(20, 20, 20, 20));
            Sprite outlineSprite = EnsureCrispSprite(OutlineControlSpritePath, new Vector4(12, 12, 12, 12));
            Sprite dividerSprite = EnsureCrispSprite(DividerSpritePath, Vector4.zero);
            Sprite vignetteSprite = EnsureCrispSprite(StageVignettePath, Vector4.zero);

            Sprite iconMain = EnsureCrispSprite(IconMainPath, Vector4.zero);
            Sprite iconDessert = EnsureCrispSprite(IconDessertPath, Vector4.zero);
            Sprite iconDrink = EnsureCrispSprite(IconDrinkPath, Vector4.zero);
            Sprite iconCheck = EnsureCrispSprite(IconCheckPath, Vector4.zero);
            Sprite iconFlame = EnsureCrispSprite(IconFlamePath, Vector4.zero);
            Sprite iconChili = EnsureCrispSprite(IconChiliPath, Vector4.zero);
            Sprite iconClose = EnsureCrispSprite(IconClosePath, Vector4.zero);
            Sprite circlePinSprite = EnsureCrispSprite(CirclePinPath, Vector4.zero);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // ===== 1. CAMERA =====
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            Camera cam = camObj.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = UIDesignTokens.StageBackdrop;
            cam.nearClipPlane = 0.01f;
            cam.farClipPlane = 50f;
            cam.fieldOfView = 42f;
            camObj.transform.position = new Vector3(-0.10f, 0.18f, -0.30f);
            camObj.transform.LookAt(new Vector3(-0.07f, 0.03f, 0f));
            camObj.AddComponent<AudioListener>();

            // Dedicated Preview Camera (renders ONLY MenuPreview layer into Stage RenderTexture)
            GameObject previewCamObj = new GameObject("MenuPreviewCamera");
            Camera previewCam = previewCamObj.AddComponent<Camera>();
            previewCam.clearFlags = CameraClearFlags.SolidColor;
            previewCam.backgroundColor = UIDesignTokens.StageBackdrop;
            previewCam.nearClipPlane = 0.05f;
            previewCam.farClipPlane = 30f;
            previewCam.fieldOfView = 38f;
            int previewLayer = LayerMask.NameToLayer(MenuPreviewStageController.PreviewLayerName);
            if (previewLayer < 0) previewLayer = MenuPreviewStageController.FallbackPreviewLayer;
            cam.cullingMask &= ~(1 << previewLayer);
            previewCam.cullingMask = 1 << previewLayer;
            previewCam.enabled = false;

            // ===== 2. WARM STUDIO LIGHTING + SOFT AMBIENT =====
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.32f, 0.29f, 0.26f, 1f);

            GameObject keyLightObj = new GameObject("Key Directional Light");
            Light keyLight = keyLightObj.AddComponent<Light>();
            keyLight.type = LightType.Directional;
            keyLight.color = new Color(1.0f, 0.96f, 0.90f);
            keyLight.intensity = 1.30f;
            keyLight.shadows = LightShadows.Soft;
            keyLight.shadowStrength = 0.38f;
            keyLightObj.transform.rotation = Quaternion.Euler(46f, -35f, 0f);

            GameObject fillLightObj = new GameObject("Fill Rim Light");
            Light fillLight = fillLightObj.AddComponent<Light>();
            fillLight.type = LightType.Directional;
            fillLight.color = new Color(0.95f, 0.91f, 0.85f);
            fillLight.intensity = 0.50f;
            fillLight.shadows = LightShadows.None;
            fillLightObj.transform.rotation = Quaternion.Euler(22f, 145f, 0f);

            // ===== 3. CENTERED TABLETOP STAGE (Fits cleanly between left & right panels) =====
            GameObject tablePlane = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            tablePlane.name = "AR_TablePreviewSurface";
            tablePlane.transform.position = new Vector3(0f, -0.005f, 0f);
            tablePlane.transform.localScale = new Vector3(0.34f, 0.005f, 0.34f);
            var tableRenderer = tablePlane.GetComponent<Renderer>();
            if (tableRenderer != null)
            {
                string matDir = "Assets/Materials";
                string matPath = "Assets/Materials/TablePreviewMat.mat";
                if (!AssetDatabase.IsValidFolder(matDir)) AssetDatabase.CreateFolder("Assets", "Materials");
                Shader urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                Material tableMat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                if (tableMat == null)
                {
                    tableMat = new Material(urpLit);
                    tableMat.color = new Color(0.22f, 0.17f, 0.13f, 1f);
                    AssetDatabase.CreateAsset(tableMat, matPath);
                }
                else if (urpLit != null && tableMat.shader != urpLit)
                {
                    tableMat.shader = urpLit;
                    tableMat.color = new Color(0.22f, 0.17f, 0.13f, 1f);
                    EditorUtility.SetDirty(tableMat);
                }
                tableRenderer.sharedMaterial = tableMat;
            }

            // ===== 4. AR ANCHOR & FOOD MODELS =====
            GameObject arAnchor = new GameObject("AR_FoodAnchor");
            arAnchor.transform.position = Vector3.zero;
            List<GameObject> foodSlots = new List<GameObject>();
            GameObject burgerAsset = AssetDatabase.LoadAssetAtPath<GameObject>(BurgerModelPath);
            if (burgerAsset != null)
            {
                GameObject burgerInstance = (GameObject)PrefabUtility.InstantiatePrefab(burgerAsset, arAnchor.transform);
                burgerInstance.name = "Food_01_Burger";
                burgerInstance.transform.localPosition = Vector3.zero;
                burgerInstance.transform.localRotation = Quaternion.identity;
                burgerInstance.transform.localScale = Vector3.one;
                foodSlots.Add(burgerInstance);
            }
            else
            {
                Debug.LogWarning("[ARMenuSceneSetup] Food_01_Burger.fbx belum ditemukan di " + BurgerModelPath);
                foodSlots.Add(null);
            }
            for (int i = 1; i < 10; i++) foodSlots.Add(null);

            // ===== 5. CORE MANAGERS =====
            GameObject sysObj = new GameObject("ARMenuSystem");
            sysObj.AddComponent<MenuDatabase>();
            sysObj.AddComponent<CartManager>();
            sysObj.AddComponent<AudioManager>();
            sysObj.AddComponent<LicenseAuditor>();
            var gestureCtrl = sysObj.AddComponent<ARTouchGestureController>();
            var stageCtrl = sysObj.AddComponent<MenuPreviewStageController>();
            var markerCtrl = sysObj.AddComponent<ARMarkerController>();

            // ===== 6. EVENT SYSTEM =====
            GameObject eventSys = new GameObject("EventSystem");
            eventSys.AddComponent<EventSystem>();
            eventSys.AddComponent<StandaloneInputModule>();

            // ===== 7. CANVAS =====
            GameObject canvasObj = new GameObject("AR_HUD_Canvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.pixelPerfect = false;
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1600f, 900f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            canvasObj.AddComponent<GraphicRaycaster>();

            var uiManager = canvasObj.AddComponent<UIOverlayManager>();
            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null) uiFont = Font.CreateDynamicFontFromOSFont("Segoe UI", 22);

            // =================================================================
            //  SCREEN 1: HOME DASHBOARD
            // =================================================================
            GameObject homePanel = new GameObject("HomeDashboardPanel", typeof(RectTransform));
            homePanel.transform.SetParent(canvasObj.transform, false);
            StretchFull(homePanel.GetComponent<RectTransform>());

            GameObject homeVignette = CreateImagePanel("HomeStageVignette", homePanel.transform, vignetteSprite, Color.white);
            StretchFull(homeVignette.GetComponent<RectTransform>());
            homeVignette.GetComponent<Image>().raycastTarget = false;

            GameObject showcaseTag = CreateSlicedPanel("ShowcaseTag", homePanel.transform, chipPillSprite, UIDesignTokens.DarkBar);
            RectTransform stRT = showcaseTag.GetComponent<RectTransform>();
            stRT.anchorMin = new Vector2(1f, 0f);
            stRT.anchorMax = new Vector2(1f, 0f);
            stRT.pivot = new Vector2(1f, 0f);
            stRT.anchoredPosition = new Vector2(-UIDesignTokens.Space24, UIDesignTokens.Space24);
            stRT.sizeDelta = new Vector2(380f, UIDesignTokens.ControlButtonHeight);
            Text stTxt = CreateText("ShowcaseLabel", showcaseTag.transform, uiFont, "Pratinjau 3D Skala 1:1 · Gourmet Beef Burger", UIDesignTokens.Font14, FontStyle.Normal, TextAnchor.MiddleCenter, UIDesignTokens.MutedSand);
            StretchFull(stTxt.rectTransform, UIDesignTokens.Space12, UIDesignTokens.Space12, UIDesignTokens.Space4, UIDesignTokens.Space4);

            GameObject homeCard = CreateSlicedPanel("HomeHubCard", homePanel.transform, panelSprite, UIDesignTokens.LinenPanel);
            RectTransform homeCardRT = homeCard.GetComponent<RectTransform>();
            homeCardRT.anchorMin = new Vector2(0.03f, 0.08f);
            homeCardRT.anchorMax = new Vector2(0.43f, 0.92f);
            homeCardRT.offsetMin = Vector2.zero;
            homeCardRT.offsetMax = Vector2.zero;

            VerticalLayoutGroup homeVLG = homeCard.AddComponent<VerticalLayoutGroup>();
            homeVLG.padding = new RectOffset(36, 36, 36, 36);
            homeVLG.spacing = UIDesignTokens.Space16;
            homeVLG.childAlignment = TextAnchor.UpperLeft;
            homeVLG.childControlWidth = true;
            homeVLG.childControlHeight = true;
            homeVLG.childForceExpandWidth = true;
            homeVLG.childForceExpandHeight = false;

            Text mastheadTxt = CreateText("BrandMasthead", homeCard.transform, uiFont, "La Table Bistro · Menu Meja AR", UIDesignTokens.Font14, FontStyle.Bold, TextAnchor.MiddleLeft, UIDesignTokens.AccentActive);
            mastheadTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = UIDesignTokens.Space24;

            Text homeTitle = CreateText("HomeTitle", homeCard.transform, uiFont, "Lihat Porsi Asli\nSebelum Memesan", 38, FontStyle.Bold, TextAnchor.UpperLeft, UIDesignTokens.InkPrimary);
            homeTitle.lineSpacing = 1.08f;
            var htLE = homeTitle.gameObject.AddComponent<LayoutElement>();
            htLE.preferredHeight = 98f;
            htLE.minHeight = 86f;

            Text homeSub = CreateText("HomeSubtitle", homeCard.transform, uiFont,
                "Periksa hidangan dalam skala 1:1 di atas piring 22 cm, putar 360 derajat, lalu cek komposisi bahan, kalori, dan alergen secara langsung.",
                UIDesignTokens.Font16, FontStyle.Normal, TextAnchor.UpperLeft, UIDesignTokens.InkMetadata);
            homeSub.lineSpacing = 1.3f;
            var hsLE = homeSub.gameObject.AddComponent<LayoutElement>();
            hsLE.preferredHeight = 76f;
            hsLE.minHeight = 64f;

            CreateDivider(homeCard.transform, dividerSprite, UIDesignTokens.Space8);

            GameObject factsRow = new GameObject("CatalogFactsRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            factsRow.transform.SetParent(homeCard.transform, false);
            var factsRowLE = factsRow.AddComponent<LayoutElement>();
            factsRowLE.preferredHeight = 68f;
            factsRowLE.minHeight = 64f;
            factsRowLE.flexibleHeight = 0f;
            HorizontalLayoutGroup factsHLG = factsRow.GetComponent<HorizontalLayoutGroup>();
            factsHLG.spacing = UIDesignTokens.Space12;
            factsHLG.childControlWidth = true;
            factsHLG.childControlHeight = true;
            factsHLG.childForceExpandWidth = true;
            factsHLG.childForceExpandHeight = false;

            CreateFactColumn(factsRow.transform, radius8Sprite, uiFont, "10 Menu", "Hidangan, Kue, Minuman");
            CreateFactColumn(factsRow.transform, radius8Sprite, uiFont, "Skala 1:1", "Acuan piring 22 cm");
            CreateFactColumn(factsRow.transform, radius8Sprite, uiFont, "MKR-01..10", "Siap pindai kartu");

            GameObject homeFlex = new GameObject("FlexSpacer", typeof(RectTransform), typeof(LayoutElement));
            homeFlex.transform.SetParent(homeCard.transform, false);
            homeFlex.GetComponent<LayoutElement>().flexibleHeight = 1f;

            Button startCatalogBtn = CreateStyledButton("StartCatalogButton", homeCard.transform, radius8Sprite, uiFont,
                "Lihat Katalog Menu", UIDesignTokens.Font18, UIDesignTokens.AccentActive, UIDesignTokens.OffWhite);
            var startCatLE = startCatalogBtn.gameObject.AddComponent<LayoutElement>();
            startCatLE.preferredHeight = UIDesignTokens.PrimaryCtaHeight;
            startCatLE.flexibleHeight = 0f;

            GameObject secRow = new GameObject("SecondaryRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            secRow.transform.SetParent(homeCard.transform, false);
            var secRowLE = secRow.AddComponent<LayoutElement>();
            secRowLE.preferredHeight = UIDesignTokens.StepperHeight;
            secRowLE.minHeight = UIDesignTokens.StepperHeight;
            secRowLE.flexibleHeight = 0f;
            HorizontalLayoutGroup secHLG = secRow.GetComponent<HorizontalLayoutGroup>();
            secHLG.spacing = UIDesignTokens.Space8;
            secHLG.childControlWidth = true;
            secHLG.childControlHeight = true;
            secHLG.childForceExpandWidth = true;
            secHLG.childForceExpandHeight = false;

            Button startARBtn = CreateStyledButton("StartARScanButton", secRow.transform, radius8Sprite, uiFont, "Pindai Kartu AR", UIDesignTokens.Font14, UIDesignTokens.DarkControl, UIDesignTokens.OffWhite);
            Button guideHomeBtn = CreateStyledButton("OpenGuideButton", secRow.transform, radius8Sprite, uiFont, "Panduan", UIDesignTokens.Font14, UIDesignTokens.ChipInactiveBg, UIDesignTokens.ChipInactiveText);
            Button creditsHomeBtn = CreateStyledButton("OpenCreditsButton", secRow.transform, radius8Sprite, uiFont, "Tentang", UIDesignTokens.Font14, UIDesignTokens.ChipInactiveBg, UIDesignTokens.ChipInactiveText);

            // =================================================================
            //  SCREEN 2: AR MENU STUDIO (Katalog Menu + Area 3D + Detail)
            // =================================================================
            GameObject arHudPanel = new GameObject("ARViewportHudPanel", typeof(RectTransform));
            arHudPanel.transform.SetParent(canvasObj.transform, false);
            StretchFull(arHudPanel.GetComponent<RectTransform>());

            // Subtle dark vignette backdrop behind panels so 3D area has clean depth
            GameObject stageVignette = CreateImagePanel("StageVignetteBackdrop", arHudPanel.transform, vignetteSprite, Color.white);
            StretchFull(stageVignette.GetComponent<RectTransform>());
            stageVignette.GetComponent<Image>().raycastTarget = false;

            // SafeAreaRoot respects Screen.safeArea on notched/mobile displays
            GameObject safeAreaRoot = new GameObject("SafeAreaRoot", typeof(RectTransform));
            safeAreaRoot.transform.SetParent(arHudPanel.transform, false);
            RectTransform safeAreaRT = safeAreaRoot.GetComponent<RectTransform>();
            StretchFull(safeAreaRT);

            // ----- DEDICATED 3D STAGE VIEWPORT (Strictly between Left Panel & Right Panel) -----
            GameObject stageObj = new GameObject("Stage", typeof(RectTransform), typeof(RectMask2D));
            stageObj.transform.SetParent(safeAreaRoot.transform, false);
            RectTransform stageRT = stageObj.GetComponent<RectTransform>();
            stageRT.anchorMin = new Vector2(0.295f, 0.105f);
            stageRT.anchorMax = new Vector2(0.705f, 0.900f);
            stageRT.offsetMin = Vector2.zero;
            stageRT.offsetMax = Vector2.zero;

            GameObject stageRawObj = new GameObject("StageRawImage", typeof(RectTransform), typeof(RawImage));
            stageRawObj.transform.SetParent(stageObj.transform, false);
            StretchFull(stageRawObj.GetComponent<RectTransform>());
            RawImage stageRawImage = stageRawObj.GetComponent<RawImage>();
            stageRawImage.color = Color.white;
            stageRawImage.raycastTarget = false;

            GameObject stageOverlayObj = new GameObject("StageOverlayLayer", typeof(RectTransform), typeof(StageIngredientOverlay));
            stageOverlayObj.transform.SetParent(stageObj.transform, false);
            RectTransform stageOverlayRT = stageOverlayObj.GetComponent<RectTransform>();
            StretchFull(stageOverlayRT);
            StageIngredientOverlay stageOverlay = stageOverlayObj.GetComponent<StageIngredientOverlay>();

            // ----- TOP NAVIGATION BAR (Height 68px) -----
            GameObject topBar = CreateImagePanel("TopBar", safeAreaRoot.transform, null, UIDesignTokens.DarkBar);
            RectTransform topRT = topBar.GetComponent<RectTransform>();
            topRT.anchorMin = new Vector2(0f, 1f);
            topRT.anchorMax = new Vector2(1f, 1f);
            topRT.pivot = new Vector2(0.5f, 1f);
            topRT.anchoredPosition = Vector2.zero;
            topRT.sizeDelta = new Vector2(0f, UIDesignTokens.TopBarHeight);

            HorizontalLayoutGroup topHLG = topBar.AddComponent<HorizontalLayoutGroup>();
            topHLG.padding = new RectOffset(20, 20, 12, 12);
            topHLG.spacing = UIDesignTokens.Space12;
            topHLG.childAlignment = TextAnchor.MiddleLeft;
            topHLG.childControlWidth = true;
            topHLG.childControlHeight = true;
            topHLG.childForceExpandWidth = false;

            Button backHomeBtn = CreateStyledButton("BackToHomeButton", topBar.transform, radius8Sprite, uiFont, "Beranda", UIDesignTokens.Font14, UIDesignTokens.DarkControl, UIDesignTokens.OffWhite);
            backHomeBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 104f;

            // Portrait/Narrow Drawer Toggle Button (hidden on desktop landscape)
            Button drawerToggleBtn = CreateStyledButton("DrawerToggleButton", topBar.transform, radius8Sprite, uiFont, "Menu", UIDesignTokens.Font14, UIDesignTokens.DarkControl, UIDesignTokens.OffWhite);
            var drawerBtnLE = drawerToggleBtn.gameObject.AddComponent<LayoutElement>();
            drawerBtnLE.preferredWidth = 76f;
            drawerBtnLE.flexibleWidth = 0f;
            drawerToggleBtn.gameObject.SetActive(false);

            GameObject tabsWrap = CreateSlicedPanel("ModeTabsWrap", topBar.transform, radius8Sprite, UIDesignTokens.DarkControl);
            var tabsWrapLE = tabsWrap.AddComponent<LayoutElement>();
            tabsWrapLE.preferredWidth = 280f;
            tabsWrapLE.minWidth = 260f;
            tabsWrapLE.flexibleWidth = 0f;
            HorizontalLayoutGroup tabsHLG = tabsWrap.AddComponent<HorizontalLayoutGroup>();
            tabsHLG.padding = new RectOffset(4, 4, 4, 4);
            tabsHLG.spacing = UIDesignTokens.Space4;
            tabsHLG.childControlWidth = true;
            tabsHLG.childControlHeight = true;
            tabsHLG.childForceExpandWidth = true;
            tabsHLG.childForceExpandHeight = true;

            Button tabCatalogBtn = CreateStyledButton("TabCatalogButton", tabsWrap.transform, radius8Sprite, uiFont, "Katalog Menu", UIDesignTokens.Font14, UIDesignTokens.AccentActive, UIDesignTokens.OffWhite);
            Button tabARScanBtn = CreateStyledButton("TabARScanButton", tabsWrap.transform, radius8Sprite, uiFont, "Pindai Kartu AR", UIDesignTokens.Font14, UIDesignTokens.DarkControl, UIDesignTokens.OffWhite);

            // Navbar Status Bar: single line truncated menu title + separate "Skala 1:1" badge
            GameObject statusPill = CreateSlicedPanel("StatusPill", topBar.transform, radius8Sprite, UIDesignTokens.DarkControl);
            statusPill.AddComponent<LayoutElement>().flexibleWidth = 1f;
            HorizontalLayoutGroup spHLG = statusPill.AddComponent<HorizontalLayoutGroup>();
            spHLG.padding = new RectOffset(14, 10, 6, 6);
            spHLG.spacing = UIDesignTokens.Space8;
            spHLG.childAlignment = TextAnchor.MiddleLeft;
            spHLG.childControlWidth = true;
            spHLG.childControlHeight = true;
            spHLG.childForceExpandWidth = false;
            spHLG.childForceExpandHeight = false;

            Text trackingStatusTxt = CreateText("TrackingStatusText", statusPill.transform, uiFont, "Pilih menu untuk pratinjau 3D", UIDesignTokens.Font14, FontStyle.Bold, TextAnchor.MiddleLeft, UIDesignTokens.OffWhite);
            trackingStatusTxt.horizontalOverflow = HorizontalWrapMode.Overflow;
            trackingStatusTxt.verticalOverflow = VerticalWrapMode.Truncate;
            var tsLE = trackingStatusTxt.gameObject.AddComponent<LayoutElement>();
            tsLE.flexibleWidth = 1f;
            tsLE.preferredHeight = 28f;

            GameObject scaleBadgeObj = CreateSlicedPanel("ScaleStatusBadge", statusPill.transform, chipPillSprite, UIDesignTokens.SageReady);
            var sbLE = scaleBadgeObj.AddComponent<LayoutElement>();
            sbLE.preferredWidth = 80f;
            sbLE.minWidth = 80f;
            sbLE.preferredHeight = 26f;
            Text scaleBadgeTxt = CreateText("ScaleStatusText", scaleBadgeObj.transform, uiFont, "Skala 1:1", UIDesignTokens.Font12, FontStyle.Bold, TextAnchor.MiddleCenter, UIDesignTokens.OffWhite);
            StretchFull(scaleBadgeTxt.rectTransform, 6, 6, 2, 2);

            Button openCartBtn = CreateStyledButton("OpenCartButton", topBar.transform, radius8Sprite, uiFont, "Pesanan", UIDesignTokens.Font14, UIDesignTokens.AccentActive, UIDesignTokens.OffWhite);
            openCartBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 144f;
            Text openCartLabel = openCartBtn.GetComponentInChildren<Text>();
            openCartLabel.name = "OpenCartButtonLabelText";

            GameObject badgeObj = CreateSlicedPanel("CartBadge", openCartBtn.transform, chipPillSprite, UIDesignTokens.RustDanger);
            RectTransform badgeRT = badgeObj.GetComponent<RectTransform>();
            badgeRT.anchorMin = new Vector2(1f, 1f);
            badgeRT.anchorMax = new Vector2(1f, 1f);
            badgeRT.pivot = new Vector2(0.5f, 0.5f);
            badgeRT.anchoredPosition = new Vector2(-4f, -4f);
            badgeRT.sizeDelta = new Vector2(24f, 24f);
            Text cartBadgeTxt = CreateText("CartBadgeCountText", badgeObj.transform, uiFont, "0", UIDesignTokens.Font12, FontStyle.Bold, TextAnchor.MiddleCenter, UIDesignTokens.OffWhite);
            StretchFull(cartBadgeTxt.rectTransform);

            // ----- LEFT PANEL (Katalog & Kategori: 1.5%..28.5% width; becomes Drawer on Portrait) -----
            GameObject leftPanel = CreateSlicedPanel("LeftStudioPanel", safeAreaRoot.transform, panelSprite, UIDesignTokens.LinenPanel);
            RectTransform leftRT = leftPanel.GetComponent<RectTransform>();
            leftRT.anchorMin = new Vector2(0.015f, 0.025f);
            leftRT.anchorMax = new Vector2(0.285f, 0.900f);
            leftRT.offsetMin = Vector2.zero;
            leftRT.offsetMax = Vector2.zero;

            // Portrait-only Mode Tabs inside Drawer (keeps portrait TopBar clean & uncluttered)
            GameObject drawerModeTabs = CreateSlicedPanel("DrawerModeTabs", leftPanel.transform, radius8Sprite, UIDesignTokens.ChipInactiveBg);
            RectTransform dmtRT = drawerModeTabs.GetComponent<RectTransform>();
            dmtRT.anchorMin = new Vector2(0f, 1f);
            dmtRT.anchorMax = new Vector2(1f, 1f);
            dmtRT.pivot = new Vector2(0.5f, 1f);
            dmtRT.anchoredPosition = new Vector2(0f, -12f);
            dmtRT.sizeDelta = new Vector2(-32f, 44f);
            HorizontalLayoutGroup dmtHLG = drawerModeTabs.AddComponent<HorizontalLayoutGroup>();
            dmtHLG.padding = new RectOffset(4, 4, 4, 4);
            dmtHLG.spacing = UIDesignTokens.Space4;
            dmtHLG.childControlWidth = true;
            dmtHLG.childControlHeight = true;
            dmtHLG.childForceExpandWidth = true;
            Button drawerCatBtn = CreateStyledButton("DrawerTabCatalogBtn", drawerModeTabs.transform, radius8Sprite, uiFont, "Katalog", UIDesignTokens.Font14, UIDesignTokens.AccentActive, UIDesignTokens.OffWhite);
            Button drawerARBtn = CreateStyledButton("DrawerTabARScanBtn", drawerModeTabs.transform, radius8Sprite, uiFont, "Pindai AR", UIDesignTokens.Font14, UIDesignTokens.ChipInactiveBg, UIDesignTokens.ChipInactiveText);
            drawerModeTabs.SetActive(false);

            // Catalog Group
            GameObject catalogGroup = new GameObject("CatalogModeGroup", typeof(RectTransform), typeof(VerticalLayoutGroup));
            catalogGroup.transform.SetParent(leftPanel.transform, false);
            StretchFull(catalogGroup.GetComponent<RectTransform>(), UIDesignTokens.Space16, UIDesignTokens.Space16, UIDesignTokens.Space16, UIDesignTokens.Space16);
            VerticalLayoutGroup cgVLG = catalogGroup.GetComponent<VerticalLayoutGroup>();
            cgVLG.spacing = UIDesignTokens.Space12;
            cgVLG.childControlWidth = true;
            cgVLG.childControlHeight = true;
            cgVLG.childForceExpandWidth = true;
            cgVLG.childForceExpandHeight = false;

            Text catHeaderTxt = CreateText("CatalogHeader", catalogGroup.transform, uiFont, "Katalog Menu", UIDesignTokens.Font18, FontStyle.Bold, TextAnchor.MiddleLeft, UIDesignTokens.InkPrimary);
            catHeaderTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = UIDesignTokens.Space24;

            // 1. KATEGORI: Fixed 40px horizontal chip row, no vertical stretch, width fits text, 8px gap
            GameObject filterScrollObj = new GameObject("FilterRowScroll", typeof(RectTransform), typeof(ScrollRect), typeof(LayoutElement));
            filterScrollObj.transform.SetParent(catalogGroup.transform, false);
            LayoutElement fsLE = filterScrollObj.GetComponent<LayoutElement>();
            fsLE.preferredHeight = UIDesignTokens.CategoryChipHeight;
            fsLE.minHeight = UIDesignTokens.CategoryChipHeight;
            fsLE.flexibleHeight = 0f;
            ScrollRect filterScroll = filterScrollObj.GetComponent<ScrollRect>();
            filterScroll.horizontal = true;
            filterScroll.vertical = false;
            filterScroll.movementType = ScrollRect.MovementType.Clamped;

            GameObject filterViewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
            filterViewport.transform.SetParent(filterScrollObj.transform, false);
            StretchFull(filterViewport.GetComponent<RectTransform>());
            filterViewport.GetComponent<Image>().color = new Color(1, 1, 1, 0.01f);
            filterViewport.GetComponent<Mask>().showMaskGraphic = false;
            filterScroll.viewport = filterViewport.GetComponent<RectTransform>();

            GameObject filterRow = new GameObject("FilterRow", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter));
            filterRow.transform.SetParent(filterViewport.transform, false);
            RectTransform frRT = filterRow.GetComponent<RectTransform>();
            frRT.anchorMin = new Vector2(0f, 0f);
            frRT.anchorMax = new Vector2(0f, 1f);
            frRT.pivot = new Vector2(0f, 0.5f);
            frRT.anchoredPosition = Vector2.zero;
            frRT.sizeDelta = Vector2.zero;
            HorizontalLayoutGroup frHLG = filterRow.GetComponent<HorizontalLayoutGroup>();
            frHLG.spacing = UIDesignTokens.Space8;
            frHLG.childAlignment = TextAnchor.MiddleLeft;
            frHLG.childControlWidth = true;
            frHLG.childControlHeight = true;
            frHLG.childForceExpandWidth = false;
            frHLG.childForceExpandHeight = false;
            filterRow.GetComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            filterScroll.content = frRT;

            Button fAllBtn = CreateCategoryChip("FilterAllBtn", filterRow.transform, chipPillSprite, uiFont, "Semua", true);
            Button fMainBtn = CreateCategoryChip("FilterMainBtn", filterRow.transform, chipPillSprite, uiFont, "Hidangan Utama", false);
            Button fDesBtn = CreateCategoryChip("FilterDessertBtn", filterRow.transform, chipPillSprite, uiFont, "Kue & Roti", false);
            Button fDrkBtn = CreateCategoryChip("FilterDrinkBtn", filterRow.transform, chipPillSprite, uiFont, "Minuman", false);

            // 2. DAFTAR MENU: Scrollable area with thin visible scrollbar
            GameObject catScrollObj = new GameObject("CatalogScroll", typeof(RectTransform), typeof(ScrollRect), typeof(LayoutElement));
            catScrollObj.transform.SetParent(catalogGroup.transform, false);
            catScrollObj.GetComponent<LayoutElement>().flexibleHeight = 1f;
            ScrollRect catScroll = catScrollObj.GetComponent<ScrollRect>();
            catScroll.horizontal = false;
            catScroll.vertical = true;
            catScroll.scrollSensitivity = 32f;

            GameObject catViewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
            catViewport.transform.SetParent(catScrollObj.transform, false);
            StretchFull(catViewport.GetComponent<RectTransform>(), 0, UIDesignTokens.Space12, 0, 0);
            catViewport.GetComponent<Image>().color = new Color(1, 1, 1, 0.01f);
            catViewport.GetComponent<Mask>().showMaskGraphic = false;
            catScroll.viewport = catViewport.GetComponent<RectTransform>();

            Scrollbar catScrollbar = CreateThinVerticalScrollbar("CatalogScrollbar", catScrollObj.transform, chipPillSprite);
            catScroll.verticalScrollbar = catScrollbar;
            catScroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
            catScroll.verticalScrollbarSpacing = UIDesignTokens.Space4;

            GameObject catContainer = new GameObject("CatalogItemsContainer", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            catContainer.transform.SetParent(catViewport.transform, false);
            RectTransform ccRT = catContainer.GetComponent<RectTransform>();
            ccRT.anchorMin = new Vector2(0f, 1f);
            ccRT.anchorMax = new Vector2(1f, 1f);
            ccRT.pivot = new Vector2(0.5f, 1f);
            ccRT.anchoredPosition = Vector2.zero;
            ccRT.sizeDelta = Vector2.zero;
            VerticalLayoutGroup ccVLG = catContainer.GetComponent<VerticalLayoutGroup>();
            ccVLG.spacing = UIDesignTokens.Space8;
            ccVLG.childControlWidth = true;
            ccVLG.childControlHeight = true;
            ccVLG.childForceExpandWidth = true;
            ccVLG.childForceExpandHeight = false;
            catContainer.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            catScroll.content = ccRT;

            // Catalog Item Template: height 84px, horizontal layout [56x56 thumb | text col | 44px 3D badge]
            GameObject catTemplate = CreateSlicedPanel("CatalogItemTemplate", catContainer.transform, radius8Sprite, UIDesignTokens.AlabasterSurface);
            LayoutElement ctLE = catTemplate.AddComponent<LayoutElement>();
            ctLE.preferredHeight = UIDesignTokens.MenuItemHeight;
            ctLE.minHeight = UIDesignTokens.MenuItemHeight;
            catTemplate.AddComponent<Button>();

            HorizontalLayoutGroup itemHLG = catTemplate.AddComponent<HorizontalLayoutGroup>();
            itemHLG.padding = new RectOffset(12, 12, 10, 10);
            itemHLG.spacing = UIDesignTokens.Space12;
            itemHLG.childAlignment = TextAnchor.MiddleLeft;
            itemHLG.childControlWidth = true;
            itemHLG.childControlHeight = true;
            itemHLG.childForceExpandWidth = false;
            itemHLG.childForceExpandHeight = false;

            GameObject iconWrap = CreateSlicedPanel("IconWrap", catTemplate.transform, radius8Sprite, UIDesignTokens.SelectedSand);
            LayoutElement iwLE = iconWrap.AddComponent<LayoutElement>();
            iwLE.preferredWidth = UIDesignTokens.MenuThumbnailSize;
            iwLE.minWidth = UIDesignTokens.MenuThumbnailSize;
            iwLE.preferredHeight = UIDesignTokens.MenuThumbnailSize;
            iwLE.minHeight = UIDesignTokens.MenuThumbnailSize;
            GameObject catIconObj = CreateImagePanel("CategoryIcon", iconWrap.transform, iconMain, UIDesignTokens.InkPrimary);
            StretchFull(catIconObj.GetComponent<RectTransform>(), 10, 10, 10, 10);

            GameObject textCol = new GameObject("TextCol", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            textCol.transform.SetParent(catTemplate.transform, false);
            textCol.GetComponent<LayoutElement>().flexibleWidth = 1f;
            VerticalLayoutGroup tcVLG = textCol.GetComponent<VerticalLayoutGroup>();
            tcVLG.spacing = 2f;
            tcVLG.childAlignment = TextAnchor.MiddleLeft;
            tcVLG.childControlWidth = true;
            tcVLG.childControlHeight = true;
            tcVLG.childForceExpandWidth = true;
            tcVLG.childForceExpandHeight = false;

            Text ctTitle = CreateText("ItemTitle", textCol.transform, uiFont, "Nama Hidangan", UIDesignTokens.Font16, FontStyle.Bold, TextAnchor.MiddleLeft, UIDesignTokens.InkPrimary);
            ctTitle.verticalOverflow = VerticalWrapMode.Truncate;
            ctTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 22f;

            Text ctMeta = CreateText("ItemMeta", textCol.transform, uiFont, "MKR-01 · 720 kkal", UIDesignTokens.Font12, FontStyle.Normal, TextAnchor.MiddleLeft, UIDesignTokens.InkMetadata);
            ctMeta.gameObject.AddComponent<LayoutElement>().preferredHeight = 18f;

            Text ctPrice = CreateText("ItemPrice", textCol.transform, uiFont, "Rp 68.000", UIDesignTokens.Font14, FontStyle.Bold, TextAnchor.MiddleLeft, UIDesignTokens.AccentActive);
            ctPrice.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;

            GameObject stBadge = CreateSlicedPanel("StatusBadge", catTemplate.transform, radius8Sprite, UIDesignTokens.SageReady);
            LayoutElement sbBadgeLE = stBadge.AddComponent<LayoutElement>();
            sbBadgeLE.preferredWidth = UIDesignTokens.Badge3DWidth;
            sbBadgeLE.minWidth = UIDesignTokens.Badge3DWidth;
            sbBadgeLE.preferredHeight = UIDesignTokens.Badge3DHeight;
            sbBadgeLE.minHeight = UIDesignTokens.Badge3DHeight;
            Text stBadgeTxt = CreateText("StatusText", stBadge.transform, uiFont, "3D", UIDesignTokens.Font12, FontStyle.Bold, TextAnchor.MiddleCenter, UIDesignTokens.OffWhite);
            stBadgeTxt.verticalOverflow = VerticalWrapMode.Truncate;
            StretchFull(stBadgeTxt.rectTransform, 4, 4, 2, 2);

            // AR Marker Scan Simulator Group
            GameObject arScanGroup = new GameObject("ARScanModeGroup", typeof(RectTransform), typeof(VerticalLayoutGroup));
            arScanGroup.transform.SetParent(leftPanel.transform, false);
            StretchFull(arScanGroup.GetComponent<RectTransform>(), UIDesignTokens.Space16, UIDesignTokens.Space16, UIDesignTokens.Space16, UIDesignTokens.Space16);
            VerticalLayoutGroup asgVLG = arScanGroup.GetComponent<VerticalLayoutGroup>();
            asgVLG.spacing = UIDesignTokens.Space12;
            asgVLG.childControlWidth = true;
            asgVLG.childControlHeight = true;
            asgVLG.childForceExpandWidth = true;
            asgVLG.childForceExpandHeight = false;

            Text scanHdr = CreateText("ScanHeader", arScanGroup.transform, uiFont, "Simulasi Kartu AR", UIDesignTokens.Font18, FontStyle.Bold, TextAnchor.MiddleLeft, UIDesignTokens.InkPrimary);
            scanHdr.gameObject.AddComponent<LayoutElement>().preferredHeight = UIDesignTokens.Space24;

            Text scanDesc = CreateText("ScanDesc", arScanGroup.transform, uiFont,
                "Pilih marker MKR-01 s/d MKR-10 atau tekan angka 1-0 pada keyboard.",
                UIDesignTokens.Font12, FontStyle.Normal, TextAnchor.UpperLeft, UIDesignTokens.InkMetadata);
            scanDesc.gameObject.AddComponent<LayoutElement>().preferredHeight = 34f;

            GameObject arScrollObj = new GameObject("ARMarkerScroll", typeof(RectTransform), typeof(ScrollRect), typeof(LayoutElement));
            arScrollObj.transform.SetParent(arScanGroup.transform, false);
            arScrollObj.GetComponent<LayoutElement>().flexibleHeight = 1f;
            ScrollRect arScroll = arScrollObj.GetComponent<ScrollRect>();
            arScroll.horizontal = false;
            arScroll.vertical = true;
            arScroll.scrollSensitivity = 32f;

            GameObject arViewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
            arViewport.transform.SetParent(arScrollObj.transform, false);
            StretchFull(arViewport.GetComponent<RectTransform>(), 0, UIDesignTokens.Space12, 0, 0);
            arViewport.GetComponent<Image>().color = new Color(1, 1, 1, 0.01f);
            arViewport.GetComponent<Mask>().showMaskGraphic = false;
            arScroll.viewport = arViewport.GetComponent<RectTransform>();

            Scrollbar arScrollbar = CreateThinVerticalScrollbar("ARMarkerScrollbar", arScrollObj.transform, chipPillSprite);
            arScroll.verticalScrollbar = arScrollbar;
            arScroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;

            GameObject arContainer = new GameObject("ARMarkerButtonsContainer", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            arContainer.transform.SetParent(arViewport.transform, false);
            RectTransform acRT = arContainer.GetComponent<RectTransform>();
            acRT.anchorMin = new Vector2(0f, 1f);
            acRT.anchorMax = new Vector2(1f, 1f);
            acRT.pivot = new Vector2(0.5f, 1f);
            acRT.anchoredPosition = Vector2.zero;
            acRT.sizeDelta = Vector2.zero;
            VerticalLayoutGroup acVLG = arContainer.GetComponent<VerticalLayoutGroup>();
            acVLG.spacing = UIDesignTokens.Space8;
            acVLG.childControlWidth = true;
            acVLG.childControlHeight = true;
            acVLG.childForceExpandWidth = true;
            acVLG.childForceExpandHeight = false;
            arContainer.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            arScroll.content = acRT;

            GameObject arTemplate = CreateSlicedPanel("ARMarkerButtonTemplate", arContainer.transform, radius8Sprite, UIDesignTokens.AlabasterSurface);
            arTemplate.AddComponent<LayoutElement>().preferredHeight = 68f;
            arTemplate.AddComponent<Button>();

            GameObject codeBadge = CreateSlicedPanel("MarkerCodeBadge", arTemplate.transform, radius8Sprite, UIDesignTokens.DarkControl);
            RectTransform cbRT = codeBadge.GetComponent<RectTransform>();
            cbRT.anchorMin = new Vector2(0f, 0.5f);
            cbRT.anchorMax = new Vector2(0f, 0.5f);
            cbRT.pivot = new Vector2(0f, 0.5f);
            cbRT.anchoredPosition = new Vector2(12f, 0f);
            cbRT.sizeDelta = new Vector2(68f, 28f);
            Text codeTxt = CreateText("CodeText", codeBadge.transform, uiFont, "MKR-01", UIDesignTokens.Font12, FontStyle.Bold, TextAnchor.MiddleCenter, UIDesignTokens.OffWhite);
            StretchFull(codeTxt.rectTransform, 4, 4, 2, 2);

            Text mkrName = CreateText("MarkerMenuName", arTemplate.transform, uiFont, "Nama Hidangan", UIDesignTokens.Font14, FontStyle.Bold, TextAnchor.MiddleLeft, UIDesignTokens.InkPrimary);
            RectTransform mnRT = mkrName.rectTransform;
            mnRT.anchorMin = new Vector2(0f, 1f);
            mnRT.anchorMax = new Vector2(1f, 1f);
            mnRT.offsetMin = new Vector2(92f, -34f);
            mnRT.offsetMax = new Vector2(-12f, -8f);

            Text mkrHint = CreateText("MarkerTargetHint", arTemplate.transform, uiFont, "Marker_01_Burger", UIDesignTokens.Font12, FontStyle.Normal, TextAnchor.MiddleLeft, UIDesignTokens.InkMetadata);
            RectTransform mhRT = mkrHint.rectTransform;
            mhRT.anchorMin = new Vector2(0f, 0f);
            mhRT.anchorMax = new Vector2(1f, 0f);
            mhRT.offsetMin = new Vector2(92f, 8f);
            mhRT.offsetMax = new Vector2(-12f, 30f);

            Button clearStageBtn = CreateStyledButton("ClearStageButton", arScanGroup.transform, radius8Sprite, uiFont, "Kosongkan Meja", UIDesignTokens.Font14, UIDesignTokens.ChipInactiveBg, UIDesignTokens.ChipInactiveText);
            clearStageBtn.gameObject.AddComponent<LayoutElement>().preferredHeight = UIDesignTokens.StepperHeight;

            // ----- CENTER STAGE FEEDBACK & BOTTOM CONTROL BAR -----
            GameObject pendingBanner = CreateSlicedPanel("StagePendingBanner", safeAreaRoot.transform, panelSprite, UIDesignTokens.LinenPanel);
            RectTransform pbRT = pendingBanner.GetComponent<RectTransform>();
            pbRT.anchorMin = new Vector2(0.31f, 0.36f);
            pbRT.anchorMax = new Vector2(0.69f, 0.64f);
            pbRT.offsetMin = Vector2.zero;
            pbRT.offsetMax = Vector2.zero;
            VerticalLayoutGroup pbVLG = pendingBanner.AddComponent<VerticalLayoutGroup>();
            pbVLG.padding = new RectOffset(24, 24, 24, 24);
            pbVLG.spacing = UIDesignTokens.Space12;
            pbVLG.childAlignment = TextAnchor.MiddleCenter;
            pbVLG.childControlWidth = true;
            pbVLG.childControlHeight = true;
            pbVLG.childForceExpandWidth = true;
            pbVLG.childForceExpandHeight = false;

            Text pbBadge = CreateText("PendingTag", pendingBanner.transform, uiFont, "Pratinjau 3D Belum Tersedia", UIDesignTokens.Font14, FontStyle.Bold, TextAnchor.MiddleCenter, UIDesignTokens.AccentActive);
            pbBadge.gameObject.AddComponent<LayoutElement>().preferredHeight = UIDesignTokens.Space24;
            Text pbTitle = CreateText("StagePendingTitleText", pendingBanner.transform, uiFont, "Nama Menu", UIDesignTokens.Font18, FontStyle.Bold, TextAnchor.MiddleCenter, UIDesignTokens.InkPrimary);
            pbTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f;
            Text pbBody = CreateText("StagePendingBodyText", pendingBanner.transform, uiFont, "Model 3D sedang disiapkan.", UIDesignTokens.Font14, FontStyle.Normal, TextAnchor.MiddleCenter, UIDesignTokens.InkMetadata);
            pbBody.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            // 5. BOTTOM CONTROL BAR: Left hint (12px light grey) | Right buttons group (12px gap, uniform 40px height)
            GameObject stageBar = CreateSlicedPanel("StageControlsBar", safeAreaRoot.transform, radius8Sprite, UIDesignTokens.DarkBar);
            RectTransform sbBarRT = stageBar.GetComponent<RectTransform>();
            sbBarRT.anchorMin = new Vector2(0.295f, 0.025f);
            sbBarRT.anchorMax = new Vector2(0.705f, 0.025f);
            sbBarRT.pivot = new Vector2(0.5f, 0f);
            sbBarRT.anchoredPosition = Vector2.zero;
            sbBarRT.sizeDelta = new Vector2(0f, 56f);

            HorizontalLayoutGroup scHLG = stageBar.AddComponent<HorizontalLayoutGroup>();
            scHLG.padding = new RectOffset(16, 12, 8, 8);
            scHLG.spacing = UIDesignTokens.Space12;
            scHLG.childAlignment = TextAnchor.MiddleLeft;
            scHLG.childControlWidth = true;
            scHLG.childControlHeight = true;
            scHLG.childForceExpandWidth = false;
            scHLG.childForceExpandHeight = false;

            Text scHint = CreateText("GestureHintText", stageBar.transform, uiFont, "Seret: Putar 360° · Scroll: Zoom", UIDesignTokens.Font12, FontStyle.Normal, TextAnchor.MiddleLeft, UIDesignTokens.MutedSand);
            var hintLE = scHint.gameObject.AddComponent<LayoutElement>();
            hintLE.flexibleWidth = 1f;
            hintLE.preferredHeight = UIDesignTokens.ControlButtonHeight;

            // Right button cluster (12px gap, uniform 40px height)
            GameObject btnCluster = new GameObject("StageButtonsGroup", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            btnCluster.transform.SetParent(stageBar.transform, false);
            HorizontalLayoutGroup bcHLG = btnCluster.GetComponent<HorizontalLayoutGroup>();
            bcHLG.spacing = UIDesignTokens.Space12;
            bcHLG.childAlignment = TextAnchor.MiddleRight;
            bcHLG.childControlWidth = true;
            bcHLG.childControlHeight = true;
            bcHLG.childForceExpandWidth = false;
            bcHLG.childForceExpandHeight = false;

            Button resetBtn = CreateStyledButton("Reset1To1Button", btnCluster.transform, radius8Sprite, uiFont, "Skala 1:1", UIDesignTokens.Font12, UIDesignTokens.DarkControl, UIDesignTokens.OffWhite);
            var rLE = resetBtn.gameObject.AddComponent<LayoutElement>();
            rLE.preferredWidth = 84f;
            rLE.preferredHeight = UIDesignTokens.ControlButtonHeight;

            // Secondary outline button ("Tutup 3D")
            Button stageClearBtn = CreateStyledButton("StageClearPreviewButton", btnCluster.transform, outlineSprite, uiFont, "Tutup 3D", UIDesignTokens.Font12, UIDesignTokens.MutedSand, UIDesignTokens.OffWhite);
            var scBtnLE = stageClearBtn.gameObject.AddComponent<LayoutElement>();
            scBtnLE.preferredWidth = 84f;
            scBtnLE.preferredHeight = UIDesignTokens.ControlButtonHeight;

            // ----- RIGHT PANEL (Panel Detail: 71.5%..98.5% width) -----
            GameObject rightContainer = new GameObject("RightPanelContainer", typeof(RectTransform));
            rightContainer.transform.SetParent(safeAreaRoot.transform, false);
            RectTransform rightRT = rightContainer.GetComponent<RectTransform>();
            rightRT.anchorMin = new Vector2(0.715f, 0.025f);
            rightRT.anchorMax = new Vector2(0.985f, 0.900f);
            rightRT.offsetMin = Vector2.zero;
            rightRT.offsetMax = Vector2.zero;

            GameObject emptyPrompt = CreateSlicedPanel("MenuEmptyPromptPanel", rightContainer.transform, panelSprite, UIDesignTokens.LinenPanel);
            StretchFull(emptyPrompt.GetComponent<RectTransform>());
            Text epTxt = CreateText("EmptyPromptText", emptyPrompt.transform, uiFont,
                "Belum ada menu dipilih\n\nPilih salah satu hidangan di panel kiri atau pindai kartu AR (MKR-01 s/d MKR-10) untuk melihat porsi 3D dan rincian nutrisi.",
                UIDesignTokens.Font14, FontStyle.Normal, TextAnchor.MiddleCenter, UIDesignTokens.InkMetadata);
            epTxt.lineSpacing = 1.35f;
            StretchFull(epTxt.rectTransform, UIDesignTokens.Space24, UIDesignTokens.Space24, UIDesignTokens.Space24, UIDesignTokens.Space24);

            GameObject menuInfoCard = CreateSlicedPanel("MenuInfoPanel", rightContainer.transform, panelSprite, UIDesignTokens.LinenPanel);
            StretchFull(menuInfoCard.GetComponent<RectTransform>());
            VerticalLayoutGroup mcVLG = menuInfoCard.AddComponent<VerticalLayoutGroup>();
            mcVLG.padding = new RectOffset(20, 20, 16, 16);
            mcVLG.spacing = UIDesignTokens.Space16;
            mcVLG.childAlignment = TextAnchor.UpperLeft;
            mcVLG.childControlWidth = true;
            mcVLG.childControlHeight = true;
            mcVLG.childForceExpandWidth = true;
            mcVLG.childForceExpandHeight = false;

            // Bottom Sheet Drag Handle (visible ONLY in portrait mode; tap or drag to Peek/Half/Expanded)
            GameObject dragHandleObj = new GameObject("BottomSheetDragHandle", typeof(RectTransform), typeof(Image), typeof(BottomSheetHandle), typeof(LayoutElement));
            dragHandleObj.transform.SetParent(menuInfoCard.transform, false);
            dragHandleObj.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.01f); // transparent hit area
            LayoutElement dhLE = dragHandleObj.GetComponent<LayoutElement>();
            dhLE.preferredHeight = 28f;
            dhLE.minHeight = 28f;
            dhLE.flexibleHeight = 0f;
            BottomSheetHandle sheetHandle = dragHandleObj.GetComponent<BottomSheetHandle>();

            GameObject handlePill = CreateSlicedPanel("HandlePill", dragHandleObj.transform, chipPillSprite, UIDesignTokens.StoneBorder);
            RectTransform hpRT = handlePill.GetComponent<RectTransform>();
            hpRT.anchorMin = new Vector2(0.5f, 0.5f);
            hpRT.anchorMax = new Vector2(0.5f, 0.5f);
            hpRT.pivot = new Vector2(0.5f, 0.5f);
            hpRT.sizeDelta = new Vector2(56f, 6f);
            handlePill.GetComponent<Image>().raycastTarget = false;
            dragHandleObj.SetActive(false);

            // 3A. Header (28px breadcrumb + 32x32 close icon top-right)
            GameObject mcHeader = new GameObject("DetailHeaderRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            mcHeader.transform.SetParent(menuInfoCard.transform, false);
            var mchLE = mcHeader.AddComponent<LayoutElement>();
            mchLE.preferredHeight = UIDesignTokens.CloseIconSize;
            mchLE.minHeight = UIDesignTokens.CloseIconSize;
            mchLE.flexibleHeight = 0f;
            HorizontalLayoutGroup mchHLG = mcHeader.GetComponent<HorizontalLayoutGroup>();
            mchHLG.spacing = UIDesignTokens.Space8;
            mchHLG.childAlignment = TextAnchor.MiddleLeft;
            mchHLG.childControlWidth = true;
            mchHLG.childControlHeight = true;
            mchHLG.childForceExpandWidth = false;
            mchHLG.childForceExpandHeight = false;

            Text catBadgeTxt = CreateText("MenuCategoryBadgeText", mcHeader.transform, uiFont, "Hidangan Utama · MKR-01", UIDesignTokens.Font12, FontStyle.Bold, TextAnchor.MiddleLeft, UIDesignTokens.InkMetadata);
            var cbTextLE = catBadgeTxt.gameObject.AddComponent<LayoutElement>();
            cbTextLE.flexibleWidth = 1f;
            cbTextLE.preferredHeight = UIDesignTokens.BreadcrumbHeight;

            // Keep codeBadgeTxt inactive in hierarchy to preserve serialized field slot cleanly
            Text codeBadgeTxt = CreateText("MenuCodeBadgeText", mcHeader.transform, uiFont, "MKR-01", UIDesignTokens.Font12, FontStyle.Bold, TextAnchor.MiddleCenter, UIDesignTokens.InkMetadata);
            codeBadgeTxt.gameObject.SetActive(false);

            // 32x32 Close Icon Button ("Tutup")
            Button closeMenuBtn = CreateIconButton("CloseMenuCardButton", mcHeader.transform, radius8Sprite, iconClose, UIDesignTokens.ChipInactiveBg, UIDesignTokens.InkPrimary, "Tutup");
            var closeLE = closeMenuBtn.gameObject.AddComponent<LayoutElement>();
            closeLE.preferredWidth = UIDesignTokens.CloseIconSize;
            closeLE.minWidth = UIDesignTokens.CloseIconSize;
            closeLE.preferredHeight = UIDesignTokens.CloseIconSize;
            closeLE.minHeight = UIDesignTokens.CloseIconSize;

            // Scrollable detail body (consistent 16px section spacing, zero empty void, natural description height)
            GameObject detailScrollObj = new GameObject("DetailBodyScroll", typeof(RectTransform), typeof(ScrollRect), typeof(LayoutElement));
            detailScrollObj.transform.SetParent(menuInfoCard.transform, false);
            detailScrollObj.GetComponent<LayoutElement>().flexibleHeight = 1f;
            ScrollRect detailScroll = detailScrollObj.GetComponent<ScrollRect>();
            detailScroll.horizontal = false;
            detailScroll.vertical = true;
            detailScroll.scrollSensitivity = 28f;

            GameObject detailViewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
            detailViewport.transform.SetParent(detailScrollObj.transform, false);
            StretchFull(detailViewport.GetComponent<RectTransform>());
            detailViewport.GetComponent<Image>().color = new Color(1, 1, 1, 0.01f);
            detailViewport.GetComponent<Mask>().showMaskGraphic = false;
            detailScroll.viewport = detailViewport.GetComponent<RectTransform>();

            GameObject detailBody = new GameObject("DetailBodyContent", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            detailBody.transform.SetParent(detailViewport.transform, false);
            RectTransform dbRT = detailBody.GetComponent<RectTransform>();
            dbRT.anchorMin = new Vector2(0f, 1f);
            dbRT.anchorMax = new Vector2(1f, 1f);
            dbRT.pivot = new Vector2(0.5f, 1f);
            dbRT.anchoredPosition = Vector2.zero;
            dbRT.sizeDelta = Vector2.zero;
            VerticalLayoutGroup dbVLG = detailBody.GetComponent<VerticalLayoutGroup>();
            dbVLG.spacing = UIDesignTokens.Space16;
            dbVLG.childAlignment = TextAnchor.UpperLeft;
            dbVLG.childControlWidth = true;
            dbVLG.childControlHeight = true;
            dbVLG.childForceExpandWidth = true;
            dbVLG.childForceExpandHeight = false;
            detailBody.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            detailScroll.content = dbRT;

            // Title & Price group
            GameObject titleGroup = new GameObject("TitlePriceGroup", typeof(RectTransform), typeof(VerticalLayoutGroup));
            titleGroup.transform.SetParent(detailBody.transform, false);
            VerticalLayoutGroup tgVLG = titleGroup.GetComponent<VerticalLayoutGroup>();
            tgVLG.spacing = UIDesignTokens.Space4;
            tgVLG.childControlWidth = true;
            tgVLG.childControlHeight = true;
            tgVLG.childForceExpandWidth = true;
            tgVLG.childForceExpandHeight = false;

            Text menuTitleTxt = CreateText("MenuTitleText", titleGroup.transform, uiFont, "Nama Menu", UIDesignTokens.Font24, FontStyle.Bold, TextAnchor.UpperLeft, UIDesignTokens.InkPrimary);
            menuTitleTxt.lineSpacing = 1.12f;

            Text menuPriceTxt = CreateText("MenuPriceText", titleGroup.transform, uiFont, "Rp 0", UIDesignTokens.Font18, FontStyle.Bold, TextAnchor.MiddleLeft, UIDesignTokens.AccentActive);

            // Description: NO fixed height (ContentSizeFitter via VerticalLayoutGroup natural text height)
            Text menuDescTxt = CreateText("MenuDescriptionText", detailBody.transform, uiFont, "Deskripsi menu...", UIDesignTokens.Font14, FontStyle.Normal, TextAnchor.UpperLeft, UIDesignTokens.ChipInactiveText);
            menuDescTxt.lineSpacing = 1.35f;

            // 3C. Info Cards (Flame + Chili icons, 18px bold value, 12px label, equal width & height)
            GameObject nutriRow = new GameObject("NutriGridRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            nutriRow.transform.SetParent(detailBody.transform, false);
            var nrLE = nutriRow.AddComponent<LayoutElement>();
            nrLE.preferredHeight = 76f;
            nrLE.minHeight = 76f;
            nrLE.flexibleHeight = 0f;
            HorizontalLayoutGroup nrHLG = nutriRow.GetComponent<HorizontalLayoutGroup>();
            nrHLG.spacing = UIDesignTokens.Space12;
            nrHLG.childControlWidth = true;
            nrHLG.childControlHeight = true;
            nrHLG.childForceExpandWidth = true;
            nrHLG.childForceExpandHeight = true;

            Text calTxt = CreateMetricInfoCard("CaloriesBox", "MenuCaloriesText", nutriRow.transform, radius8Sprite, iconFlame, uiFont, "720 kkal", "Energi");
            Text spcTxt = CreateMetricInfoCard("SpiceBox", "MenuSpiceText", nutriRow.transform, radius8Sprite, iconChili, uiFont, "Tidak Pedas", "Kepedasan");

            // 3D. Allergens: "Alergen" label above colored soft-warning chips container
            GameObject allergenSection = new GameObject("AllergenSection", typeof(RectTransform), typeof(VerticalLayoutGroup));
            allergenSection.transform.SetParent(detailBody.transform, false);
            VerticalLayoutGroup alVLG = allergenSection.GetComponent<VerticalLayoutGroup>();
            alVLG.spacing = UIDesignTokens.Space8;
            alVLG.childControlWidth = true;
            alVLG.childControlHeight = true;
            alVLG.childForceExpandWidth = true;
            alVLG.childForceExpandHeight = false;

            CreateText("AllergenSectionLabel", allergenSection.transform, uiFont, "Alergen", UIDesignTokens.Font12, FontStyle.Bold, TextAnchor.MiddleLeft, UIDesignTokens.InkMetadata);

            GameObject allergenChipsRow = new GameObject("AllergenChipsRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            allergenChipsRow.transform.SetParent(allergenSection.transform, false);
            var acChipLE = allergenChipsRow.AddComponent<LayoutElement>();
            acChipLE.preferredHeight = 28f;
            acChipLE.flexibleHeight = 0f;
            HorizontalLayoutGroup acChipHLG = allergenChipsRow.GetComponent<HorizontalLayoutGroup>();
            acChipHLG.spacing = UIDesignTokens.Space8;
            acChipHLG.childAlignment = TextAnchor.MiddleLeft;
            acChipHLG.childControlWidth = true;
            acChipHLG.childControlHeight = true;
            acChipHLG.childForceExpandWidth = false;
            acChipHLG.childForceExpandHeight = false;

            // Legacy text fallback kept hidden when chips are populated
            Text allTxt = CreateText("MenuAllergenText", allergenSection.transform, uiFont, "Alergen: -", UIDesignTokens.Font12, FontStyle.Normal, TextAnchor.MiddleLeft, UIDesignTokens.InkMetadata);
            allTxt.gameObject.SetActive(false);

            // 3D-2. Ingredients ("Bahan") Interactive List (bidirectional highlight with Stage numbered pins)
            GameObject ingredientsSection = new GameObject("IngredientsSection", typeof(RectTransform), typeof(VerticalLayoutGroup));
            ingredientsSection.transform.SetParent(detailBody.transform, false);
            VerticalLayoutGroup ingVLG = ingredientsSection.GetComponent<VerticalLayoutGroup>();
            ingVLG.spacing = UIDesignTokens.Space8;
            ingVLG.childControlWidth = true;
            ingVLG.childControlHeight = true;
            ingVLG.childForceExpandWidth = true;
            ingVLG.childForceExpandHeight = false;

            CreateText("IngredientsSectionLabel", ingredientsSection.transform, uiFont, "Bahan (ketuk atau arahkan untuk sorot di 3D)", UIDesignTokens.Font12, FontStyle.Bold, TextAnchor.MiddleLeft, UIDesignTokens.InkMetadata);

            GameObject ingredientsListContainer = new GameObject("IngredientsListContainer", typeof(RectTransform), typeof(VerticalLayoutGroup));
            ingredientsListContainer.transform.SetParent(ingredientsSection.transform, false);
            VerticalLayoutGroup ilcVLG = ingredientsListContainer.GetComponent<VerticalLayoutGroup>();
            ilcVLG.spacing = 6f;
            ilcVLG.childControlWidth = true;
            ilcVLG.childControlHeight = true;
            ilcVLG.childForceExpandWidth = true;
            ilcVLG.childForceExpandHeight = false;

            // 3E. Model 3D Credit: 1 line, 11px, #6B6258
            Text creatorTxt = CreateText("AssetCreatorText", detailBody.transform, uiFont, "Model 3D: Tim 1 · 3D Modeler", UIDesignTokens.Font11, FontStyle.Normal, TextAnchor.MiddleLeft, UIDesignTokens.InkMetadata);

            Text pendingTxt = CreateText("ModelStatusNoticeText", detailBody.transform, uiFont, "", UIDesignTokens.Font12, FontStyle.Bold, TextAnchor.MiddleLeft, UIDesignTokens.AccentActive);
            pendingTxt.gameObject.SetActive(false);

            // 3F & 3G. STICKY BOTTOM FOOTER (Hairline + Stepper/Subtotal + 52px Full-width CTA)
            GameObject stickyFooter = new GameObject("DetailStickyFooter", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            stickyFooter.transform.SetParent(menuInfoCard.transform, false);
            var sfLE = stickyFooter.GetComponent<LayoutElement>();
            sfLE.flexibleHeight = 0f;
            VerticalLayoutGroup sfVLG = stickyFooter.GetComponent<VerticalLayoutGroup>();
            sfVLG.spacing = UIDesignTokens.Space12;
            sfVLG.childControlWidth = true;
            sfVLG.childControlHeight = true;
            sfVLG.childForceExpandWidth = true;
            sfVLG.childForceExpandHeight = false;

            CreateDivider(stickyFooter.transform, dividerSprite, 2f);

            GameObject qtyRow = new GameObject("QtyRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            qtyRow.transform.SetParent(stickyFooter.transform, false);
            var qtyRowLE = qtyRow.AddComponent<LayoutElement>();
            qtyRowLE.preferredHeight = UIDesignTokens.StepperHeight;
            qtyRowLE.minHeight = UIDesignTokens.StepperHeight;
            qtyRowLE.flexibleHeight = 0f;
            HorizontalLayoutGroup qrHLG = qtyRow.GetComponent<HorizontalLayoutGroup>();
            qrHLG.spacing = UIDesignTokens.Space12;
            qrHLG.childAlignment = TextAnchor.MiddleLeft;
            qrHLG.childControlWidth = true;
            qrHLG.childControlHeight = true;
            qrHLG.childForceExpandWidth = false;
            qrHLG.childForceExpandHeight = false;

            // Unified 44px stepper container (same background for -, number, +)
            GameObject stepperContainer = CreateSlicedPanel("QtyStepperContainer", qtyRow.transform, radius8Sprite, UIDesignTokens.ChipInactiveBg);
            var stpLE = stepperContainer.AddComponent<LayoutElement>();
            stpLE.preferredWidth = 132f;
            stpLE.minWidth = 132f;
            stpLE.flexibleWidth = 0f;
            stpLE.preferredHeight = UIDesignTokens.StepperHeight;
            stpLE.minHeight = UIDesignTokens.StepperHeight;
            stpLE.flexibleHeight = 0f;
            HorizontalLayoutGroup stpHLG = stepperContainer.AddComponent<HorizontalLayoutGroup>();
            stpHLG.spacing = 0f;
            stpHLG.childAlignment = TextAnchor.MiddleCenter;
            stpHLG.childControlWidth = true;
            stpHLG.childControlHeight = true;
            stpHLG.childForceExpandWidth = false;
            stpHLG.childForceExpandHeight = false;

            Button qtyMinusBtn = CreateStyledButton("QtyMinusButton", stepperContainer.transform, radius8Sprite, uiFont, "-", UIDesignTokens.Font18, UIDesignTokens.ChipInactiveBg, UIDesignTokens.InkPrimary);
            var qmLE = qtyMinusBtn.gameObject.AddComponent<LayoutElement>();
            qmLE.preferredWidth = UIDesignTokens.StepperHeight;
            qmLE.preferredHeight = UIDesignTokens.StepperHeight;

            Text selectedQtyTxt = CreateText("SelectedQtyText", stepperContainer.transform, uiFont, "1", UIDesignTokens.Font16, FontStyle.Bold, TextAnchor.MiddleCenter, UIDesignTokens.InkPrimary);
            var sqLE = selectedQtyTxt.gameObject.AddComponent<LayoutElement>();
            sqLE.preferredWidth = UIDesignTokens.StepperHeight;
            sqLE.preferredHeight = UIDesignTokens.StepperHeight;

            Button qtyPlusBtn = CreateStyledButton("QtyPlusButton", stepperContainer.transform, radius8Sprite, uiFont, "+", UIDesignTokens.Font18, UIDesignTokens.ChipInactiveBg, UIDesignTokens.InkPrimary);
            var qpLE = qtyPlusBtn.gameObject.AddComponent<LayoutElement>();
            qpLE.preferredWidth = UIDesignTokens.StepperHeight;
            qpLE.preferredHeight = UIDesignTokens.StepperHeight;

            // Subtotal: right-aligned, 14px, dark ink (NOT orange)
            Text orderLinePrevTxt = CreateText("OrderLinePreviewText", qtyRow.transform, uiFont, "Subtotal: Rp 0", UIDesignTokens.Font14, FontStyle.Normal, TextAnchor.MiddleRight, UIDesignTokens.InkPrimary);
            orderLinePrevTxt.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            // Sticky 52px Full-Width CTA
            Button addCartBtn = CreateStyledButton("AddToCartButton", stickyFooter.transform, radius8Sprite, uiFont, "Tambah ke Pesanan", UIDesignTokens.Font16, UIDesignTokens.AccentActive, UIDesignTokens.OffWhite);
            addCartBtn.gameObject.AddComponent<LayoutElement>().preferredHeight = UIDesignTokens.PrimaryCtaHeight;

            // ----- TOAST BANNER -----
            GameObject toastObj = CreateSlicedPanel("ToastBanner", arHudPanel.transform, radius8Sprite, UIDesignTokens.SageReady);
            RectTransform toastRT = toastObj.GetComponent<RectTransform>();
            toastRT.anchorMin = new Vector2(0.5f, 1f);
            toastRT.anchorMax = new Vector2(0.5f, 1f);
            toastRT.pivot = new Vector2(0.5f, 1f);
            toastRT.anchoredPosition = new Vector2(0f, -80f);
            toastRT.sizeDelta = new Vector2(460f, UIDesignTokens.StepperHeight);
            Text toastMsgTxt = CreateText("ToastMessageText", toastObj.transform, uiFont, "", UIDesignTokens.Font14, FontStyle.Bold, TextAnchor.MiddleCenter, UIDesignTokens.OffWhite);
            StretchFull(toastMsgTxt.rectTransform, 16, 16, 4, 4);

            // =================================================================
            //  SCREEN 3: ORDER CART MODAL
            // =================================================================
            GameObject cartBackdrop = CreateImagePanel("CartDrawerPanel", canvasObj.transform, null, UIDesignTokens.OverlayDim);
            StretchFull(cartBackdrop.GetComponent<RectTransform>());

            GameObject cartCard = CreateSlicedPanel("CartCard", cartBackdrop.transform, panelSprite, UIDesignTokens.LinenPanel);
            RectTransform cartCardRT = cartCard.GetComponent<RectTransform>();
            cartCardRT.anchorMin = new Vector2(0.16f, 0.08f);
            cartCardRT.anchorMax = new Vector2(0.84f, 0.92f);
            cartCardRT.offsetMin = Vector2.zero;
            cartCardRT.offsetMax = Vector2.zero;

            VerticalLayoutGroup cartVLG = cartCard.AddComponent<VerticalLayoutGroup>();
            cartVLG.padding = new RectOffset(32, 32, 24, 24);
            cartVLG.spacing = UIDesignTokens.Space16;
            cartVLG.childControlWidth = true;
            cartVLG.childControlHeight = true;
            cartVLG.childForceExpandWidth = true;
            cartVLG.childForceExpandHeight = false;

            GameObject cartHdr = new GameObject("CartHeaderRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            cartHdr.transform.SetParent(cartCard.transform, false);
            var chLE = cartHdr.AddComponent<LayoutElement>();
            chLE.preferredHeight = UIDesignTokens.StepperHeight;
            chLE.flexibleHeight = 0f;
            HorizontalLayoutGroup chHLG = cartHdr.GetComponent<HorizontalLayoutGroup>();
            chHLG.spacing = UIDesignTokens.Space8;
            chHLG.childControlWidth = true;
            chHLG.childControlHeight = true;
            chHLG.childForceExpandWidth = false;

            Text cartHdrTitle = CreateText("CartTitle", cartHdr.transform, uiFont, "Ringkasan Pesanan", UIDesignTokens.Font24, FontStyle.Bold, TextAnchor.MiddleLeft, UIDesignTokens.InkPrimary);
            cartHdrTitle.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            Button tblMinusBtn = CreateStyledButton("TableMinusBtn", cartHdr.transform, radius8Sprite, uiFont, "-", UIDesignTokens.Font18, UIDesignTokens.ChipInactiveBg, UIDesignTokens.InkPrimary);
            tblMinusBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = UIDesignTokens.StepperHeight;
            GameObject tblBox = CreateSlicedPanel("TableNumBox", cartHdr.transform, radius8Sprite, UIDesignTokens.SelectedSand);
            tblBox.AddComponent<LayoutElement>().preferredWidth = 104f;
            Text tblNumTxt = CreateText("TableNumberText", tblBox.transform, uiFont, "Meja 04", UIDesignTokens.Font16, FontStyle.Bold, TextAnchor.MiddleCenter, UIDesignTokens.InkPrimary);
            StretchFull(tblNumTxt.rectTransform);
            Button tblPlusBtn = CreateStyledButton("TablePlusBtn", cartHdr.transform, radius8Sprite, uiFont, "+", UIDesignTokens.Font18, UIDesignTokens.ChipInactiveBg, UIDesignTokens.InkPrimary);
            tblPlusBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = UIDesignTokens.StepperHeight;

            CreateSpacer(cartHdr.transform, UIDesignTokens.Space8);
            Button closeCartBtn = CreateStyledButton("CloseCartButton", cartHdr.transform, radius8Sprite, uiFont, "Tutup", UIDesignTokens.Font14, UIDesignTokens.ChipInactiveBg, UIDesignTokens.ChipInactiveText);
            closeCartBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 88f;

            GameObject scrollArea = CreateSlicedPanel("CartScrollArea", cartCard.transform, radius8Sprite, UIDesignTokens.LinenPanel);
            scrollArea.AddComponent<LayoutElement>().flexibleHeight = 1f;
            ScrollRect scrollRect = scrollArea.AddComponent<ScrollRect>();
            scrollRect.horizontal = false;
            scrollRect.vertical = true;
            scrollRect.scrollSensitivity = 32f;

            GameObject viewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
            viewport.transform.SetParent(scrollArea.transform, false);
            StretchFull(viewport.GetComponent<RectTransform>(), 4, 4, 4, 4);
            viewport.GetComponent<Image>().color = new Color(1, 1, 1, 0.01f);
            viewport.GetComponent<Mask>().showMaskGraphic = false;
            scrollRect.viewport = viewport.GetComponent<RectTransform>();

            GameObject itemsContainer = new GameObject("CartItemsContainer", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            itemsContainer.transform.SetParent(viewport.transform, false);
            RectTransform icRT = itemsContainer.GetComponent<RectTransform>();
            icRT.anchorMin = new Vector2(0f, 1f);
            icRT.anchorMax = new Vector2(1f, 1f);
            icRT.pivot = new Vector2(0.5f, 1f);
            icRT.anchoredPosition = Vector2.zero;
            icRT.sizeDelta = Vector2.zero;
            VerticalLayoutGroup icVLG = itemsContainer.GetComponent<VerticalLayoutGroup>();
            icVLG.spacing = UIDesignTokens.Space8;
            icVLG.childControlWidth = true;
            icVLG.childControlHeight = true;
            icVLG.childForceExpandWidth = true;
            icVLG.childForceExpandHeight = false;
            itemsContainer.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scrollRect.content = icRT;

            Text emptyTxt = CreateText("CartEmptyText", viewport.transform, uiFont,
                "Belum ada hidangan di pesanan Anda.\nTekan 'Kembali ke Katalog' untuk memilih menu dan menekan 'Tambah ke Pesanan'.",
                UIDesignTokens.Font16, FontStyle.Normal, TextAnchor.MiddleCenter, UIDesignTokens.InkMetadata);
            emptyTxt.lineSpacing = 1.3f;
            StretchFull(emptyTxt.rectTransform, 24, 24, 24, 24);

            GameObject rowTemplate = CreateSlicedPanel("CartItemRowTemplate", itemsContainer.transform, radius8Sprite, UIDesignTokens.AlabasterSurface);
            rowTemplate.AddComponent<LayoutElement>().preferredHeight = 76f;
            HorizontalLayoutGroup rowHLG = rowTemplate.AddComponent<HorizontalLayoutGroup>();
            rowHLG.padding = new RectOffset(16, 14, 12, 12);
            rowHLG.spacing = UIDesignTokens.Space12;
            rowHLG.childAlignment = TextAnchor.MiddleLeft;
            rowHLG.childControlWidth = true;
            rowHLG.childControlHeight = true;
            rowHLG.childForceExpandWidth = false;

            GameObject leftCol = new GameObject("ItemLeftCol", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            leftCol.transform.SetParent(rowTemplate.transform, false);
            leftCol.GetComponent<LayoutElement>().flexibleWidth = 1f;
            VerticalLayoutGroup lcVLG = leftCol.GetComponent<VerticalLayoutGroup>();
            lcVLG.spacing = 2f;
            lcVLG.childControlWidth = true;
            lcVLG.childControlHeight = true;

            CreateText("ItemNameText", leftCol.transform, uiFont, "Nama Menu", UIDesignTokens.Font16, FontStyle.Bold, TextAnchor.MiddleLeft, UIDesignTokens.InkPrimary);
            CreateText("ItemUnitPriceText", leftCol.transform, uiFont, "Rp 0 / porsi", UIDesignTokens.Font14, FontStyle.Normal, TextAnchor.MiddleLeft, UIDesignTokens.InkMetadata);

            GameObject qtyCtrl = new GameObject("QtyControls", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            qtyCtrl.transform.SetParent(rowTemplate.transform, false);
            qtyCtrl.GetComponent<LayoutElement>().preferredWidth = 136f;
            HorizontalLayoutGroup qcHLG = qtyCtrl.GetComponent<HorizontalLayoutGroup>();
            qcHLG.spacing = UIDesignTokens.Space4;
            qcHLG.childControlWidth = true;
            qcHLG.childControlHeight = true;
            qcHLG.childForceExpandWidth = false;

            Button rowMinusBtn = CreateStyledButton("MinusBtn", qtyCtrl.transform, radius8Sprite, uiFont, "-", UIDesignTokens.Font18, UIDesignTokens.LinenPanel, UIDesignTokens.InkPrimary);
            rowMinusBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = UIDesignTokens.StepperHeight;
            Text rowQtyTxt = CreateText("QtyText", qtyCtrl.transform, uiFont, "1", UIDesignTokens.Font16, FontStyle.Bold, TextAnchor.MiddleCenter, UIDesignTokens.InkPrimary);
            rowQtyTxt.gameObject.AddComponent<LayoutElement>().preferredWidth = 38f;
            Button rowPlusBtn = CreateStyledButton("PlusBtn", qtyCtrl.transform, radius8Sprite, uiFont, "+", UIDesignTokens.Font18, UIDesignTokens.LinenPanel, UIDesignTokens.InkPrimary);
            rowPlusBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = UIDesignTokens.StepperHeight;

            Text rowLineTotalTxt = CreateText("LineTotalText", rowTemplate.transform, uiFont, "Rp 0", UIDesignTokens.Font16, FontStyle.Bold, TextAnchor.MiddleRight, UIDesignTokens.AccentActive);
            rowLineTotalTxt.gameObject.AddComponent<LayoutElement>().preferredWidth = 132f;

            Button rowRemoveBtn = CreateStyledButton("RemoveBtn", rowTemplate.transform, radius8Sprite, uiFont, "Hapus", UIDesignTokens.Font14, UIDesignTokens.RustDanger, UIDesignTokens.OffWhite);
            rowRemoveBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 76f;

            GameObject billBox = CreateSlicedPanel("BillingSummaryBox", cartCard.transform, radius8Sprite, UIDesignTokens.AlabasterSurface);
            billBox.AddComponent<LayoutElement>().preferredHeight = 148f;
            VerticalLayoutGroup billVLG = billBox.AddComponent<VerticalLayoutGroup>();
            billVLG.padding = new RectOffset(20, 20, 12, 12);
            billVLG.spacing = UIDesignTokens.Space4;
            billVLG.childControlWidth = true;
            billVLG.childControlHeight = true;
            billVLG.childForceExpandHeight = true;

            Text subTxt = CreateBillRow(billBox.transform, uiFont, "Subtotal Menu", UIDesignTokens.Font14, UIDesignTokens.InkPrimary, UIDesignTokens.InkPrimary);
            Text taxTxt = CreateBillRow(billBox.transform, uiFont, "Pajak Restoran (PB1 10%)", UIDesignTokens.Font14, UIDesignTokens.InkMetadata, UIDesignTokens.InkMetadata);
            Text svcTxt = CreateBillRow(billBox.transform, uiFont, "Biaya Layanan (5%)", UIDesignTokens.Font14, UIDesignTokens.InkMetadata, UIDesignTokens.InkMetadata);
            CreateDivider(billBox.transform, dividerSprite, UIDesignTokens.Space8);
            Text grandTxt = CreateBillRow(billBox.transform, uiFont, "Total Bayar", UIDesignTokens.Font18, UIDesignTokens.InkPrimary, UIDesignTokens.AccentActive, true);

            GameObject cartFooter = new GameObject("CartFooterRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            cartFooter.transform.SetParent(cartCard.transform, false);
            var cfLE = cartFooter.AddComponent<LayoutElement>();
            cfLE.preferredHeight = UIDesignTokens.PrimaryCtaHeight;
            cfLE.flexibleHeight = 0f;
            HorizontalLayoutGroup cfHLG = cartFooter.GetComponent<HorizontalLayoutGroup>();
            cfHLG.spacing = UIDesignTokens.Space12;
            cfHLG.childControlWidth = true;
            cfHLG.childControlHeight = true;
            cfHLG.childForceExpandWidth = true;

            Button continueBtn = CreateStyledButton("ContinueBrowseButton", cartFooter.transform, radius8Sprite, uiFont, "Kembali ke Katalog", UIDesignTokens.Font16, UIDesignTokens.ChipInactiveBg, UIDesignTokens.ChipInactiveText);
            Button checkoutBtn = CreateStyledButton("CheckoutButton", cartFooter.transform, radius8Sprite, uiFont, "Kirim Pesanan", UIDesignTokens.Font16, UIDesignTokens.AccentActive, UIDesignTokens.OffWhite);

            // =================================================================
            //  SCREEN 4: ORDER CONFIRMATION MODAL
            // =================================================================
            GameObject orderSuccessBackdrop = CreateImagePanel("OrderSuccessPanel", canvasObj.transform, null, UIDesignTokens.OverlayDim);
            StretchFull(orderSuccessBackdrop.GetComponent<RectTransform>());

            GameObject orderCard = CreateSlicedPanel("OrderSuccessCard", orderSuccessBackdrop.transform, panelSprite, UIDesignTokens.LinenPanel);
            RectTransform ocRT = orderCard.GetComponent<RectTransform>();
            ocRT.anchorMin = new Vector2(0.24f, 0.14f);
            ocRT.anchorMax = new Vector2(0.76f, 0.86f);
            ocRT.offsetMin = Vector2.zero;
            ocRT.offsetMax = Vector2.zero;

            VerticalLayoutGroup ocVLG = orderCard.AddComponent<VerticalLayoutGroup>();
            ocVLG.padding = new RectOffset(36, 36, 28, 28);
            ocVLG.spacing = UIDesignTokens.Space16;
            ocVLG.childAlignment = TextAnchor.UpperCenter;
            ocVLG.childControlWidth = true;
            ocVLG.childControlHeight = true;
            ocVLG.childForceExpandWidth = true;
            ocVLG.childForceExpandHeight = false;

            GameObject iconChkWrap = new GameObject("CheckWrap", typeof(RectTransform));
            iconChkWrap.transform.SetParent(orderCard.transform, false);
            iconChkWrap.AddComponent<LayoutElement>().preferredHeight = 52f;
            GameObject iconChk = CreateImagePanel("SuccessIcon", iconChkWrap.transform, iconCheck, UIDesignTokens.SageReady);
            RectTransform chkRT = iconChk.GetComponent<RectTransform>();
            chkRT.anchorMin = new Vector2(0.5f, 0.5f);
            chkRT.anchorMax = new Vector2(0.5f, 0.5f);
            chkRT.sizeDelta = new Vector2(52f, 52f);

            Text osTitle = CreateText("OrderSuccessTitle", orderCard.transform, uiFont, "Pesanan Diterima", UIDesignTokens.Font24, FontStyle.Bold, TextAnchor.MiddleCenter, UIDesignTokens.InkPrimary);
            osTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 32f;

            CreateDivider(orderCard.transform, dividerSprite, UIDesignTokens.Space8);

            GameObject receiptBox = CreateSlicedPanel("ReceiptBox", orderCard.transform, radius8Sprite, UIDesignTokens.AlabasterSurface);
            receiptBox.AddComponent<LayoutElement>().flexibleHeight = 1f;
            Text orderReceiptTxt = CreateText("OrderReceiptSummaryText", receiptBox.transform, uiFont, "", UIDesignTokens.Font14, FontStyle.Normal, TextAnchor.MiddleCenter, UIDesignTokens.InkPrimary);
            StretchFull(orderReceiptTxt.rectTransform, 20, 20, 14, 14);

            Button finishOrderBtn = CreateStyledButton("FinishOrderButton", orderCard.transform, radius8Sprite, uiFont, "Kembali ke Beranda", UIDesignTokens.Font16, UIDesignTokens.AccentActive, UIDesignTokens.OffWhite);
            finishOrderBtn.gameObject.AddComponent<LayoutElement>().preferredHeight = UIDesignTokens.PrimaryCtaHeight;

            // =================================================================
            //  MODALS: PANDUAN & TENTANG / LISENSI 80/20
            // =================================================================
            GameObject guideBackdrop = CreateImagePanel("GuideModalPanel", canvasObj.transform, null, UIDesignTokens.OverlayDim);
            StretchFull(guideBackdrop.GetComponent<RectTransform>());
            GameObject guideCard = CreateSlicedPanel("GuideCard", guideBackdrop.transform, panelSprite, UIDesignTokens.LinenPanel);
            RectTransform gcRT = guideCard.GetComponent<RectTransform>();
            gcRT.anchorMin = new Vector2(0.22f, 0.14f);
            gcRT.anchorMax = new Vector2(0.78f, 0.86f);
            gcRT.offsetMin = Vector2.zero;
            gcRT.offsetMax = Vector2.zero;

            VerticalLayoutGroup gcVLG = guideCard.AddComponent<VerticalLayoutGroup>();
            gcVLG.padding = new RectOffset(36, 36, 28, 28);
            gcVLG.spacing = UIDesignTokens.Space16;
            gcVLG.childControlWidth = true;
            gcVLG.childControlHeight = true;
            gcVLG.childForceExpandWidth = true;
            gcVLG.childForceExpandHeight = false;

            Text gTitle = CreateText("GuideTitle", guideCard.transform, uiFont, "Panduan Penggunaan Menu AR", UIDesignTokens.Font24, FontStyle.Bold, TextAnchor.MiddleLeft, UIDesignTokens.InkPrimary);
            gTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 32f;
            CreateDivider(guideCard.transform, dividerSprite, UIDesignTokens.Space8);

            Text gBody = CreateText("GuideBody", guideCard.transform, uiFont,
                "1. Pilih 'Lihat Katalog Menu' di beranda untuk membuka daftar 10 hidangan.\n\n" +
                "2. Saring berdasarkan kategori (Hidangan Utama, Kue & Roti, Minuman), lalu pilih menu untuk menampilkan model 3D skala 1:1 di meja.\n\n" +
                "3. Seret objek 3D untuk memutar 360 derajat, gulir mouse atau cubit layar untuk zoom, dan aktifkan switch 'Label Bahan' untuk melihat komposisi.\n\n" +
                "4. Buka tab 'Pindai Kartu AR' atau tekan angka 1-0 pada keyboard untuk menguji simulasi 10 kartu marker (MKR-01 s/d MKR-10).\n\n" +
                "5. Atur jumlah porsi di panel kanan, tekan 'Tambah ke Pesanan', lalu periksa tagihan di tombol Pesanan. Tekan Esc kapan saja untuk menutup jendela.",
                UIDesignTokens.Font16, FontStyle.Normal, TextAnchor.UpperLeft, UIDesignTokens.InkPrimary);
            gBody.lineSpacing = 1.28f;
            gBody.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            Button closeGuideBtn = CreateStyledButton("CloseGuideButton", guideCard.transform, radius8Sprite, uiFont, "Tutup Panduan", UIDesignTokens.Font16, UIDesignTokens.DarkControl, UIDesignTokens.OffWhite);
            closeGuideBtn.gameObject.AddComponent<LayoutElement>().preferredHeight = UIDesignTokens.PrimaryCtaHeight;

            GameObject creditsBackdrop = CreateImagePanel("CreditsModalPanel", canvasObj.transform, null, UIDesignTokens.OverlayDim);
            StretchFull(creditsBackdrop.GetComponent<RectTransform>());
            GameObject creditsCard = CreateSlicedPanel("CreditsCard", creditsBackdrop.transform, panelSprite, UIDesignTokens.LinenPanel);
            RectTransform crtRT = creditsCard.GetComponent<RectTransform>();
            crtRT.anchorMin = new Vector2(0.20f, 0.12f);
            crtRT.anchorMax = new Vector2(0.80f, 0.88f);
            crtRT.offsetMin = Vector2.zero;
            crtRT.offsetMax = Vector2.zero;

            VerticalLayoutGroup crVLG = creditsCard.AddComponent<VerticalLayoutGroup>();
            crVLG.padding = new RectOffset(36, 36, 28, 28);
            crVLG.spacing = UIDesignTokens.Space16;
            crVLG.childControlWidth = true;
            crVLG.childControlHeight = true;
            crVLG.childForceExpandWidth = true;
            crVLG.childForceExpandHeight = false;

            Text cTitle = CreateText("CreditsTitle", creditsCard.transform, uiFont, "Tentang & Kepatuhan Lisensi (80/20)", UIDesignTokens.Font24, FontStyle.Bold, TextAnchor.MiddleLeft, UIDesignTokens.InkPrimary);
            cTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 32f;
            CreateDivider(creditsCard.transform, dividerSprite, UIDesignTokens.Space8);

            Text auditTxt = CreateText("ComplianceAuditText", creditsCard.transform, uiFont, "", UIDesignTokens.Font14, FontStyle.Normal, TextAnchor.UpperLeft, UIDesignTokens.InkPrimary);
            auditTxt.lineSpacing = 1.3f;
            auditTxt.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            Button closeCreditsBtn = CreateStyledButton("CloseCreditsButton", creditsCard.transform, radius8Sprite, uiFont, "Tutup", UIDesignTokens.Font16, UIDesignTokens.DarkControl, UIDesignTokens.OffWhite);
            closeCreditsBtn.gameObject.AddComponent<LayoutElement>().preferredHeight = UIDesignTokens.PrimaryCtaHeight;

            // =================================================================
            //  WIRING SERIALIZED REFERENCES
            // =================================================================
            SerializedObject stageSO = new SerializedObject(stageCtrl);
            stageSO.FindProperty("previewCamera").objectReferenceValue = previewCam;
            stageSO.FindProperty("stageRawImage").objectReferenceValue = stageRawImage;
            stageSO.FindProperty("stageRectTransform").objectReferenceValue = stageRT;
            stageSO.FindProperty("modelAnchorRoot").objectReferenceValue = arAnchor.transform;
            stageSO.FindProperty("tabletopTransform").objectReferenceValue = tablePlane.transform;
            stageSO.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject overlaySO = new SerializedObject(stageOverlay);
            overlaySO.FindProperty("overlayContainer").objectReferenceValue = stageOverlayRT;
            overlaySO.FindProperty("circlePinSprite").objectReferenceValue = circlePinSprite;
            overlaySO.FindProperty("calloutBgSprite").objectReferenceValue = radius8Sprite;
            overlaySO.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject gestureSO = new SerializedObject(gestureCtrl);
            gestureSO.FindProperty("stageController").objectReferenceValue = stageCtrl;
            gestureSO.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject markerSO = new SerializedObject(markerCtrl);
            markerSO.FindProperty("gestureController").objectReferenceValue = gestureCtrl;
            markerSO.FindProperty("uiManager").objectReferenceValue = uiManager;
            markerSO.FindProperty("stageController").objectReferenceValue = stageCtrl;
            markerSO.FindProperty("stageIngredientOverlay").objectReferenceValue = stageOverlay;
            markerSO.FindProperty("cameraTransform").objectReferenceValue = camObj.transform;
            markerSO.FindProperty("tableSurfaceTransform").objectReferenceValue = tablePlane.transform;
            var modelsProp = markerSO.FindProperty("food3DModels");
            modelsProp.arraySize = foodSlots.Count;
            for (int i = 0; i < foodSlots.Count; i++)
            {
                modelsProp.GetArrayElementAtIndex(i).objectReferenceValue = foodSlots[i];
            }
            markerSO.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject uiSO = new SerializedObject(uiManager);
            uiSO.FindProperty("homeDashboardPanel").objectReferenceValue = homePanel;
            uiSO.FindProperty("homeHubCardRect").objectReferenceValue = homeCardRT;
            uiSO.FindProperty("showcaseTagObj").objectReferenceValue = showcaseTag;
            uiSO.FindProperty("canvasScaler").objectReferenceValue = scaler;
            uiSO.FindProperty("modeTabsWrap").objectReferenceValue = tabsWrap;
            uiSO.FindProperty("drawerModeTabsObj").objectReferenceValue = drawerModeTabs;
            uiSO.FindProperty("drawerTabCatalogButton").objectReferenceValue = drawerCatBtn;
            uiSO.FindProperty("drawerTabARScanButton").objectReferenceValue = drawerARBtn;
            uiSO.FindProperty("bottomSheetHandle").objectReferenceValue = sheetHandle;
            uiSO.FindProperty("gestureHintText").objectReferenceValue = scHint;
            uiSO.FindProperty("scanDescText").objectReferenceValue = scanDesc;
            uiSO.FindProperty("startCatalogFromHomeButton").objectReferenceValue = startCatalogBtn;
            uiSO.FindProperty("startARScanFromHomeButton").objectReferenceValue = startARBtn;
            uiSO.FindProperty("openGuideFromHomeButton").objectReferenceValue = guideHomeBtn;
            uiSO.FindProperty("openCreditsFromHomeButton").objectReferenceValue = creditsHomeBtn;

            uiSO.FindProperty("arViewportHudPanel").objectReferenceValue = arHudPanel;
            uiSO.FindProperty("safeAreaRoot").objectReferenceValue = safeAreaRT;
            uiSO.FindProperty("stageRectTransform").objectReferenceValue = stageRT;
            uiSO.FindProperty("stageController").objectReferenceValue = stageCtrl;
            uiSO.FindProperty("stageIngredientOverlay").objectReferenceValue = stageOverlay;
            uiSO.FindProperty("drawerToggleButton").objectReferenceValue = drawerToggleBtn;
            uiSO.FindProperty("ingredientsListContainer").objectReferenceValue = ingredientsListContainer.transform;
            uiSO.FindProperty("backToHomeButton").objectReferenceValue = backHomeBtn;
            uiSO.FindProperty("tabCatalogButton").objectReferenceValue = tabCatalogBtn;
            uiSO.FindProperty("tabARScanButton").objectReferenceValue = tabARScanBtn;
            uiSO.FindProperty("trackingStatusText").objectReferenceValue = trackingStatusTxt;

            uiSO.FindProperty("leftStudioPanelRect").objectReferenceValue = leftRT;
            uiSO.FindProperty("catalogModeGroup").objectReferenceValue = catalogGroup;
            uiSO.FindProperty("arScanModeGroup").objectReferenceValue = arScanGroup;
            uiSO.FindProperty("filterAllButton").objectReferenceValue = fAllBtn;
            uiSO.FindProperty("filterMainButton").objectReferenceValue = fMainBtn;
            uiSO.FindProperty("filterDessertButton").objectReferenceValue = fDesBtn;
            uiSO.FindProperty("filterDrinkButton").objectReferenceValue = fDrkBtn;
            uiSO.FindProperty("catalogItemsContainer").objectReferenceValue = catContainer.transform;
            uiSO.FindProperty("catalogItemTemplate").objectReferenceValue = catTemplate;
            uiSO.FindProperty("arMarkerButtonsContainer").objectReferenceValue = arContainer.transform;
            uiSO.FindProperty("arMarkerButtonTemplate").objectReferenceValue = arTemplate;
            uiSO.FindProperty("clearStageButton").objectReferenceValue = clearStageBtn;

            uiSO.FindProperty("stagePendingBanner").objectReferenceValue = pendingBanner;
            uiSO.FindProperty("stagePendingTitleText").objectReferenceValue = pbTitle;
            uiSO.FindProperty("stagePendingBodyText").objectReferenceValue = pbBody;
            uiSO.FindProperty("stageControlsBar").objectReferenceValue = stageBar;
            uiSO.FindProperty("reset1To1Button").objectReferenceValue = resetBtn;
            uiSO.FindProperty("stageClearPreviewButton").objectReferenceValue = stageClearBtn;

            uiSO.FindProperty("mainIconSprite").objectReferenceValue = iconMain;
            uiSO.FindProperty("dessertIconSprite").objectReferenceValue = iconDessert;
            uiSO.FindProperty("drinkIconSprite").objectReferenceValue = iconDrink;

            uiSO.FindProperty("menuInfoCardRect").objectReferenceValue = rightRT;
            uiSO.FindProperty("menuInfoPanel").objectReferenceValue = menuInfoCard;
            uiSO.FindProperty("menuEmptyPromptPanel").objectReferenceValue = emptyPrompt;
            uiSO.FindProperty("menuCategoryBadgeText").objectReferenceValue = catBadgeTxt;
            uiSO.FindProperty("menuCodeBadgeText").objectReferenceValue = codeBadgeTxt;
            uiSO.FindProperty("menuTitleText").objectReferenceValue = menuTitleTxt;
            uiSO.FindProperty("menuPriceText").objectReferenceValue = menuPriceTxt;
            uiSO.FindProperty("menuDescriptionText").objectReferenceValue = menuDescTxt;
            uiSO.FindProperty("menuCaloriesText").objectReferenceValue = calTxt;
            uiSO.FindProperty("menuSpiceText").objectReferenceValue = spcTxt;
            uiSO.FindProperty("menuAllergenText").objectReferenceValue = allTxt;
            uiSO.FindProperty("assetCreatorText").objectReferenceValue = creatorTxt;
            uiSO.FindProperty("modelStatusNoticeText").objectReferenceValue = pendingTxt;
            uiSO.FindProperty("closeMenuCardButton").objectReferenceValue = closeMenuBtn;
            uiSO.FindProperty("qtyMinusButton").objectReferenceValue = qtyMinusBtn;
            uiSO.FindProperty("qtyPlusButton").objectReferenceValue = qtyPlusBtn;
            uiSO.FindProperty("selectedQtyText").objectReferenceValue = selectedQtyTxt;
            uiSO.FindProperty("orderLinePreviewText").objectReferenceValue = orderLinePrevTxt;
            uiSO.FindProperty("addToCartButton").objectReferenceValue = addCartBtn;

            uiSO.FindProperty("toastBanner").objectReferenceValue = toastObj;
            uiSO.FindProperty("toastMessageText").objectReferenceValue = toastMsgTxt;

            uiSO.FindProperty("cartDrawerPanel").objectReferenceValue = cartBackdrop;
            uiSO.FindProperty("openCartButton").objectReferenceValue = openCartBtn;
            uiSO.FindProperty("openCartButtonLabelText").objectReferenceValue = openCartLabel;
            uiSO.FindProperty("cartBadgeCountText").objectReferenceValue = cartBadgeTxt;
            uiSO.FindProperty("cartItemsContainer").objectReferenceValue = itemsContainer.transform;
            uiSO.FindProperty("cartEmptyTextObj").objectReferenceValue = emptyTxt.gameObject;
            uiSO.FindProperty("cartItemRowTemplate").objectReferenceValue = rowTemplate;
            uiSO.FindProperty("tableMinusButton").objectReferenceValue = tblMinusBtn;
            uiSO.FindProperty("tablePlusButton").objectReferenceValue = tblPlusBtn;
            uiSO.FindProperty("tableNumberText").objectReferenceValue = tblNumTxt;
            uiSO.FindProperty("cartSubtotalText").objectReferenceValue = subTxt;
            uiSO.FindProperty("cartTaxText").objectReferenceValue = taxTxt;
            uiSO.FindProperty("cartServiceFeeText").objectReferenceValue = svcTxt;
            uiSO.FindProperty("cartGrandTotalText").objectReferenceValue = grandTxt;
            uiSO.FindProperty("closeCartButton").objectReferenceValue = closeCartBtn;
            uiSO.FindProperty("continueBrowseButton").objectReferenceValue = continueBtn;
            uiSO.FindProperty("checkoutButton").objectReferenceValue = checkoutBtn;

            uiSO.FindProperty("orderSuccessPanel").objectReferenceValue = orderSuccessBackdrop;
            uiSO.FindProperty("orderReceiptSummaryText").objectReferenceValue = orderReceiptTxt;
            uiSO.FindProperty("finishOrderButton").objectReferenceValue = finishOrderBtn;
            uiSO.FindProperty("guideModalPanel").objectReferenceValue = guideBackdrop;
            uiSO.FindProperty("closeGuideButton").objectReferenceValue = closeGuideBtn;
            uiSO.FindProperty("creditsModalPanel").objectReferenceValue = creditsBackdrop;
            uiSO.FindProperty("complianceAuditText").objectReferenceValue = auditTxt;
            uiSO.FindProperty("closeCreditsButton").objectReferenceValue = closeCreditsBtn;
            uiSO.ApplyModifiedPropertiesWithoutUndo();

            homePanel.SetActive(true);
            arHudPanel.SetActive(false);
            toastObj.SetActive(false);
            cartBackdrop.SetActive(false);
            orderSuccessBackdrop.SetActive(false);
            guideBackdrop.SetActive(false);
            creditsBackdrop.SetActive(false);
            if (foodSlots.Count > 0 && foodSlots[0] != null) foodSlots[0].SetActive(true);

            bool saved = EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[ARMenuSceneSetup] MainARScene rebuilt with UIDesignTokens Katalog Menu UI. SaveScene={saved}.");
        }

        // =================================================================
        //  HELPER METHODS
        // =================================================================

        private static Sprite EnsureCrispSprite(string assetPath, Vector4 border)
        {
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                bool changed = false;
                if (importer.textureType != TextureImporterType.Sprite) { importer.textureType = TextureImporterType.Sprite; changed = true; }
                if (importer.spriteImportMode != SpriteImportMode.Single) { importer.spriteImportMode = SpriteImportMode.Single; changed = true; }
                if (importer.spriteBorder != border) { importer.spriteBorder = border; changed = true; }
                if (importer.mipmapEnabled) { importer.mipmapEnabled = false; changed = true; }
                if (importer.textureCompression != TextureImporterCompression.Uncompressed) { importer.textureCompression = TextureImporterCompression.Uncompressed; changed = true; }
                if (importer.npotScale != TextureImporterNPOTScale.None) { importer.npotScale = TextureImporterNPOTScale.None; changed = true; }
                if (importer.filterMode != FilterMode.Bilinear) { importer.filterMode = FilterMode.Bilinear; changed = true; }
                if (changed) importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        private static void StretchFull(RectTransform rt, float left = 0f, float right = 0f, float bottom = 0f, float top = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
        }

        private static GameObject CreateImagePanel(string name, Transform parent, Sprite sprite, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            Image img = go.GetComponent<Image>();
            img.color = color;
            if (sprite != null) img.sprite = sprite;
            return go;
        }

        private static GameObject CreateSlicedPanel(string name, Transform parent, Sprite sprite, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            Image img = go.GetComponent<Image>();
            img.color = color;
            if (sprite != null)
            {
                img.sprite = sprite;
                img.type = Image.Type.Sliced;
            }
            return go;
        }

        private static Text CreateText(string name, Transform parent, Font font, string content, int fontSize,
            FontStyle style, TextAnchor align, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            Text txt = go.GetComponent<Text>();
            txt.font = font;
            txt.text = content;
            txt.fontSize = fontSize;
            txt.fontStyle = style;
            txt.alignment = align;
            txt.color = color;
            txt.horizontalOverflow = HorizontalWrapMode.Wrap;
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            txt.raycastTarget = false;
            return txt;
        }

        private static Button CreateStyledButton(string name, Transform parent, Sprite sprite, Font font,
            string label, int fontSize, Color bgColor, Color textColor)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            Image img = go.GetComponent<Image>();
            img.color = bgColor;
            if (sprite != null)
            {
                img.sprite = sprite;
                img.type = Image.Type.Sliced;
            }
            Button btn = go.GetComponent<Button>();
            ConfigureColorBlock(btn);

            Text txt = CreateText("Label", go.transform, font, label, fontSize, FontStyle.Bold, TextAnchor.MiddleCenter, textColor);
            StretchFull(txt.rectTransform, 8, 8, 4, 4);
            return btn;
        }

        private static Button CreateCategoryChip(string name, Transform parent, Sprite pillSprite, Font font, string label, bool isActive)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            Image img = go.GetComponent<Image>();
            img.color = isActive ? UIDesignTokens.AccentActive : UIDesignTokens.ChipInactiveBg;
            if (pillSprite != null)
            {
                img.sprite = pillSprite;
                img.type = Image.Type.Sliced;
            }
            Button btn = go.GetComponent<Button>();
            ConfigureColorBlock(btn);

            HorizontalLayoutGroup hlg = go.GetComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(14, 14, 0, 0);
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            LayoutElement le = go.GetComponent<LayoutElement>();
            le.preferredHeight = UIDesignTokens.CategoryChipHeight;
            le.minHeight = UIDesignTokens.CategoryChipHeight;
            le.flexibleHeight = 0f;

            Text txt = CreateText("Label", go.transform, font, label, UIDesignTokens.Font12, FontStyle.Bold, TextAnchor.MiddleCenter,
                isActive ? UIDesignTokens.OffWhite : UIDesignTokens.ChipInactiveText);
            txt.horizontalOverflow = HorizontalWrapMode.Overflow;
            txt.verticalOverflow = VerticalWrapMode.Truncate;
            return btn;
        }

        private static Button CreateIconButton(string name, Transform parent, Sprite bgSprite, Sprite iconSprite, Color bgColor, Color iconColor, string accessibleName)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            Image img = go.GetComponent<Image>();
            img.color = bgColor;
            if (bgSprite != null)
            {
                img.sprite = bgSprite;
                img.type = Image.Type.Sliced;
            }
            Button btn = go.GetComponent<Button>();
            ConfigureColorBlock(btn);

            GameObject iconObj = CreateImagePanel(accessibleName, go.transform, iconSprite, iconColor);
            StretchFull(iconObj.GetComponent<RectTransform>(), 8, 8, 8, 8);
            iconObj.GetComponent<Image>().raycastTarget = false;
            return btn;
        }

        private static Text CreateMetricInfoCard(string boxName, string valueTextName, Transform parent, Sprite bgSprite, Sprite iconSprite, Font font, string valuePlaceholder, string labelText)
        {
            GameObject box = CreateSlicedPanel(boxName, parent, bgSprite, UIDesignTokens.AlabasterSurface);
            VerticalLayoutGroup vlg = box.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(12, 12, 10, 10);
            vlg.spacing = UIDesignTokens.Space4;
            vlg.childAlignment = TextAnchor.MiddleLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            GameObject topRow = new GameObject("TopRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            topRow.transform.SetParent(box.transform, false);
            topRow.AddComponent<LayoutElement>().preferredHeight = 20f;
            HorizontalLayoutGroup thlg = topRow.GetComponent<HorizontalLayoutGroup>();
            thlg.spacing = 6f;
            thlg.childAlignment = TextAnchor.MiddleLeft;
            thlg.childControlWidth = true;
            thlg.childControlHeight = true;
            thlg.childForceExpandWidth = false;

            GameObject icObj = CreateImagePanel("Icon", topRow.transform, iconSprite, UIDesignTokens.AccentActive);
            var icLE = icObj.AddComponent<LayoutElement>();
            icLE.preferredWidth = 16f;
            icLE.preferredHeight = 16f;
            icObj.GetComponent<Image>().raycastTarget = false;

            Text lbl = CreateText("MetricLabel", topRow.transform, font, labelText, UIDesignTokens.Font12, FontStyle.Normal, TextAnchor.MiddleLeft, UIDesignTokens.InkMetadata);
            lbl.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            Text val = CreateText(valueTextName, box.transform, font, valuePlaceholder, UIDesignTokens.Font18, FontStyle.Bold, TextAnchor.MiddleLeft, UIDesignTokens.InkPrimary);
            val.gameObject.AddComponent<LayoutElement>().preferredHeight = 26f;
            return val;
        }

        private static Scrollbar CreateThinVerticalScrollbar(string name, Transform parent, Sprite handleSprite)
        {
            GameObject sbObj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Scrollbar));
            sbObj.transform.SetParent(parent, false);
            RectTransform rt = sbObj.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(1f, 0f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(UIDesignTokens.ScrollbarWidth, 0f);
            sbObj.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.04f);

            GameObject slidingArea = new GameObject("Sliding Area", typeof(RectTransform));
            slidingArea.transform.SetParent(sbObj.transform, false);
            StretchFull(slidingArea.GetComponent<RectTransform>());

            GameObject handle = CreateSlicedPanel("Handle", slidingArea.transform, handleSprite, UIDesignTokens.ScrollbarHandle);
            RectTransform hRT = handle.GetComponent<RectTransform>();
            StretchFull(hRT);

            Scrollbar sb = sbObj.GetComponent<Scrollbar>();
            sb.handleRect = hRT;
            sb.targetGraphic = handle.GetComponent<Image>();
            sb.direction = Scrollbar.Direction.BottomToTop;
            return sb;
        }

        private static void ConfigureColorBlock(Button btn)
        {
            ColorBlock cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(0.93f, 0.90f, 0.86f, 1f);
            cb.pressedColor = new Color(0.84f, 0.80f, 0.75f, 1f);
            cb.selectedColor = new Color(0.90f, 0.82f, 0.74f, 1f);
            cb.fadeDuration = 0.08f;
            btn.colors = cb;
        }

        private static void CreateFactColumn(Transform parent, Sprite bgSprite, Font font, string headline, string caption)
        {
            GameObject box = CreateSlicedPanel("FactBox_" + headline, parent, bgSprite, UIDesignTokens.AlabasterSurface);
            var boxLE = box.AddComponent<LayoutElement>();
            boxLE.preferredHeight = 64f;
            boxLE.flexibleHeight = 0f;
            VerticalLayoutGroup vlg = box.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(12, 12, 10, 10);
            vlg.spacing = UIDesignTokens.Space4;
            vlg.childAlignment = TextAnchor.MiddleLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            Text val = CreateText("FactValue", box.transform, font, headline, UIDesignTokens.Font16, FontStyle.Bold, TextAnchor.MiddleLeft, UIDesignTokens.InkPrimary);
            val.gameObject.AddComponent<LayoutElement>().preferredHeight = 22f;
            Text cap = CreateText("FactCaption", box.transform, font, caption, UIDesignTokens.Font12, FontStyle.Normal, TextAnchor.MiddleLeft, UIDesignTokens.InkMetadata);
            cap.gameObject.AddComponent<LayoutElement>().preferredHeight = 18f;
        }

        private static Text CreateBillRow(Transform parent, Font font, string label, int fontSize,
            Color labelColor, Color valueColor, bool isBold = false)
        {
            GameObject row = new GameObject("BillRow_" + label, typeof(RectTransform), typeof(HorizontalLayoutGroup));
            row.transform.SetParent(parent, false);
            HorizontalLayoutGroup hlg = row.GetComponent<HorizontalLayoutGroup>();
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;

            FontStyle style = isBold ? FontStyle.Bold : FontStyle.Normal;
            Text lbl = CreateText("Label", row.transform, font, label, fontSize, style, TextAnchor.MiddleLeft, labelColor);
            lbl.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            Text val = CreateText("Value", row.transform, font, "Rp 0", fontSize, FontStyle.Bold, TextAnchor.MiddleRight, valueColor);
            val.gameObject.AddComponent<LayoutElement>().preferredWidth = 190f;
            return val;
        }

        private static void CreateSpacer(Transform parent, float height, bool flexible = false)
        {
            GameObject spacer = new GameObject("Spacer", typeof(RectTransform), typeof(LayoutElement));
            spacer.transform.SetParent(parent, false);
            var le = spacer.GetComponent<LayoutElement>();
            if (flexible) le.flexibleWidth = 1f;
            else le.preferredHeight = height;
        }

        private static void CreateDivider(Transform parent, Sprite dividerSprite, float height)
        {
            GameObject divWrap = new GameObject("DividerWrap", typeof(RectTransform), typeof(LayoutElement));
            divWrap.transform.SetParent(parent, false);
            divWrap.GetComponent<LayoutElement>().preferredHeight = height;

            GameObject divImg = new GameObject("Divider", typeof(RectTransform), typeof(Image));
            divImg.transform.SetParent(divWrap.transform, false);
            RectTransform dRT = divImg.GetComponent<RectTransform>();
            dRT.anchorMin = new Vector2(0f, 0.5f);
            dRT.anchorMax = new Vector2(1f, 0.5f);
            dRT.sizeDelta = new Vector2(0f, 1.2f);
            Image img = divImg.GetComponent<Image>();
            img.color = UIDesignTokens.StoneBorder;
            if (dividerSprite != null) img.sprite = dividerSprite;
            img.raycastTarget = false;
        }
    }
}
