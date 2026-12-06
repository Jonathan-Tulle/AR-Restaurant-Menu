using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ARMenu.Core;
using ARMenu.Data;
using ARMenu.Interaction;
using ARMenu.UI;

namespace ARMenu.EditorTools
{
    /// <summary>
    /// Editor tool: Builds MainARScene.unity with a Warm Natural Minimalist Bistro UI (DESIGN.md).
    /// Zero decorative glow orbs, zero eyebrow pill badges, zero text drop shadows, >= 44px tap targets,
    /// WCAG AA verified Warm Linen + Espresso Ink + single Terracotta accent palette.
    /// </summary>
    public static class ARMenuSceneSetup
    {
        private const string ScenePath = "Assets/Scenes/MainARScene.unity";
        private const string BurgerModelPath = "Assets/Models/Food_01_Burger.fbx";

        private const string PanelSpritePath = "Assets/UI/UI_GlassCard.png";
        private const string ButtonSpritePath = "Assets/UI/UI_ButtonPrimary.png";
        private const string TagSpritePath = "Assets/UI/UI_PillBadge.png";
        private const string DividerSpritePath = "Assets/UI/UI_Divider.png";

        private const string IconMainPath = "Assets/UI/UI_Icon_Main.png";
        private const string IconDessertPath = "Assets/UI/UI_Icon_Dessert.png";
        private const string IconDrinkPath = "Assets/UI/UI_Icon_Drink.png";
        private const string IconCheckPath = "Assets/UI/UI_Icon_Check.png";

        // ==================== Warm Editorial Minimalist Bistro Palette (DESIGN.md) ====================
        private static readonly Color ColStageBackdrop = new Color(0.118f, 0.106f, 0.094f, 1f);     // #1E1B18
        private static readonly Color ColLinenPanel = new Color(0.969f, 0.957f, 0.933f, 0.98f);     // #F7F4EE
        private static readonly Color ColAlabaster = new Color(0.925f, 0.906f, 0.867f, 1f);         // #ECE7DD
        private static readonly Color ColSelectedSand = new Color(0.906f, 0.867f, 0.816f, 1f);      // #E7DDD0
        private static readonly Color ColStoneBorder = new Color(0.541f, 0.506f, 0.459f, 1f);       // #8A8175
        private static readonly Color ColDarkBar = new Color(0.118f, 0.106f, 0.094f, 0.97f);        // #1E1B18
        private static readonly Color ColOverlayDim = new Color(0.080f, 0.072f, 0.065f, 0.82f);

        private static readonly Color ColTerracotta = new Color(0.639f, 0.267f, 0.122f, 1f);        // #A3441F (1 deliberate accent)
        private static readonly Color ColEspressoBtn = new Color(0.173f, 0.153f, 0.137f, 1f);       // #2C2723
        private static readonly Color ColSageOlive = new Color(0.204f, 0.337f, 0.239f, 1f);         // #34563D
        private static readonly Color ColRustDanger = new Color(0.620f, 0.165f, 0.169f, 1f);        // #9E2A2B

        private static readonly Color ColInkPrimary = new Color(0.122f, 0.114f, 0.102f, 1f);        // #1F1D1A
        private static readonly Color ColInkSecondary = new Color(0.341f, 0.322f, 0.290f, 1f);      // #57524A
        private static readonly Color ColOffWhite = new Color(0.980f, 0.973f, 0.961f, 1f);          // #FAF8F5
        private static readonly Color ColMutedSand = new Color(0.788f, 0.757f, 0.706f, 1f);         // #C9C1B4

        [MenuItem("ARMenu/Build Foundation Scene (MainARScene)")]
        public static void BuildFoundationScene()
        {
            Sprite panelSprite = EnsureCrispSprite(PanelSpritePath, new Vector4(16, 16, 16, 16));
            Sprite btnSprite = EnsureCrispSprite(ButtonSpritePath, new Vector4(12, 12, 12, 12));
            Sprite tagSprite = EnsureCrispSprite(TagSpritePath, new Vector4(10, 10, 10, 10));
            Sprite dividerSprite = EnsureCrispSprite(DividerSpritePath, Vector4.zero);

            Sprite iconMain = EnsureCrispSprite(IconMainPath, Vector4.zero);
            Sprite iconDessert = EnsureCrispSprite(IconDessertPath, Vector4.zero);
            Sprite iconDrink = EnsureCrispSprite(IconDrinkPath, Vector4.zero);
            Sprite iconCheck = EnsureCrispSprite(IconCheckPath, Vector4.zero);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // ===== 1. CAMERA =====
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            Camera cam = camObj.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = ColStageBackdrop;
            cam.nearClipPlane = 0.01f;
            cam.farClipPlane = 50f;
            cam.fieldOfView = 42f;
            camObj.transform.position = new Vector3(-0.11f, 0.20f, -0.34f);
            camObj.transform.LookAt(new Vector3(-0.08f, 0.03f, 0f));
            camObj.AddComponent<AudioListener>();

            // ===== 2. NATURAL WARM DINING LIGHTING =====
            GameObject keyLightObj = new GameObject("Key Directional Light");
            Light keyLight = keyLightObj.AddComponent<Light>();
            keyLight.type = LightType.Directional;
            keyLight.color = new Color(1.0f, 0.96f, 0.90f);
            keyLight.intensity = 1.25f;
            keyLight.shadows = LightShadows.Soft;
            keyLightObj.transform.rotation = Quaternion.Euler(46f, -35f, 0f);

            GameObject fillLightObj = new GameObject("Fill Rim Light");
            Light fillLight = fillLightObj.AddComponent<Light>();
            fillLight.type = LightType.Directional;
            fillLight.color = new Color(0.92f, 0.89f, 0.84f);
            fillLight.intensity = 0.40f;
            fillLight.shadows = LightShadows.None;
            fillLightObj.transform.rotation = Quaternion.Euler(22f, 145f, 0f);

            // ===== 3. TABLETOP STAGE =====
            GameObject tablePlane = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            tablePlane.name = "AR_TablePreviewSurface";
            tablePlane.transform.position = new Vector3(0f, -0.006f, 0f);
            tablePlane.transform.localScale = new Vector3(0.42f, 0.006f, 0.42f);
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
            //  SCREEN 1: HOME DASHBOARD (Editorial Minimalist Menu Sheet)
            // =================================================================
            GameObject homePanel = new GameObject("HomeDashboardPanel", typeof(RectTransform));
            homePanel.transform.SetParent(canvasObj.transform, false);
            StretchFull(homePanel.GetComponent<RectTransform>());

            // Minimalist caption tag on bottom-right stage
            GameObject showcaseTag = CreateSlicedPanel("ShowcaseTag", homePanel.transform, tagSprite, ColDarkBar);
            RectTransform stRT = showcaseTag.GetComponent<RectTransform>();
            stRT.anchorMin = new Vector2(1f, 0f);
            stRT.anchorMax = new Vector2(1f, 0f);
            stRT.pivot = new Vector2(1f, 0f);
            stRT.anchoredPosition = new Vector2(-28f, 24f);
            stRT.sizeDelta = new Vector2(390f, 44f);
            Text stTxt = CreateText("ShowcaseLabel", showcaseTag.transform, uiFont, "Pratinjau 3D Skala 1:1 · Gourmet Beef Burger", 14, FontStyle.Normal, TextAnchor.MiddleCenter, ColMutedSand);
            StretchFull(stTxt.rectTransform, 14, 14, 4, 4);

            // Editorial Linen Menu Sheet (Left 3%..43% so 3D food stays open and unobstructed)
            GameObject homeCard = CreateSlicedPanel("HomeHubCard", homePanel.transform, panelSprite, ColLinenPanel);
            RectTransform homeCardRT = homeCard.GetComponent<RectTransform>();
            homeCardRT.anchorMin = new Vector2(0.03f, 0.08f);
            homeCardRT.anchorMax = new Vector2(0.43f, 0.92f);
            homeCardRT.offsetMin = Vector2.zero;
            homeCardRT.offsetMax = Vector2.zero;

            VerticalLayoutGroup homeVLG = homeCard.AddComponent<VerticalLayoutGroup>();
            homeVLG.padding = new RectOffset(40, 40, 38, 36);
            homeVLG.spacing = 16f;
            homeVLG.childAlignment = TextAnchor.UpperLeft;
            homeVLG.childControlWidth = true;
            homeVLG.childControlHeight = true;
            homeVLG.childForceExpandWidth = true;
            homeVLG.childForceExpandHeight = false;

            // Quiet Masthead (no eyebrow pill badge, no status dot)
            Text mastheadTxt = CreateText("BrandMasthead", homeCard.transform, uiFont, "La Table Bistro · Menu Meja AR", 15, FontStyle.Bold, TextAnchor.MiddleLeft, ColTerracotta);
            mastheadTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 26f;

            // Hero Display Title
            Text homeTitle = CreateText("HomeTitle", homeCard.transform, uiFont, "Lihat Porsi Asli\nSebelum Memesan", 40, FontStyle.Bold, TextAnchor.UpperLeft, ColInkPrimary);
            homeTitle.lineSpacing = 1.08f;
            var htLE = homeTitle.gameObject.AddComponent<LayoutElement>();
            htLE.preferredHeight = 104f;
            htLE.minHeight = 90f;

            // Natural Description
            Text homeSub = CreateText("HomeSubtitle", homeCard.transform, uiFont,
                "Periksa hidangan dalam skala 1:1 di atas piring 22 cm, putar 360 derajat, lalu cek komposisi bahan, kalori, dan alergen secara langsung.",
                17, FontStyle.Normal, TextAnchor.UpperLeft, ColInkSecondary);
            homeSub.lineSpacing = 1.32f;
            var hsLE = homeSub.gameObject.AddComponent<LayoutElement>();
            hsLE.preferredHeight = 76f;
            hsLE.minHeight = 64f;

            CreateDivider(homeCard.transform, dividerSprite, 10f);

            // Real Menu Facts Strip (Verifiable from MenuDatabase: 10 menus, 3 categories, 22 cm plate)
            GameObject factsRow = new GameObject("CatalogFactsRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            factsRow.transform.SetParent(homeCard.transform, false);
            factsRow.AddComponent<LayoutElement>().preferredHeight = 68f;
            HorizontalLayoutGroup factsHLG = factsRow.GetComponent<HorizontalLayoutGroup>();
            factsHLG.spacing = 12f;
            factsHLG.childControlWidth = true;
            factsHLG.childControlHeight = true;
            factsHLG.childForceExpandWidth = true;

            CreateFactColumn(factsRow.transform, btnSprite, uiFont, "10 Menu", "Main, Pastry, Minuman");
            CreateFactColumn(factsRow.transform, btnSprite, uiFont, "Skala 1:1", "Acuan piring 22 cm");
            CreateFactColumn(factsRow.transform, btnSprite, uiFont, "MKR-01..10", "Siap pindai kartu");

            // Structural whitespace separating editorial content from actions
            GameObject homeFlex = new GameObject("FlexSpacer", typeof(RectTransform), typeof(LayoutElement));
            homeFlex.transform.SetParent(homeCard.transform, false);
            var hfLE = homeFlex.GetComponent<LayoutElement>();
            hfLE.minHeight = 12f;
            hfLE.flexibleHeight = 1f;

            // Primary Action (1 deliberate Terracotta accent)
            Button startCatalogBtn = CreateStyledButton("StartCatalogButton", homeCard.transform, btnSprite, uiFont,
                "Lihat Katalog Menu", 19, ColTerracotta, ColOffWhite);
            var ctaLE = startCatalogBtn.gameObject.AddComponent<LayoutElement>();
            ctaLE.preferredHeight = 56f;
            ctaLE.minHeight = 48f;

            // Secondary Actions Row (>= 44px height)
            GameObject secRow = new GameObject("SecondaryRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            secRow.transform.SetParent(homeCard.transform, false);
            var secLE = secRow.AddComponent<LayoutElement>();
            secLE.preferredHeight = 46f;
            secLE.minHeight = 44f;
            HorizontalLayoutGroup secHLG = secRow.GetComponent<HorizontalLayoutGroup>();
            secHLG.spacing = 10f;
            secHLG.childControlWidth = true;
            secHLG.childControlHeight = true;
            secHLG.childForceExpandWidth = true;

            Button startARBtn = CreateStyledButton("StartARScanButton", secRow.transform, btnSprite, uiFont, "Pindai Kartu AR", 15, ColEspressoBtn, ColOffWhite);
            Button guideHomeBtn = CreateStyledButton("OpenGuideButton", secRow.transform, btnSprite, uiFont, "Panduan", 15, ColAlabaster, ColInkPrimary);
            Button creditsHomeBtn = CreateStyledButton("OpenCreditsButton", secRow.transform, btnSprite, uiFont, "Lisensi Aset", 15, ColAlabaster, ColInkPrimary);

            // =================================================================
            //  SCREEN 2: AR MENU STUDIO (3-Zone Editorial Layout)
            // =================================================================
            GameObject arHudPanel = new GameObject("ARViewportHudPanel", typeof(RectTransform));
            arHudPanel.transform.SetParent(canvasObj.transform, false);
            StretchFull(arHudPanel.GetComponent<RectTransform>());

            // ----- TOP NAVIGATION BAR (Height 72px) -----
            GameObject topBar = CreateImagePanel("TopBar", arHudPanel.transform, null, ColDarkBar);
            RectTransform topRT = topBar.GetComponent<RectTransform>();
            topRT.anchorMin = new Vector2(0f, 1f);
            topRT.anchorMax = new Vector2(1f, 1f);
            topRT.pivot = new Vector2(0.5f, 1f);
            topRT.anchoredPosition = Vector2.zero;
            topRT.sizeDelta = new Vector2(0f, 72f);

            HorizontalLayoutGroup topHLG = topBar.AddComponent<HorizontalLayoutGroup>();
            topHLG.padding = new RectOffset(20, 20, 12, 12);
            topHLG.spacing = 12f;
            topHLG.childAlignment = TextAnchor.MiddleLeft;
            topHLG.childControlWidth = true;
            topHLG.childControlHeight = true;
            topHLG.childForceExpandWidth = false;

            Button backHomeBtn = CreateStyledButton("BackToHomeButton", topBar.transform, btnSprite, uiFont, "Beranda", 15, ColEspressoBtn, ColOffWhite);
            backHomeBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 116f;

            GameObject tabsWrap = CreateSlicedPanel("ModeTabsWrap", topBar.transform, btnSprite, ColEspressoBtn);
            tabsWrap.AddComponent<LayoutElement>().preferredWidth = 340f;
            HorizontalLayoutGroup tabsHLG = tabsWrap.AddComponent<HorizontalLayoutGroup>();
            tabsHLG.padding = new RectOffset(4, 4, 4, 4);
            tabsHLG.spacing = 4f;
            tabsHLG.childControlWidth = true;
            tabsHLG.childControlHeight = true;
            tabsHLG.childForceExpandWidth = true;

            Button tabCatalogBtn = CreateStyledButton("TabCatalogButton", tabsWrap.transform, tagSprite, uiFont, "Katalog Menu", 15, ColTerracotta, ColOffWhite);
            Button tabARScanBtn = CreateStyledButton("TabARScanButton", tabsWrap.transform, tagSprite, uiFont, "Pindai Kartu AR", 15, ColEspressoBtn, ColOffWhite);

            GameObject statusPill = CreateSlicedPanel("StatusPill", topBar.transform, tagSprite, new Color(0.173f, 0.153f, 0.137f, 0.90f));
            statusPill.AddComponent<LayoutElement>().flexibleWidth = 1f;
            Text trackingStatusTxt = CreateText("TrackingStatusText", statusPill.transform, uiFont, "Pilih menu untuk melihat pratinjau 3D", 15, FontStyle.Normal, TextAnchor.MiddleCenter, ColOffWhite);
            StretchFull(trackingStatusTxt.rectTransform, 14, 14, 4, 4);

            Button openCartBtn = CreateStyledButton("OpenCartButton", topBar.transform, btnSprite, uiFont, "Pesanan", 15, ColTerracotta, ColOffWhite);
            openCartBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 160f;
            Text openCartLabel = openCartBtn.GetComponentInChildren<Text>();
            openCartLabel.name = "OpenCartButtonLabelText";

            GameObject badgeObj = CreateSlicedPanel("CartBadge", openCartBtn.transform, tagSprite, ColRustDanger);
            RectTransform badgeRT = badgeObj.GetComponent<RectTransform>();
            badgeRT.anchorMin = new Vector2(1f, 1f);
            badgeRT.anchorMax = new Vector2(1f, 1f);
            badgeRT.pivot = new Vector2(0.5f, 0.5f);
            badgeRT.anchoredPosition = new Vector2(-6f, -6f);
            badgeRT.sizeDelta = new Vector2(28f, 24f);
            Text cartBadgeTxt = CreateText("CartBadgeCountText", badgeObj.transform, uiFont, "0", 13, FontStyle.Bold, TextAnchor.MiddleCenter, ColOffWhite);
            StretchFull(cartBadgeTxt.rectTransform);

            // ----- LEFT PANEL (Warm Linen Sheet: 1.5%..27.5% width) -----
            GameObject leftPanel = CreateSlicedPanel("LeftStudioPanel", arHudPanel.transform, panelSprite, ColLinenPanel);
            RectTransform leftRT = leftPanel.GetComponent<RectTransform>();
            leftRT.anchorMin = new Vector2(0.015f, 0.025f);
            leftRT.anchorMax = new Vector2(0.275f, 0.895f);
            leftRT.offsetMin = Vector2.zero;
            leftRT.offsetMax = Vector2.zero;

            // Catalog Group
            GameObject catalogGroup = new GameObject("CatalogModeGroup", typeof(RectTransform), typeof(VerticalLayoutGroup));
            catalogGroup.transform.SetParent(leftPanel.transform, false);
            StretchFull(catalogGroup.GetComponent<RectTransform>(), 18, 18, 18, 18);
            VerticalLayoutGroup cgVLG = catalogGroup.GetComponent<VerticalLayoutGroup>();
            cgVLG.spacing = 10f;
            cgVLG.childControlWidth = true;
            cgVLG.childControlHeight = true;
            cgVLG.childForceExpandWidth = true;
            cgVLG.childForceExpandHeight = false;

            Text catHeaderTxt = CreateText("CatalogHeader", catalogGroup.transform, uiFont, "Katalog Menu", 20, FontStyle.Bold, TextAnchor.MiddleLeft, ColInkPrimary);
            catHeaderTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f;

            GameObject filterRow = new GameObject("FilterRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            filterRow.transform.SetParent(catalogGroup.transform, false);
            filterRow.AddComponent<LayoutElement>().preferredHeight = 44f;
            HorizontalLayoutGroup frHLG = filterRow.GetComponent<HorizontalLayoutGroup>();
            frHLG.spacing = 6f;
            frHLG.childControlWidth = true;
            frHLG.childControlHeight = true;
            frHLG.childForceExpandWidth = true;

            Button fAllBtn = CreateStyledButton("FilterAllBtn", filterRow.transform, tagSprite, uiFont, "Semua", 14, ColEspressoBtn, ColOffWhite);
            Button fMainBtn = CreateStyledButton("FilterMainBtn", filterRow.transform, tagSprite, uiFont, "Main", 14, ColAlabaster, ColInkPrimary);
            Button fDesBtn = CreateStyledButton("FilterDessertBtn", filterRow.transform, tagSprite, uiFont, "Pastry", 14, ColAlabaster, ColInkPrimary);
            Button fDrkBtn = CreateStyledButton("FilterDrinkBtn", filterRow.transform, tagSprite, uiFont, "Minum", 14, ColAlabaster, ColInkPrimary);

            GameObject catScrollObj = CreateSlicedPanel("CatalogScroll", catalogGroup.transform, btnSprite, ColLinenPanel);
            catScrollObj.AddComponent<LayoutElement>().flexibleHeight = 1f;
            ScrollRect catScroll = catScrollObj.AddComponent<ScrollRect>();
            catScroll.horizontal = false;
            catScroll.vertical = true;
            catScroll.scrollSensitivity = 32f;

            GameObject catViewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
            catViewport.transform.SetParent(catScrollObj.transform, false);
            StretchFull(catViewport.GetComponent<RectTransform>(), 2, 2, 2, 2);
            catViewport.GetComponent<Image>().color = new Color(1, 1, 1, 0.01f);
            catViewport.GetComponent<Mask>().showMaskGraphic = false;
            catScroll.viewport = catViewport.GetComponent<RectTransform>();

            GameObject catContainer = new GameObject("CatalogItemsContainer", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            catContainer.transform.SetParent(catViewport.transform, false);
            RectTransform ccRT = catContainer.GetComponent<RectTransform>();
            ccRT.anchorMin = new Vector2(0f, 1f);
            ccRT.anchorMax = new Vector2(1f, 1f);
            ccRT.pivot = new Vector2(0.5f, 1f);
            ccRT.anchoredPosition = Vector2.zero;
            VerticalLayoutGroup ccVLG = catContainer.GetComponent<VerticalLayoutGroup>();
            ccVLG.spacing = 8f;
            ccVLG.childControlWidth = true;
            ccVLG.childControlHeight = true;
            ccVLG.childForceExpandWidth = true;
            ccVLG.childForceExpandHeight = false;
            catContainer.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            catScroll.content = ccRT;

            // Catalog Item Template (Clean horizontal editorial card)
            GameObject catTemplate = CreateSlicedPanel("CatalogItemTemplate", catContainer.transform, btnSprite, ColAlabaster);
            catTemplate.AddComponent<LayoutElement>().preferredHeight = 92f;
            catTemplate.AddComponent<Button>();

            GameObject iconWrap = CreateSlicedPanel("IconWrap", catTemplate.transform, tagSprite, ColSelectedSand);
            RectTransform iwRT = iconWrap.GetComponent<RectTransform>();
            iwRT.anchorMin = new Vector2(0f, 0.5f);
            iwRT.anchorMax = new Vector2(0f, 0.5f);
            iwRT.pivot = new Vector2(0f, 0.5f);
            iwRT.anchoredPosition = new Vector2(10f, 0f);
            iwRT.sizeDelta = new Vector2(44f, 44f);
            GameObject catIconObj = CreateImagePanel("CategoryIcon", iconWrap.transform, iconMain, ColInkPrimary);
            StretchFull(catIconObj.GetComponent<RectTransform>(), 8, 8, 8, 8);

            Text ctTitle = CreateText("ItemTitle", catTemplate.transform, uiFont, "Nama Hidangan", 16, FontStyle.Bold, TextAnchor.MiddleLeft, ColInkPrimary);
            RectTransform cttRT = ctTitle.rectTransform;
            cttRT.anchorMin = new Vector2(0f, 1f);
            cttRT.anchorMax = new Vector2(1f, 1f);
            cttRT.offsetMin = new Vector2(64f, -34f);
            cttRT.offsetMax = new Vector2(-74f, -8f);

            Text ctMeta = CreateText("ItemMeta", catTemplate.transform, uiFont, "MKR-01 · 720 kcal", 13, FontStyle.Normal, TextAnchor.MiddleLeft, ColInkSecondary);
            RectTransform ctmRT = ctMeta.rectTransform;
            ctmRT.anchorMin = new Vector2(0f, 0.5f);
            ctmRT.anchorMax = new Vector2(1f, 0.5f);
            ctmRT.offsetMin = new Vector2(64f, -10f);
            ctmRT.offsetMax = new Vector2(-74f, 10f);

            Text ctPrice = CreateText("ItemPrice", catTemplate.transform, uiFont, "Rp 68.000", 15, FontStyle.Bold, TextAnchor.MiddleLeft, ColTerracotta);
            RectTransform ctpRT = ctPrice.rectTransform;
            ctpRT.anchorMin = new Vector2(0f, 0f);
            ctpRT.anchorMax = new Vector2(1f, 0f);
            ctpRT.offsetMin = new Vector2(64f, 8f);
            ctpRT.offsetMax = new Vector2(-74f, 32f);

            GameObject stBadge = CreateSlicedPanel("StatusBadge", catTemplate.transform, tagSprite, ColSageOlive);
            RectTransform sbRT = stBadge.GetComponent<RectTransform>();
            sbRT.anchorMin = new Vector2(1f, 0.5f);
            sbRT.anchorMax = new Vector2(1f, 0.5f);
            sbRT.pivot = new Vector2(1f, 0.5f);
            sbRT.anchoredPosition = new Vector2(-10f, 0f);
            sbRT.sizeDelta = new Vector2(58f, 26f);
            Text stBadgeTxt = CreateText("StatusText", stBadge.transform, uiFont, "3D 1:1", 11, FontStyle.Bold, TextAnchor.MiddleCenter, ColOffWhite);
            StretchFull(stBadgeTxt.rectTransform, 4, 4, 2, 2);

            // AR Marker Scan Simulator Group
            GameObject arScanGroup = new GameObject("ARScanModeGroup", typeof(RectTransform), typeof(VerticalLayoutGroup));
            arScanGroup.transform.SetParent(leftPanel.transform, false);
            StretchFull(arScanGroup.GetComponent<RectTransform>(), 18, 18, 18, 18);
            VerticalLayoutGroup asgVLG = arScanGroup.GetComponent<VerticalLayoutGroup>();
            asgVLG.spacing = 10f;
            asgVLG.childControlWidth = true;
            asgVLG.childControlHeight = true;
            asgVLG.childForceExpandWidth = true;
            asgVLG.childForceExpandHeight = false;

            Text scanHdr = CreateText("ScanHeader", arScanGroup.transform, uiFont, "Simulasi Kartu AR", 20, FontStyle.Bold, TextAnchor.MiddleLeft, ColInkPrimary);
            scanHdr.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f;

            Text scanDesc = CreateText("ScanDesc", arScanGroup.transform, uiFont,
                "Pilih marker MKR-01 s/d MKR-10 atau tekan tombol angka 1-0 pada keyboard.",
                14, FontStyle.Normal, TextAnchor.UpperLeft, ColInkSecondary);
            scanDesc.gameObject.AddComponent<LayoutElement>().preferredHeight = 40f;

            GameObject arScrollObj = CreateSlicedPanel("ARMarkerScroll", arScanGroup.transform, btnSprite, ColLinenPanel);
            arScrollObj.AddComponent<LayoutElement>().flexibleHeight = 1f;
            ScrollRect arScroll = arScrollObj.AddComponent<ScrollRect>();
            arScroll.horizontal = false;
            arScroll.vertical = true;
            arScroll.scrollSensitivity = 32f;

            GameObject arViewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
            arViewport.transform.SetParent(arScrollObj.transform, false);
            StretchFull(arViewport.GetComponent<RectTransform>(), 2, 2, 2, 2);
            arViewport.GetComponent<Image>().color = new Color(1, 1, 1, 0.01f);
            arViewport.GetComponent<Mask>().showMaskGraphic = false;
            arScroll.viewport = arViewport.GetComponent<RectTransform>();

            GameObject arContainer = new GameObject("ARMarkerButtonsContainer", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            arContainer.transform.SetParent(arViewport.transform, false);
            RectTransform acRT = arContainer.GetComponent<RectTransform>();
            acRT.anchorMin = new Vector2(0f, 1f);
            acRT.anchorMax = new Vector2(1f, 1f);
            acRT.pivot = new Vector2(0.5f, 1f);
            acRT.anchoredPosition = Vector2.zero;
            VerticalLayoutGroup acVLG = arContainer.GetComponent<VerticalLayoutGroup>();
            acVLG.spacing = 8f;
            acVLG.childControlWidth = true;
            acVLG.childControlHeight = true;
            acVLG.childForceExpandWidth = true;
            acVLG.childForceExpandHeight = false;
            arContainer.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            arScroll.content = acRT;

            GameObject arTemplate = CreateSlicedPanel("ARMarkerButtonTemplate", arContainer.transform, btnSprite, ColAlabaster);
            arTemplate.AddComponent<LayoutElement>().preferredHeight = 68f;
            arTemplate.AddComponent<Button>();

            GameObject codeBadge = CreateSlicedPanel("MarkerCodeBadge", arTemplate.transform, tagSprite, ColEspressoBtn);
            RectTransform cbRT = codeBadge.GetComponent<RectTransform>();
            cbRT.anchorMin = new Vector2(0f, 0.5f);
            cbRT.anchorMax = new Vector2(0f, 0.5f);
            cbRT.pivot = new Vector2(0f, 0.5f);
            cbRT.anchoredPosition = new Vector2(10f, 0f);
            cbRT.sizeDelta = new Vector2(72f, 30f);
            Text codeTxt = CreateText("CodeText", codeBadge.transform, uiFont, "MKR-01", 13, FontStyle.Bold, TextAnchor.MiddleCenter, ColOffWhite);
            StretchFull(codeTxt.rectTransform, 4, 4, 2, 2);

            Text mkrName = CreateText("MarkerMenuName", arTemplate.transform, uiFont, "Menu Name", 15, FontStyle.Bold, TextAnchor.MiddleLeft, ColInkPrimary);
            RectTransform mnRT = mkrName.rectTransform;
            mnRT.anchorMin = new Vector2(0f, 1f);
            mnRT.anchorMax = new Vector2(1f, 1f);
            mnRT.offsetMin = new Vector2(92f, -34f);
            mnRT.offsetMax = new Vector2(-10f, -6f);

            Text mkrHint = CreateText("MarkerTargetHint", arTemplate.transform, uiFont, "Marker_01_Burger", 13, FontStyle.Normal, TextAnchor.MiddleLeft, ColInkSecondary);
            RectTransform mhRT = mkrHint.rectTransform;
            mhRT.anchorMin = new Vector2(0f, 0f);
            mhRT.anchorMax = new Vector2(1f, 0f);
            mhRT.offsetMin = new Vector2(92f, 6f);
            mhRT.offsetMax = new Vector2(-10f, 30f);

            Button clearStageBtn = CreateStyledButton("ClearStageButton", arScanGroup.transform, btnSprite, uiFont, "Kosongkan Meja", 15, ColAlabaster, ColInkPrimary);
            clearStageBtn.gameObject.AddComponent<LayoutElement>().preferredHeight = 46f;

            // ----- CENTER STAGE FEEDBACK -----
            GameObject pendingBanner = CreateSlicedPanel("StagePendingBanner", arHudPanel.transform, panelSprite, ColLinenPanel);
            RectTransform pbRT = pendingBanner.GetComponent<RectTransform>();
            pbRT.anchorMin = new Vector2(0.30f, 0.36f);
            pbRT.anchorMax = new Vector2(0.70f, 0.64f);
            pbRT.offsetMin = Vector2.zero;
            pbRT.offsetMax = Vector2.zero;
            VerticalLayoutGroup pbVLG = pendingBanner.AddComponent<VerticalLayoutGroup>();
            pbVLG.padding = new RectOffset(28, 28, 22, 22);
            pbVLG.spacing = 10f;
            pbVLG.childAlignment = TextAnchor.MiddleCenter;
            pbVLG.childControlWidth = true;
            pbVLG.childControlHeight = true;
            pbVLG.childForceExpandWidth = true;
            pbVLG.childForceExpandHeight = false;

            Text pbBadge = CreateText("PendingTag", pendingBanner.transform, uiFont, "Pratinjau 3D Belum Tersedia", 14, FontStyle.Bold, TextAnchor.MiddleCenter, ColTerracotta);
            pbBadge.gameObject.AddComponent<LayoutElement>().preferredHeight = 24f;
            Text pbTitle = CreateText("StagePendingTitleText", pendingBanner.transform, uiFont, "Nama Menu", 22, FontStyle.Bold, TextAnchor.MiddleCenter, ColInkPrimary);
            pbTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 34f;
            Text pbBody = CreateText("StagePendingBodyText", pendingBanner.transform, uiFont, "Model 3D sedang disiapkan.", 15, FontStyle.Normal, TextAnchor.MiddleCenter, ColInkSecondary);
            pbBody.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            // Bottom 3D Stage Controls Bar (>= 44px controls, clean dark walnut bar)
            GameObject stageBar = CreateSlicedPanel("StageControlsBar", arHudPanel.transform, btnSprite, ColDarkBar);
            RectTransform sbBarRT = stageBar.GetComponent<RectTransform>();
            sbBarRT.anchorMin = new Vector2(0.29f, 0.025f);
            sbBarRT.anchorMax = new Vector2(0.71f, 0.025f);
            sbBarRT.pivot = new Vector2(0.5f, 0f);
            sbBarRT.anchoredPosition = Vector2.zero;
            sbBarRT.sizeDelta = new Vector2(0f, 56f);

            HorizontalLayoutGroup scHLG = stageBar.AddComponent<HorizontalLayoutGroup>();
            scHLG.padding = new RectOffset(14, 10, 6, 6);
            scHLG.spacing = 8f;
            scHLG.childAlignment = TextAnchor.MiddleLeft;
            scHLG.childControlWidth = true;
            scHLG.childControlHeight = true;
            scHLG.childForceExpandWidth = false;

            Text scHint = CreateText("GestureHintText", stageBar.transform, uiFont, "Seret: Putar 360° · Scroll: Zoom", 14, FontStyle.Normal, TextAnchor.MiddleLeft, ColMutedSand);
            scHint.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            Button resetBtn = CreateStyledButton("Reset1To1Button", stageBar.transform, tagSprite, uiFont, "Skala 1:1", 14, ColEspressoBtn, ColOffWhite);
            resetBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 94f;
            Button stageClearBtn = CreateStyledButton("StageClearPreviewButton", stageBar.transform, tagSprite, uiFont, "Tutup 3D", 14, ColEspressoBtn, ColOffWhite);
            stageClearBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 92f;

            // ----- RIGHT PANEL (Warm Linen Detail Sheet: 72.5%..98.5% width) -----
            GameObject rightContainer = new GameObject("RightPanelContainer", typeof(RectTransform));
            rightContainer.transform.SetParent(arHudPanel.transform, false);
            RectTransform rightRT = rightContainer.GetComponent<RectTransform>();
            rightRT.anchorMin = new Vector2(0.725f, 0.025f);
            rightRT.anchorMax = new Vector2(0.985f, 0.895f);
            rightRT.offsetMin = Vector2.zero;
            rightRT.offsetMax = Vector2.zero;

            GameObject emptyPrompt = CreateSlicedPanel("MenuEmptyPromptPanel", rightContainer.transform, panelSprite, ColLinenPanel);
            StretchFull(emptyPrompt.GetComponent<RectTransform>());
            Text epTxt = CreateText("EmptyPromptText", emptyPrompt.transform, uiFont,
                "Belum ada menu dipilih\n\nPilih salah satu hidangan di panel kiri atau pindai kartu AR (MKR-01 s/d MKR-10) untuk melihat porsi 3D dan rincian nutrisi.",
                16, FontStyle.Normal, TextAnchor.MiddleCenter, ColInkSecondary);
            epTxt.lineSpacing = 1.3f;
            StretchFull(epTxt.rectTransform, 28, 28, 28, 28);

            GameObject menuInfoCard = CreateSlicedPanel("MenuInfoPanel", rightContainer.transform, panelSprite, ColLinenPanel);
            StretchFull(menuInfoCard.GetComponent<RectTransform>());
            VerticalLayoutGroup mcVLG = menuInfoCard.AddComponent<VerticalLayoutGroup>();
            mcVLG.padding = new RectOffset(22, 22, 18, 18);
            mcVLG.spacing = 10f;
            mcVLG.childAlignment = TextAnchor.UpperLeft;
            mcVLG.childControlWidth = true;
            mcVLG.childControlHeight = true;
            mcVLG.childForceExpandWidth = true;
            mcVLG.childForceExpandHeight = false;

            // Header Row
            GameObject mcHeader = new GameObject("DetailHeaderRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            mcHeader.transform.SetParent(menuInfoCard.transform, false);
            mcHeader.AddComponent<LayoutElement>().preferredHeight = 44f;
            HorizontalLayoutGroup mchHLG = mcHeader.GetComponent<HorizontalLayoutGroup>();
            mchHLG.spacing = 8f;
            mchHLG.childAlignment = TextAnchor.MiddleLeft;
            mchHLG.childControlWidth = true;
            mchHLG.childControlHeight = true;
            mchHLG.childForceExpandWidth = false;

            GameObject catPill = CreateSlicedPanel("CategoryPill", mcHeader.transform, tagSprite, ColAlabaster);
            catPill.AddComponent<LayoutElement>().preferredWidth = 148f;
            Text catBadgeTxt = CreateText("MenuCategoryBadgeText", catPill.transform, uiFont, "Main Course", 13, FontStyle.Bold, TextAnchor.MiddleCenter, ColInkPrimary);
            StretchFull(catBadgeTxt.rectTransform, 8, 8, 2, 2);

            GameObject codePill = CreateSlicedPanel("CodePill", mcHeader.transform, tagSprite, ColEspressoBtn);
            codePill.AddComponent<LayoutElement>().preferredWidth = 76f;
            Text codeBadgeTxt = CreateText("MenuCodeBadgeText", codePill.transform, uiFont, "MKR-01", 13, FontStyle.Bold, TextAnchor.MiddleCenter, ColOffWhite);
            StretchFull(codeBadgeTxt.rectTransform, 4, 4, 2, 2);

            CreateSpacer(mcHeader.transform, 0f, true);
            Button closeMenuBtn = CreateStyledButton("CloseMenuCardButton", mcHeader.transform, tagSprite, uiFont, "X", 15, ColAlabaster, ColInkPrimary);
            closeMenuBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 44f;

            // Title & Price
            Text menuTitleTxt = CreateText("MenuTitleText", menuInfoCard.transform, uiFont, "Nama Menu", 23, FontStyle.Bold, TextAnchor.MiddleLeft, ColInkPrimary);
            var mtLE = menuTitleTxt.gameObject.AddComponent<LayoutElement>();
            mtLE.preferredHeight = 56f;
            mtLE.minHeight = 46f;

            Text menuPriceTxt = CreateText("MenuPriceText", menuInfoCard.transform, uiFont, "Rp 0", 22, FontStyle.Bold, TextAnchor.MiddleLeft, ColTerracotta);
            menuPriceTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 30f;

            CreateDivider(menuInfoCard.transform, dividerSprite, 8f);

            // Description
            Text menuDescTxt = CreateText("MenuDescriptionText", menuInfoCard.transform, uiFont, "Deskripsi menu...", 15, FontStyle.Normal, TextAnchor.UpperLeft, ColInkSecondary);
            menuDescTxt.lineSpacing = 1.28f;
            var mdLE = menuDescTxt.gameObject.AddComponent<LayoutElement>();
            mdLE.preferredHeight = 76f;
            mdLE.flexibleHeight = 0.5f;

            // Nutrition Row
            GameObject nutriRow = new GameObject("NutriGridRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            nutriRow.transform.SetParent(menuInfoCard.transform, false);
            nutriRow.AddComponent<LayoutElement>().preferredHeight = 46f;
            HorizontalLayoutGroup nrHLG = nutriRow.GetComponent<HorizontalLayoutGroup>();
            nrHLG.spacing = 8f;
            nrHLG.childControlWidth = true;
            nrHLG.childControlHeight = true;
            nrHLG.childForceExpandWidth = true;

            GameObject calBox = CreateSlicedPanel("CaloriesBox", nutriRow.transform, btnSprite, ColAlabaster);
            Text calTxt = CreateText("MenuCaloriesText", calBox.transform, uiFont, "720 kcal", 15, FontStyle.Bold, TextAnchor.MiddleCenter, ColSageOlive);
            StretchFull(calTxt.rectTransform, 8, 8, 4, 4);

            GameObject spcBox = CreateSlicedPanel("SpiceBox", nutriRow.transform, btnSprite, ColAlabaster);
            Text spcTxt = CreateText("MenuSpiceText", spcBox.transform, uiFont, "Tidak Pedas", 15, FontStyle.Bold, TextAnchor.MiddleCenter, ColInkPrimary);
            StretchFull(spcTxt.rectTransform, 8, 8, 4, 4);

            // Allergen Box
            GameObject allBox = CreateSlicedPanel("AllergenBox", menuInfoCard.transform, btnSprite, ColAlabaster);
            allBox.AddComponent<LayoutElement>().preferredHeight = 46f;
            Text allTxt = CreateText("MenuAllergenText", allBox.transform, uiFont, "Alergen: -", 14, FontStyle.Bold, TextAnchor.MiddleLeft, ColInkPrimary);
            StretchFull(allTxt.rectTransform, 12, 12, 4, 4);

            // Creator & Pending
            Text creatorTxt = CreateText("AssetCreatorText", menuInfoCard.transform, uiFont, "Model 3D: -", 13, FontStyle.Normal, TextAnchor.MiddleLeft, ColInkSecondary);
            creatorTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 22f;

            Text pendingTxt = CreateText("ModelStatusNoticeText", menuInfoCard.transform, uiFont, "", 13, FontStyle.Bold, TextAnchor.MiddleLeft, ColTerracotta);
            pendingTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f;

            GameObject flexSp = new GameObject("FlexSpacer", typeof(RectTransform), typeof(LayoutElement));
            flexSp.transform.SetParent(menuInfoCard.transform, false);
            flexSp.GetComponent<LayoutElement>().flexibleHeight = 1f;

            CreateDivider(menuInfoCard.transform, dividerSprite, 8f);

            // Qty + Line Total (>= 44px tap targets)
            GameObject qtyRow = new GameObject("QtyRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            qtyRow.transform.SetParent(menuInfoCard.transform, false);
            qtyRow.AddComponent<LayoutElement>().preferredHeight = 46f;
            HorizontalLayoutGroup qrHLG = qtyRow.GetComponent<HorizontalLayoutGroup>();
            qrHLG.spacing = 6f;
            qrHLG.childAlignment = TextAnchor.MiddleLeft;
            qrHLG.childControlWidth = true;
            qrHLG.childControlHeight = true;
            qrHLG.childForceExpandWidth = false;

            Button qtyMinusBtn = CreateStyledButton("QtyMinusButton", qtyRow.transform, btnSprite, uiFont, "-", 22, ColAlabaster, ColInkPrimary);
            qtyMinusBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 46f;
            GameObject qtyBox = CreateSlicedPanel("QtyBox", qtyRow.transform, btnSprite, ColLinenPanel);
            qtyBox.AddComponent<LayoutElement>().preferredWidth = 46f;
            Text selectedQtyTxt = CreateText("SelectedQtyText", qtyBox.transform, uiFont, "1", 18, FontStyle.Bold, TextAnchor.MiddleCenter, ColInkPrimary);
            StretchFull(selectedQtyTxt.rectTransform);
            Button qtyPlusBtn = CreateStyledButton("QtyPlusButton", qtyRow.transform, btnSprite, uiFont, "+", 22, ColAlabaster, ColInkPrimary);
            qtyPlusBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 46f;

            Text orderLinePrevTxt = CreateText("OrderLinePreviewText", qtyRow.transform, uiFont, "Subtotal: Rp 0", 15, FontStyle.Bold, TextAnchor.MiddleRight, ColTerracotta);
            orderLinePrevTxt.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            Button addCartBtn = CreateStyledButton("AddToCartButton", menuInfoCard.transform, btnSprite, uiFont, "Tambah ke Pesanan", 17, ColTerracotta, ColOffWhite);
            addCartBtn.gameObject.AddComponent<LayoutElement>().preferredHeight = 52f;

            // ----- TOAST BANNER -----
            GameObject toastObj = CreateSlicedPanel("ToastBanner", arHudPanel.transform, btnSprite, ColSageOlive);
            RectTransform toastRT = toastObj.GetComponent<RectTransform>();
            toastRT.anchorMin = new Vector2(0.5f, 1f);
            toastRT.anchorMax = new Vector2(0.5f, 1f);
            toastRT.pivot = new Vector2(0.5f, 1f);
            toastRT.anchoredPosition = new Vector2(0f, -84f);
            toastRT.sizeDelta = new Vector2(460f, 44f);
            Text toastMsgTxt = CreateText("ToastMessageText", toastObj.transform, uiFont, "", 15, FontStyle.Bold, TextAnchor.MiddleCenter, ColOffWhite);
            StretchFull(toastMsgTxt.rectTransform, 16, 16, 4, 4);

            // =================================================================
            //  SCREEN 3: ORDER CART MODAL
            // =================================================================
            GameObject cartBackdrop = CreateImagePanel("CartDrawerPanel", canvasObj.transform, null, ColOverlayDim);
            StretchFull(cartBackdrop.GetComponent<RectTransform>());

            GameObject cartCard = CreateSlicedPanel("CartCard", cartBackdrop.transform, panelSprite, ColLinenPanel);
            RectTransform cartCardRT = cartCard.GetComponent<RectTransform>();
            cartCardRT.anchorMin = new Vector2(0.16f, 0.08f);
            cartCardRT.anchorMax = new Vector2(0.84f, 0.92f);
            cartCardRT.offsetMin = Vector2.zero;
            cartCardRT.offsetMax = Vector2.zero;

            VerticalLayoutGroup cartVLG = cartCard.AddComponent<VerticalLayoutGroup>();
            cartVLG.padding = new RectOffset(32, 32, 28, 28);
            cartVLG.spacing = 14f;
            cartVLG.childControlWidth = true;
            cartVLG.childControlHeight = true;
            cartVLG.childForceExpandWidth = true;
            cartVLG.childForceExpandHeight = false;

            GameObject cartHdr = new GameObject("CartHeaderRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            cartHdr.transform.SetParent(cartCard.transform, false);
            cartHdr.AddComponent<LayoutElement>().preferredHeight = 46f;
            HorizontalLayoutGroup chHLG = cartHdr.GetComponent<HorizontalLayoutGroup>();
            chHLG.spacing = 8f;
            chHLG.childControlWidth = true;
            chHLG.childControlHeight = true;
            chHLG.childForceExpandWidth = false;

            Text cartHdrTitle = CreateText("CartTitle", cartHdr.transform, uiFont, "Ringkasan Pesanan", 24, FontStyle.Bold, TextAnchor.MiddleLeft, ColInkPrimary);
            cartHdrTitle.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            Button tblMinusBtn = CreateStyledButton("TableMinusBtn", cartHdr.transform, btnSprite, uiFont, "-", 20, ColAlabaster, ColInkPrimary);
            tblMinusBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 44f;
            GameObject tblBox = CreateSlicedPanel("TableNumBox", cartHdr.transform, tagSprite, ColSelectedSand);
            tblBox.AddComponent<LayoutElement>().preferredWidth = 104f;
            Text tblNumTxt = CreateText("TableNumberText", tblBox.transform, uiFont, "Meja 04", 16, FontStyle.Bold, TextAnchor.MiddleCenter, ColInkPrimary);
            StretchFull(tblNumTxt.rectTransform);
            Button tblPlusBtn = CreateStyledButton("TablePlusBtn", cartHdr.transform, btnSprite, uiFont, "+", 20, ColAlabaster, ColInkPrimary);
            tblPlusBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 44f;

            CreateSpacer(cartHdr.transform, 6f);
            Button closeCartBtn = CreateStyledButton("CloseCartButton", cartHdr.transform, btnSprite, uiFont, "Tutup", 15, ColAlabaster, ColInkPrimary);
            closeCartBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 88f;

            GameObject scrollArea = CreateSlicedPanel("CartScrollArea", cartCard.transform, btnSprite, ColLinenPanel);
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
            VerticalLayoutGroup icVLG = itemsContainer.GetComponent<VerticalLayoutGroup>();
            icVLG.spacing = 8f;
            icVLG.childControlWidth = true;
            icVLG.childControlHeight = true;
            icVLG.childForceExpandWidth = true;
            icVLG.childForceExpandHeight = false;
            itemsContainer.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scrollRect.content = icRT;

            Text emptyTxt = CreateText("CartEmptyText", viewport.transform, uiFont,
                "Belum ada hidangan di pesanan Anda.\nTekan 'Kembali ke Katalog' untuk memilih menu dan menekan 'Tambah ke Pesanan'.",
                16, FontStyle.Normal, TextAnchor.MiddleCenter, ColInkSecondary);
            emptyTxt.lineSpacing = 1.3f;
            StretchFull(emptyTxt.rectTransform, 24, 24, 24, 24);

            GameObject rowTemplate = CreateSlicedPanel("CartItemRowTemplate", itemsContainer.transform, btnSprite, ColAlabaster);
            rowTemplate.AddComponent<LayoutElement>().preferredHeight = 76f;
            HorizontalLayoutGroup rowHLG = rowTemplate.AddComponent<HorizontalLayoutGroup>();
            rowHLG.padding = new RectOffset(16, 14, 12, 12);
            rowHLG.spacing = 10f;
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

            CreateText("ItemNameText", leftCol.transform, uiFont, "Nama Menu", 17, FontStyle.Bold, TextAnchor.MiddleLeft, ColInkPrimary);
            CreateText("ItemUnitPriceText", leftCol.transform, uiFont, "Rp 0 / porsi", 14, FontStyle.Normal, TextAnchor.MiddleLeft, ColInkSecondary);

            GameObject qtyCtrl = new GameObject("QtyControls", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            qtyCtrl.transform.SetParent(rowTemplate.transform, false);
            qtyCtrl.GetComponent<LayoutElement>().preferredWidth = 136f;
            HorizontalLayoutGroup qcHLG = qtyCtrl.GetComponent<HorizontalLayoutGroup>();
            qcHLG.spacing = 4f;
            qcHLG.childControlWidth = true;
            qcHLG.childControlHeight = true;
            qcHLG.childForceExpandWidth = false;

            Button rowMinusBtn = CreateStyledButton("MinusBtn", qtyCtrl.transform, btnSprite, uiFont, "-", 20, ColLinenPanel, ColInkPrimary);
            rowMinusBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 44f;
            Text rowQtyTxt = CreateText("QtyText", qtyCtrl.transform, uiFont, "1", 17, FontStyle.Bold, TextAnchor.MiddleCenter, ColInkPrimary);
            rowQtyTxt.gameObject.AddComponent<LayoutElement>().preferredWidth = 38f;
            Button rowPlusBtn = CreateStyledButton("PlusBtn", qtyCtrl.transform, btnSprite, uiFont, "+", 20, ColLinenPanel, ColInkPrimary);
            rowPlusBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 44f;

            Text rowLineTotalTxt = CreateText("LineTotalText", rowTemplate.transform, uiFont, "Rp 0", 16, FontStyle.Bold, TextAnchor.MiddleRight, ColTerracotta);
            rowLineTotalTxt.gameObject.AddComponent<LayoutElement>().preferredWidth = 132f;

            Button rowRemoveBtn = CreateStyledButton("RemoveBtn", rowTemplate.transform, btnSprite, uiFont, "Hapus", 14, ColRustDanger, ColOffWhite);
            rowRemoveBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 76f;

            GameObject billBox = CreateSlicedPanel("BillingSummaryBox", cartCard.transform, btnSprite, ColAlabaster);
            billBox.AddComponent<LayoutElement>().preferredHeight = 148f;
            VerticalLayoutGroup billVLG = billBox.AddComponent<VerticalLayoutGroup>();
            billVLG.padding = new RectOffset(20, 20, 12, 12);
            billVLG.spacing = 5f;
            billVLG.childControlWidth = true;
            billVLG.childControlHeight = true;
            billVLG.childForceExpandHeight = true;

            Text subTxt = CreateBillRow(billBox.transform, uiFont, "Subtotal Menu", 15, ColInkPrimary, ColInkPrimary);
            Text taxTxt = CreateBillRow(billBox.transform, uiFont, "Pajak Restoran (PB1 10%)", 15, ColInkSecondary, ColInkSecondary);
            Text svcTxt = CreateBillRow(billBox.transform, uiFont, "Biaya Layanan (5%)", 15, ColInkSecondary, ColInkSecondary);
            CreateDivider(billBox.transform, dividerSprite, 8f);
            Text grandTxt = CreateBillRow(billBox.transform, uiFont, "Total Bayar", 20, ColInkPrimary, ColTerracotta, true);

            GameObject cartFooter = new GameObject("CartFooterRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            cartFooter.transform.SetParent(cartCard.transform, false);
            cartFooter.AddComponent<LayoutElement>().preferredHeight = 52f;
            HorizontalLayoutGroup cfHLG = cartFooter.GetComponent<HorizontalLayoutGroup>();
            cfHLG.spacing = 14f;
            cfHLG.childControlWidth = true;
            cfHLG.childControlHeight = true;
            cfHLG.childForceExpandWidth = true;

            Button continueBtn = CreateStyledButton("ContinueBrowseButton", cartFooter.transform, btnSprite, uiFont, "Kembali ke Katalog", 16, ColAlabaster, ColInkPrimary);
            Button checkoutBtn = CreateStyledButton("CheckoutButton", cartFooter.transform, btnSprite, uiFont, "Kirim Pesanan", 17, ColTerracotta, ColOffWhite);

            // =================================================================
            //  SCREEN 4: ORDER CONFIRMATION MODAL
            // =================================================================
            GameObject orderSuccessBackdrop = CreateImagePanel("OrderSuccessPanel", canvasObj.transform, null, ColOverlayDim);
            StretchFull(orderSuccessBackdrop.GetComponent<RectTransform>());

            GameObject orderCard = CreateSlicedPanel("OrderSuccessCard", orderSuccessBackdrop.transform, panelSprite, ColLinenPanel);
            RectTransform ocRT = orderCard.GetComponent<RectTransform>();
            ocRT.anchorMin = new Vector2(0.24f, 0.14f);
            ocRT.anchorMax = new Vector2(0.76f, 0.86f);
            ocRT.offsetMin = Vector2.zero;
            ocRT.offsetMax = Vector2.zero;

            VerticalLayoutGroup ocVLG = orderCard.AddComponent<VerticalLayoutGroup>();
            ocVLG.padding = new RectOffset(36, 36, 30, 30);
            ocVLG.spacing = 14f;
            ocVLG.childAlignment = TextAnchor.UpperCenter;
            ocVLG.childControlWidth = true;
            ocVLG.childControlHeight = true;
            ocVLG.childForceExpandWidth = true;
            ocVLG.childForceExpandHeight = false;

            GameObject iconChkWrap = new GameObject("CheckWrap", typeof(RectTransform));
            iconChkWrap.transform.SetParent(orderCard.transform, false);
            iconChkWrap.AddComponent<LayoutElement>().preferredHeight = 52f;
            GameObject iconChk = CreateImagePanel("SuccessIcon", iconChkWrap.transform, iconCheck, ColSageOlive);
            RectTransform chkRT = iconChk.GetComponent<RectTransform>();
            chkRT.anchorMin = new Vector2(0.5f, 0.5f);
            chkRT.anchorMax = new Vector2(0.5f, 0.5f);
            chkRT.sizeDelta = new Vector2(52f, 52f);

            Text osTitle = CreateText("OrderSuccessTitle", orderCard.transform, uiFont, "Pesanan Diterima", 24, FontStyle.Bold, TextAnchor.MiddleCenter, ColInkPrimary);
            osTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 34f;

            CreateDivider(orderCard.transform, dividerSprite, 8f);

            GameObject receiptBox = CreateSlicedPanel("ReceiptBox", orderCard.transform, btnSprite, ColAlabaster);
            receiptBox.AddComponent<LayoutElement>().flexibleHeight = 1f;
            Text orderReceiptTxt = CreateText("OrderReceiptSummaryText", receiptBox.transform, uiFont, "", 15, FontStyle.Normal, TextAnchor.MiddleCenter, ColInkPrimary);
            StretchFull(orderReceiptTxt.rectTransform, 20, 20, 14, 14);

            Button finishOrderBtn = CreateStyledButton("FinishOrderButton", orderCard.transform, btnSprite, uiFont, "Kembali ke Beranda", 17, ColTerracotta, ColOffWhite);
            finishOrderBtn.gameObject.AddComponent<LayoutElement>().preferredHeight = 52f;

            // =================================================================
            //  MODALS: PANDUAN & LISENSI ASET 80/20
            // =================================================================
            GameObject guideBackdrop = CreateImagePanel("GuideModalPanel", canvasObj.transform, null, ColOverlayDim);
            StretchFull(guideBackdrop.GetComponent<RectTransform>());
            GameObject guideCard = CreateSlicedPanel("GuideCard", guideBackdrop.transform, panelSprite, ColLinenPanel);
            RectTransform gcRT = guideCard.GetComponent<RectTransform>();
            gcRT.anchorMin = new Vector2(0.22f, 0.14f);
            gcRT.anchorMax = new Vector2(0.78f, 0.86f);
            gcRT.offsetMin = Vector2.zero;
            gcRT.offsetMax = Vector2.zero;

            VerticalLayoutGroup gcVLG = guideCard.AddComponent<VerticalLayoutGroup>();
            gcVLG.padding = new RectOffset(36, 36, 30, 30);
            gcVLG.spacing = 14f;
            gcVLG.childControlWidth = true;
            gcVLG.childControlHeight = true;
            gcVLG.childForceExpandWidth = true;
            gcVLG.childForceExpandHeight = false;

            Text gTitle = CreateText("GuideTitle", guideCard.transform, uiFont, "Panduan Penggunaan Menu AR", 23, FontStyle.Bold, TextAnchor.MiddleLeft, ColInkPrimary);
            gTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 34f;
            CreateDivider(guideCard.transform, dividerSprite, 8f);

            Text gBody = CreateText("GuideBody", guideCard.transform, uiFont,
                "1. Pilih 'Lihat Katalog Menu' di beranda untuk membuka daftar 10 hidangan.\n\n" +
                "2. Saring berdasarkan kategori (Main, Pastry, Minum), lalu pilih menu untuk menampilkan model 3D skala 1:1 di meja.\n\n" +
                "3. Seret objek 3D untuk memutar 360 derajat, gulir mouse atau cubit layar untuk zoom, dan tekan 'Label Bahan' untuk melihat komposisi.\n\n" +
                "4. Buka tab 'Pindai Kartu AR' atau tekan angka 1-0 pada keyboard untuk menguji simulasi 10 kartu marker (MKR-01 s/d MKR-10).\n\n" +
                "5. Atur jumlah porsi di panel kanan, tekan 'Tambah ke Pesanan', lalu periksa tagihan di tombol Pesanan. Tekan Esc kapan saja untuk menutup jendela.",
                16, FontStyle.Normal, TextAnchor.UpperLeft, ColInkPrimary);
            gBody.lineSpacing = 1.28f;
            gBody.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            Button closeGuideBtn = CreateStyledButton("CloseGuideButton", guideCard.transform, btnSprite, uiFont, "Tutup Panduan", 17, ColEspressoBtn, ColOffWhite);
            closeGuideBtn.gameObject.AddComponent<LayoutElement>().preferredHeight = 50f;

            GameObject creditsBackdrop = CreateImagePanel("CreditsModalPanel", canvasObj.transform, null, ColOverlayDim);
            StretchFull(creditsBackdrop.GetComponent<RectTransform>());
            GameObject creditsCard = CreateSlicedPanel("CreditsCard", creditsBackdrop.transform, panelSprite, ColLinenPanel);
            RectTransform crtRT = creditsCard.GetComponent<RectTransform>();
            crtRT.anchorMin = new Vector2(0.20f, 0.12f);
            crtRT.anchorMax = new Vector2(0.80f, 0.88f);
            crtRT.offsetMin = Vector2.zero;
            crtRT.offsetMax = Vector2.zero;

            VerticalLayoutGroup crVLG = creditsCard.AddComponent<VerticalLayoutGroup>();
            crVLG.padding = new RectOffset(36, 36, 30, 30);
            crVLG.spacing = 14f;
            crVLG.childControlWidth = true;
            crVLG.childControlHeight = true;
            crVLG.childForceExpandWidth = true;
            crVLG.childForceExpandHeight = false;

            Text cTitle = CreateText("CreditsTitle", creditsCard.transform, uiFont, "Kepatuhan Lisensi Aset (80/20)", 23, FontStyle.Bold, TextAnchor.MiddleLeft, ColInkPrimary);
            cTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 34f;
            CreateDivider(creditsCard.transform, dividerSprite, 8f);

            Text auditTxt = CreateText("ComplianceAuditText", creditsCard.transform, uiFont, "", 15, FontStyle.Normal, TextAnchor.UpperLeft, ColInkPrimary);
            auditTxt.lineSpacing = 1.28f;
            auditTxt.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            Button closeCreditsBtn = CreateStyledButton("CloseCreditsButton", creditsCard.transform, btnSprite, uiFont, "Tutup", 17, ColEspressoBtn, ColOffWhite);
            closeCreditsBtn.gameObject.AddComponent<LayoutElement>().preferredHeight = 50f;

            // =================================================================
            //  WIRING SERIALIZED REFERENCES
            // =================================================================
            SerializedObject markerSO = new SerializedObject(markerCtrl);
            markerSO.FindProperty("gestureController").objectReferenceValue = gestureCtrl;
            markerSO.FindProperty("uiManager").objectReferenceValue = uiManager;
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
            uiSO.FindProperty("startCatalogFromHomeButton").objectReferenceValue = startCatalogBtn;
            uiSO.FindProperty("startARScanFromHomeButton").objectReferenceValue = startARBtn;
            uiSO.FindProperty("openGuideFromHomeButton").objectReferenceValue = guideHomeBtn;
            uiSO.FindProperty("openCreditsFromHomeButton").objectReferenceValue = creditsHomeBtn;

            uiSO.FindProperty("arViewportHudPanel").objectReferenceValue = arHudPanel;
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

            Debug.Log($"[ARMenuSceneSetup] MainARScene rebuilt with Warm Minimalist Bistro UI. SaveScene={saved}.");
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
            ColorBlock cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(0.93f, 0.90f, 0.86f, 1f);
            cb.pressedColor = new Color(0.84f, 0.80f, 0.75f, 1f);
            cb.selectedColor = new Color(0.90f, 0.82f, 0.74f, 1f);
            cb.fadeDuration = 0.08f;
            btn.colors = cb;

            Text txt = CreateText("Label", go.transform, font, label, fontSize, FontStyle.Bold, TextAnchor.MiddleCenter, textColor);
            StretchFull(txt.rectTransform, 8, 8, 4, 4);
            return btn;
        }

        private static void CreateFactColumn(Transform parent, Sprite bgSprite, Font font, string headline, string caption)
        {
            GameObject box = CreateSlicedPanel("FactBox_" + headline, parent, bgSprite, ColAlabaster);
            VerticalLayoutGroup vlg = box.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(12, 12, 10, 10);
            vlg.spacing = 2f;
            vlg.childAlignment = TextAnchor.MiddleLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;

            CreateText("FactValue", box.transform, font, headline, 17, FontStyle.Bold, TextAnchor.MiddleLeft, ColInkPrimary);
            CreateText("FactCaption", box.transform, font, caption, 12, FontStyle.Normal, TextAnchor.MiddleLeft, ColInkSecondary);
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
            img.color = ColStoneBorder;
            if (dividerSprite != null) img.sprite = dividerSprite;
            img.raycastTarget = false;
        }
    }
}
