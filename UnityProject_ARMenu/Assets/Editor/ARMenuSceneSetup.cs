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
    /// Editor tool: Builds MainARScene.unity programmatically (v3.1 — Crisp Anti-Clip Responsive UI).
    /// Perbaikan v3.1:
    ///  • Uncompressed / No-Mipmap sprite import agar panel, tombol & ikon tajam (tidak blur).
    ///  • Seluruh LayoutGroup menggunakan childControlWidth/Height = true + anchor persentase elastis
    ///    sehingga zero clipping di Free Aspect, 4:3, 5:4, 16:9, maupun Portrait.
    /// </summary>
    public static class ARMenuSceneSetup
    {
        private const string ScenePath = "Assets/Scenes/MainARScene.unity";
        private const string BurgerModelPath = "Assets/Models/Food_01_Burger.fbx";

        private const string GlassCardPath = "Assets/UI/UI_GlassCard.png";
        private const string ButtonPrimaryPath = "Assets/UI/UI_ButtonPrimary.png";
        private const string PillBadgePath = "Assets/UI/UI_PillBadge.png";
        private const string CardOutlinePath = "Assets/UI/UI_CardOutline.png";
        private const string StageGlowPath = "Assets/UI/UI_StageGlow.png";
        private const string GradientLeftPath = "Assets/UI/UI_GradientLeft.png";
        private const string DividerPath = "Assets/UI/UI_Divider.png";

        private const string IconMainPath = "Assets/UI/UI_Icon_Main.png";
        private const string IconDessertPath = "Assets/UI/UI_Icon_Dessert.png";
        private const string IconDrinkPath = "Assets/UI/UI_Icon_Drink.png";
        private const string IconCheckPath = "Assets/UI/UI_Icon_Check.png";
        private const string IconARPath = "Assets/UI/UI_Icon_AR.png";
        private const string IconCartPath = "Assets/UI/UI_Icon_Cart.png";

        // ==================== High-Contrast Dark Bistro Palette ====================
        private static readonly Color ColStageBackdrop = new Color(0.055f, 0.062f, 0.090f, 1f);
        private static readonly Color ColGlassPanel = new Color(0.075f, 0.092f, 0.140f, 0.96f);
        private static readonly Color ColSurfaceCard = new Color(0.120f, 0.145f, 0.210f, 0.98f);
        private static readonly Color ColSurfaceInner = new Color(0.160f, 0.195f, 0.275f, 0.98f);
        private static readonly Color ColTopBar = new Color(0.050f, 0.062f, 0.100f, 0.96f);
        private static readonly Color ColOverlayDim = new Color(0.015f, 0.020f, 0.035f, 0.88f);

        private static readonly Color ColAccentAmber = new Color(0.95f, 0.56f, 0.12f, 1f);
        private static readonly Color ColAccentEmerald = new Color(0.10f, 0.68f, 0.42f, 1f);
        private static readonly Color ColAccentBlue = new Color(0.18f, 0.52f, 0.86f, 1f);
        private static readonly Color ColBtnNeutral = new Color(0.20f, 0.24f, 0.33f, 1f);
        private static readonly Color ColBtnDanger = new Color(0.76f, 0.22f, 0.24f, 1f);

        private static readonly Color ColTextPrimary = new Color(0.97f, 0.98f, 1.00f, 1f);
        private static readonly Color ColTextSecondary = new Color(0.84f, 0.87f, 0.93f, 1f);
        private static readonly Color ColTextGold = new Color(1.00f, 0.82f, 0.30f, 1f);
        private static readonly Color ColTextSuccess = new Color(0.42f, 0.94f, 0.60f, 1f);

        [MenuItem("ARMenu/Build Foundation Scene (MainARScene)")]
        public static void BuildFoundationScene()
        {
            // 0A. Import UI Sprites with Uncompressed + No Mipmap for crisp rendering
            Sprite glassCard = EnsureCrispSprite(GlassCardPath, new Vector4(28, 28, 28, 28));
            Sprite btnSprite = EnsureCrispSprite(ButtonPrimaryPath, new Vector4(22, 22, 22, 22));
            Sprite pillSprite = EnsureCrispSprite(PillBadgePath, new Vector4(30, 30, 30, 30));
            Sprite outlineSprite = EnsureCrispSprite(CardOutlinePath, new Vector4(22, 22, 22, 22));
            Sprite stageGlowSprite = EnsureCrispSprite(StageGlowPath, Vector4.zero);
            Sprite gradLeftSprite = EnsureCrispSprite(GradientLeftPath, Vector4.zero);
            Sprite dividerSprite = EnsureCrispSprite(DividerPath, Vector4.zero);

            Sprite iconMain = EnsureCrispSprite(IconMainPath, Vector4.zero);
            Sprite iconDessert = EnsureCrispSprite(IconDessertPath, Vector4.zero);
            Sprite iconDrink = EnsureCrispSprite(IconDrinkPath, Vector4.zero);
            Sprite iconCheck = EnsureCrispSprite(IconCheckPath, Vector4.zero);
            Sprite iconAR = EnsureCrispSprite(IconARPath, Vector4.zero);
            Sprite iconCart = EnsureCrispSprite(IconCartPath, Vector4.zero);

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

            // ===== 2. WARM STUDIO LIGHTING =====
            GameObject keyLightObj = new GameObject("Key Directional Light");
            Light keyLight = keyLightObj.AddComponent<Light>();
            keyLight.type = LightType.Directional;
            keyLight.color = new Color(1.0f, 0.95f, 0.88f);
            keyLight.intensity = 1.25f;
            keyLight.shadows = LightShadows.Soft;
            keyLightObj.transform.rotation = Quaternion.Euler(46f, -35f, 0f);

            GameObject fillLightObj = new GameObject("Fill Rim Light");
            Light fillLight = fillLightObj.AddComponent<Light>();
            fillLight.type = LightType.Directional;
            fillLight.color = new Color(0.70f, 0.82f, 1.0f);
            fillLight.intensity = 0.42f;
            fillLight.shadows = LightShadows.None;
            fillLightObj.transform.rotation = Quaternion.Euler(20f, 145f, 0f);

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
                    tableMat.color = new Color(0.18f, 0.14f, 0.11f, 1f);
                    AssetDatabase.CreateAsset(tableMat, matPath);
                }
                else if (urpLit != null && tableMat.shader != urpLit)
                {
                    tableMat.shader = urpLit;
                    tableMat.color = new Color(0.18f, 0.14f, 0.11f, 1f);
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

            // ===== 7. CANVAS (1600x900 Balanced Reference — Crisp Text + Universal Aspect Fit) =====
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
            if (uiFont == null) uiFont = Font.CreateDynamicFontFromOSFont("Arial", 22);

            // =================================================================
            //  SCREEN 1: HOME DASHBOARD (Zero Clipping Responsive Anchor)
            // =================================================================
            GameObject homePanel = new GameObject("HomeDashboardPanel", typeof(RectTransform));
            homePanel.transform.SetParent(canvasObj.transform, false);
            StretchFull(homePanel.GetComponent<RectTransform>());

            GameObject leftScrim = CreateImagePanel("LeftGradientScrim", homePanel.transform, gradLeftSprite, new Color(0.03f, 0.04f, 0.07f, 0.92f));
            RectTransform lsRT = leftScrim.GetComponent<RectTransform>();
            lsRT.anchorMin = new Vector2(0f, 0f);
            lsRT.anchorMax = new Vector2(0.58f, 1f);
            lsRT.offsetMin = Vector2.zero;
            lsRT.offsetMax = Vector2.zero;
            leftScrim.GetComponent<Image>().raycastTarget = false;

            GameObject heroGlow = CreateImagePanel("StageAmbientGlow", homePanel.transform, stageGlowSprite, new Color(0.95f, 0.56f, 0.14f, 0.14f));
            RectTransform hgRT = heroGlow.GetComponent<RectTransform>();
            hgRT.anchorMin = new Vector2(0.73f, 0.50f);
            hgRT.anchorMax = new Vector2(0.73f, 0.50f);
            hgRT.sizeDelta = new Vector2(760f, 760f);
            heroGlow.GetComponent<Image>().raycastTarget = false;

            // Showcase Caption Pill (Right Bottom)
            GameObject showcaseTag = CreateSlicedPanel("ShowcaseTag", homePanel.transform, pillSprite, new Color(0.08f, 0.10f, 0.16f, 0.90f));
            RectTransform stRT = showcaseTag.GetComponent<RectTransform>();
            stRT.anchorMin = new Vector2(1f, 0f);
            stRT.anchorMax = new Vector2(1f, 0f);
            stRT.pivot = new Vector2(1f, 0f);
            stRT.anchoredPosition = new Vector2(-28f, 24f);
            stRT.sizeDelta = new Vector2(440f, 44f);
            Text stTxt = CreateText("ShowcaseLabel", showcaseTag.transform, uiFont, "PREVIEW 3D 1:1  •  BEEF BURGER & FRIES", 15, FontStyle.Bold, TextAnchor.MiddleCenter, ColTextGold, true);
            StretchFull(stTxt.rectTransform, 14, 14, 4, 4);

            // Home Hub Card (Percentage Anchor: 3%-48% Width, 5%-95% Height — NEVER clips!)
            GameObject homeCard = CreateSlicedPanel("HomeHubCard", homePanel.transform, glassCard, ColGlassPanel);
            RectTransform homeCardRT = homeCard.GetComponent<RectTransform>();
            homeCardRT.anchorMin = new Vector2(0.03f, 0.05f);
            homeCardRT.anchorMax = new Vector2(0.48f, 0.95f);
            homeCardRT.offsetMin = Vector2.zero;
            homeCardRT.offsetMax = Vector2.zero;

            VerticalLayoutGroup homeVLG = homeCard.AddComponent<VerticalLayoutGroup>();
            homeVLG.padding = new RectOffset(34, 34, 30, 28);
            homeVLG.spacing = 11f;
            homeVLG.childAlignment = TextAnchor.UpperLeft;
            homeVLG.childControlWidth = true;
            homeVLG.childControlHeight = true;
            homeVLG.childForceExpandWidth = true;
            homeVLG.childForceExpandHeight = false;

            // Badge Row (childControlWidth = true so PreferredWidth 360px is respected!)
            GameObject badgeWrap = new GameObject("BadgeWrap", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            badgeWrap.transform.SetParent(homeCard.transform, false);
            var bwLE = badgeWrap.AddComponent<LayoutElement>();
            bwLE.preferredHeight = 36f;
            bwLE.minHeight = 32f;
            HorizontalLayoutGroup bwHLG = badgeWrap.GetComponent<HorizontalLayoutGroup>();
            bwHLG.childAlignment = TextAnchor.MiddleLeft;
            bwHLG.childControlWidth = true;
            bwHLG.childControlHeight = true;
            bwHLG.childForceExpandWidth = false;

            GameObject heroBadge = CreateSlicedPanel("HeroBadge", badgeWrap.transform, pillSprite, new Color(0.95f, 0.56f, 0.14f, 0.24f));
            heroBadge.AddComponent<LayoutElement>().preferredWidth = 360f;
            Text hbTxt = CreateText("BadgeLabel", heroBadge.transform, uiFont, "AR RESTAURANT MENU  •  SKALA 1:1", 15, FontStyle.Bold, TextAnchor.MiddleCenter, ColTextGold, true);
            StretchFull(hbTxt.rectTransform, 14, 14, 2, 2);

            // Hero Title
            Text homeTitle = CreateText("HomeTitle", homeCard.transform, uiFont, "LA TABLE\nBISTRO MENU", 42, FontStyle.Bold, TextAnchor.MiddleLeft, ColTextPrimary, true);
            homeTitle.lineSpacing = 1.05f;
            var htLE = homeTitle.gameObject.AddComponent<LayoutElement>();
            htLE.preferredHeight = 96f;
            htLE.minHeight = 82f;

            // Subtitle
            Text homeSub = CreateText("HomeSubtitle", homeCard.transform, uiFont,
                "Lihat porsi asli hidangan dalam 3D interaktif sebelum memesan.\nPutar 360°, cek komposisi bahan, kalori & alergen dengan mudah.",
                17, FontStyle.Normal, TextAnchor.UpperLeft, ColTextSecondary, true);
            homeSub.lineSpacing = 1.2f;
            var hsLE = homeSub.gameObject.AddComponent<LayoutElement>();
            hsLE.preferredHeight = 52f;
            hsLE.minHeight = 44f;

            CreateDivider(homeCard.transform, dividerSprite, 10f);

            // 3 Feature Rows (Proper childControlHeight so heights are exact!)
            CreateFeatureRow(homeCard.transform, outlineSprite, iconMain, uiFont, ColAccentAmber,
                "1. Pilih Menu Favorit", "Telusuri 10 hidangan bistro atau pilih kategori menu.");
            CreateFeatureRow(homeCard.transform, outlineSprite, iconAR, uiFont, ColAccentBlue,
                "2. Putar 3D Skala Nyata", "Periksa porsi di piring 22 cm dari segala sudut.");
            CreateFeatureRow(homeCard.transform, outlineSprite, iconCart, uiFont, ColAccentEmerald,
                "3. Pesan ke Meja Anda", "Atur jumlah porsi, pilih nomor meja & lihat tagihan.");

            // Elastic spacer so CTA stays neatly anchored at bottom of card
            GameObject homeFlex = new GameObject("FlexSpacer", typeof(RectTransform), typeof(LayoutElement));
            homeFlex.transform.SetParent(homeCard.transform, false);
            var hfLE = homeFlex.GetComponent<LayoutElement>();
            hfLE.minHeight = 4f;
            hfLE.flexibleHeight = 1f;

            // Primary CTA Button
            Button startCatalogBtn = CreateStyledButton("StartCatalogButton", homeCard.transform, btnSprite, uiFont,
                "BUKA KATALOG MENU & 3D", 20, ColAccentAmber, ColTextPrimary);
            var ctaLE = startCatalogBtn.gameObject.AddComponent<LayoutElement>();
            ctaLE.preferredHeight = 58f;
            ctaLE.minHeight = 48f;

            // Secondary Buttons Row
            GameObject secRow = new GameObject("SecondaryRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            secRow.transform.SetParent(homeCard.transform, false);
            var secLE = secRow.AddComponent<LayoutElement>();
            secLE.preferredHeight = 46f;
            secLE.minHeight = 40f;
            HorizontalLayoutGroup secHLG = secRow.GetComponent<HorizontalLayoutGroup>();
            secHLG.spacing = 10f;
            secHLG.childControlWidth = true;
            secHLG.childControlHeight = true;
            secHLG.childForceExpandWidth = true;

            Button startARBtn = CreateStyledButton("StartARScanButton", secRow.transform, btnSprite, uiFont, "Scan Kartu AR", 15, ColAccentBlue, ColTextPrimary);
            Button guideHomeBtn = CreateStyledButton("OpenGuideButton", secRow.transform, btnSprite, uiFont, "Panduan", 15, ColBtnNeutral, ColTextPrimary);
            Button creditsHomeBtn = CreateStyledButton("OpenCreditsButton", secRow.transform, btnSprite, uiFont, "Lisensi 80/20", 15, ColBtnNeutral, ColTextPrimary);

            // =================================================================
            //  SCREEN 2: AR MENU STUDIO (Responsive 3-Zone)
            // =================================================================
            GameObject arHudPanel = new GameObject("ARViewportHudPanel", typeof(RectTransform));
            arHudPanel.transform.SetParent(canvasObj.transform, false);
            StretchFull(arHudPanel.GetComponent<RectTransform>());

            // ----- TOP NAVIGATION BAR (Height 72px) -----
            GameObject topBar = CreateImagePanel("TopBar", arHudPanel.transform, null, ColTopBar);
            RectTransform topRT = topBar.GetComponent<RectTransform>();
            topRT.anchorMin = new Vector2(0f, 1f);
            topRT.anchorMax = new Vector2(1f, 1f);
            topRT.pivot = new Vector2(0.5f, 1f);
            topRT.anchoredPosition = Vector2.zero;
            topRT.sizeDelta = new Vector2(0f, 72f);

            HorizontalLayoutGroup topHLG = topBar.AddComponent<HorizontalLayoutGroup>();
            topHLG.padding = new RectOffset(20, 20, 11, 11);
            topHLG.spacing = 12f;
            topHLG.childAlignment = TextAnchor.MiddleLeft;
            topHLG.childControlWidth = true;
            topHLG.childControlHeight = true;
            topHLG.childForceExpandWidth = false;

            Button backHomeBtn = CreateStyledButton("BackToHomeButton", topBar.transform, btnSprite, uiFont, "< Beranda", 16, ColBtnNeutral, ColTextPrimary);
            backHomeBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 135f;

            GameObject tabsWrap = CreateSlicedPanel("ModeTabsWrap", topBar.transform, pillSprite, ColSurfaceCard);
            tabsWrap.AddComponent<LayoutElement>().preferredWidth = 360f;
            HorizontalLayoutGroup tabsHLG = tabsWrap.AddComponent<HorizontalLayoutGroup>();
            tabsHLG.padding = new RectOffset(5, 5, 5, 5);
            tabsHLG.spacing = 5f;
            tabsHLG.childControlWidth = true;
            tabsHLG.childControlHeight = true;
            tabsHLG.childForceExpandWidth = true;

            Button tabCatalogBtn = CreateStyledButton("TabCatalogButton", tabsWrap.transform, pillSprite, uiFont, "Katalog Menu", 15, ColAccentAmber, ColTextPrimary);
            Button tabARScanBtn = CreateStyledButton("TabARScanButton", tabsWrap.transform, pillSprite, uiFont, "Scan Kartu AR", 15, ColSurfaceInner, ColTextPrimary);

            GameObject statusPill = CreateSlicedPanel("StatusPill", topBar.transform, pillSprite, ColSurfaceCard);
            statusPill.AddComponent<LayoutElement>().flexibleWidth = 1f;
            Text trackingStatusTxt = CreateText("TrackingStatusText", statusPill.transform, uiFont, "Pilih menu untuk melihat tampilan 3D", 16, FontStyle.Bold, TextAnchor.MiddleCenter, ColTextPrimary, true);
            StretchFull(trackingStatusTxt.rectTransform, 14, 14, 4, 4);

            Button openCartBtn = CreateStyledButton("OpenCartButton", topBar.transform, btnSprite, uiFont, "Pesanan", 16, ColAccentAmber, ColTextPrimary);
            openCartBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 170f;
            Text openCartLabel = openCartBtn.GetComponentInChildren<Text>();
            openCartLabel.name = "OpenCartButtonLabelText";

            GameObject badgeObj = CreateSlicedPanel("CartBadge", openCartBtn.transform, pillSprite, ColBtnDanger);
            RectTransform badgeRT = badgeObj.GetComponent<RectTransform>();
            badgeRT.anchorMin = new Vector2(1f, 1f);
            badgeRT.anchorMax = new Vector2(1f, 1f);
            badgeRT.pivot = new Vector2(0.5f, 0.5f);
            badgeRT.anchoredPosition = new Vector2(-6f, -6f);
            badgeRT.sizeDelta = new Vector2(30f, 26f);
            Text cartBadgeTxt = CreateText("CartBadgeCountText", badgeObj.transform, uiFont, "0", 14, FontStyle.Bold, TextAnchor.MiddleCenter, ColTextPrimary, false);
            StretchFull(cartBadgeTxt.rectTransform);

            // ----- LEFT PANEL (Percentage Anchors: 1.5%..28.5% width) -----
            GameObject leftPanel = CreateSlicedPanel("LeftStudioPanel", arHudPanel.transform, glassCard, ColGlassPanel);
            RectTransform leftRT = leftPanel.GetComponent<RectTransform>();
            leftRT.anchorMin = new Vector2(0.015f, 0.025f);
            leftRT.anchorMax = new Vector2(0.285f, 0.895f);
            leftRT.offsetMin = Vector2.zero;
            leftRT.offsetMax = Vector2.zero;

            // Catalog Group
            GameObject catalogGroup = new GameObject("CatalogModeGroup", typeof(RectTransform), typeof(VerticalLayoutGroup));
            catalogGroup.transform.SetParent(leftPanel.transform, false);
            StretchFull(catalogGroup.GetComponent<RectTransform>(), 16, 16, 16, 16);
            VerticalLayoutGroup cgVLG = catalogGroup.GetComponent<VerticalLayoutGroup>();
            cgVLG.spacing = 10f;
            cgVLG.childControlWidth = true;
            cgVLG.childControlHeight = true;
            cgVLG.childForceExpandWidth = true;
            cgVLG.childForceExpandHeight = false;

            Text catHeaderTxt = CreateText("CatalogHeader", catalogGroup.transform, uiFont, "DAFTAR MENU BISTRO", 19, FontStyle.Bold, TextAnchor.MiddleLeft, ColTextPrimary, true);
            catHeaderTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f;

            GameObject filterRow = new GameObject("FilterRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            filterRow.transform.SetParent(catalogGroup.transform, false);
            filterRow.AddComponent<LayoutElement>().preferredHeight = 36f;
            HorizontalLayoutGroup frHLG = filterRow.GetComponent<HorizontalLayoutGroup>();
            frHLG.spacing = 5f;
            frHLG.childControlWidth = true;
            frHLG.childControlHeight = true;
            frHLG.childForceExpandWidth = true;

            Button fAllBtn = CreateStyledButton("FilterAllBtn", filterRow.transform, pillSprite, uiFont, "Semua", 14, ColAccentBlue, ColTextPrimary);
            Button fMainBtn = CreateStyledButton("FilterMainBtn", filterRow.transform, pillSprite, uiFont, "Main", 14, ColSurfaceInner, ColTextPrimary);
            Button fDesBtn = CreateStyledButton("FilterDessertBtn", filterRow.transform, pillSprite, uiFont, "Dessert", 14, ColSurfaceInner, ColTextPrimary);
            Button fDrkBtn = CreateStyledButton("FilterDrinkBtn", filterRow.transform, pillSprite, uiFont, "Minum", 14, ColSurfaceInner, ColTextPrimary);

            GameObject catScrollObj = CreateSlicedPanel("CatalogScroll", catalogGroup.transform, btnSprite, new Color(0.05f, 0.06f, 0.10f, 0.65f));
            catScrollObj.AddComponent<LayoutElement>().flexibleHeight = 1f;
            ScrollRect catScroll = catScrollObj.AddComponent<ScrollRect>();
            catScroll.horizontal = false;
            catScroll.vertical = true;
            catScroll.scrollSensitivity = 32f;

            GameObject catViewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
            catViewport.transform.SetParent(catScrollObj.transform, false);
            StretchFull(catViewport.GetComponent<RectTransform>(), 8, 8, 8, 8);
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

            // Catalog Item Template (Anchored children inside 92px card)
            GameObject catTemplate = CreateSlicedPanel("CatalogItemTemplate", catContainer.transform, btnSprite, ColSurfaceCard);
            catTemplate.AddComponent<LayoutElement>().preferredHeight = 92f;
            catTemplate.AddComponent<Button>();

            GameObject iconWrap = CreateSlicedPanel("IconWrap", catTemplate.transform, pillSprite, ColAccentAmber);
            RectTransform iwRT = iconWrap.GetComponent<RectTransform>();
            iwRT.anchorMin = new Vector2(0f, 0.5f);
            iwRT.anchorMax = new Vector2(0f, 0.5f);
            iwRT.pivot = new Vector2(0f, 0.5f);
            iwRT.anchoredPosition = new Vector2(10f, 0f);
            iwRT.sizeDelta = new Vector2(46f, 46f);
            GameObject catIconObj = CreateImagePanel("CategoryIcon", iconWrap.transform, iconMain, ColTextPrimary);
            StretchFull(catIconObj.GetComponent<RectTransform>(), 8, 8, 8, 8);

            Text ctTitle = CreateText("ItemTitle", catTemplate.transform, uiFont, "Nama Hidangan", 16, FontStyle.Bold, TextAnchor.MiddleLeft, ColTextPrimary, true);
            RectTransform cttRT = ctTitle.rectTransform;
            cttRT.anchorMin = new Vector2(0f, 1f);
            cttRT.anchorMax = new Vector2(1f, 1f);
            cttRT.offsetMin = new Vector2(66f, -34f);
            cttRT.offsetMax = new Vector2(-78f, -8f);

            Text ctMeta = CreateText("ItemMeta", catTemplate.transform, uiFont, "720 kcal • Main", 13, FontStyle.Normal, TextAnchor.MiddleLeft, ColTextSecondary, false);
            RectTransform ctmRT = ctMeta.rectTransform;
            ctmRT.anchorMin = new Vector2(0f, 0.5f);
            ctmRT.anchorMax = new Vector2(1f, 0.5f);
            ctmRT.offsetMin = new Vector2(66f, -10f);
            ctmRT.offsetMax = new Vector2(-78f, 10f);

            Text ctPrice = CreateText("ItemPrice", catTemplate.transform, uiFont, "Rp 68.000", 16, FontStyle.Bold, TextAnchor.MiddleLeft, ColTextGold, true);
            RectTransform ctpRT = ctPrice.rectTransform;
            ctpRT.anchorMin = new Vector2(0f, 0f);
            ctpRT.anchorMax = new Vector2(1f, 0f);
            ctpRT.offsetMin = new Vector2(66f, 8f);
            ctpRT.offsetMax = new Vector2(-78f, 32f);

            GameObject stBadge = CreateSlicedPanel("StatusBadge", catTemplate.transform, pillSprite, ColAccentEmerald);
            RectTransform sbRT = stBadge.GetComponent<RectTransform>();
            sbRT.anchorMin = new Vector2(1f, 0.5f);
            sbRT.anchorMax = new Vector2(1f, 0.5f);
            sbRT.pivot = new Vector2(1f, 0.5f);
            sbRT.anchoredPosition = new Vector2(-10f, 0f);
            sbRT.sizeDelta = new Vector2(64f, 26f);
            Text stBadgeTxt = CreateText("StatusText", stBadge.transform, uiFont, "3D SIAP", 11, FontStyle.Bold, TextAnchor.MiddleCenter, ColTextPrimary, false);
            StretchFull(stBadgeTxt.rectTransform, 4, 4, 2, 2);

            // AR Marker Scan Simulator Group
            GameObject arScanGroup = new GameObject("ARScanModeGroup", typeof(RectTransform), typeof(VerticalLayoutGroup));
            arScanGroup.transform.SetParent(leftPanel.transform, false);
            StretchFull(arScanGroup.GetComponent<RectTransform>(), 16, 16, 16, 16);
            VerticalLayoutGroup asgVLG = arScanGroup.GetComponent<VerticalLayoutGroup>();
            asgVLG.spacing = 10f;
            asgVLG.childControlWidth = true;
            asgVLG.childControlHeight = true;
            asgVLG.childForceExpandWidth = true;
            asgVLG.childForceExpandHeight = false;

            Text scanHdr = CreateText("ScanHeader", arScanGroup.transform, uiFont, "SIMULASI SCAN KARTU AR", 19, FontStyle.Bold, TextAnchor.MiddleLeft, ColTextPrimary, true);
            scanHdr.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f;

            Text scanDesc = CreateText("ScanDesc", arScanGroup.transform, uiFont,
                "Uji deteksi 10 Marker Fisik (MKR-01 s/d MKR-10) atau tekan angka 1-0:",
                14, FontStyle.Normal, TextAnchor.UpperLeft, ColTextSecondary, false);
            scanDesc.gameObject.AddComponent<LayoutElement>().preferredHeight = 40f;

            GameObject arScrollObj = CreateSlicedPanel("ARMarkerScroll", arScanGroup.transform, btnSprite, new Color(0.05f, 0.06f, 0.10f, 0.65f));
            arScrollObj.AddComponent<LayoutElement>().flexibleHeight = 1f;
            ScrollRect arScroll = arScrollObj.AddComponent<ScrollRect>();
            arScroll.horizontal = false;
            arScroll.vertical = true;
            arScroll.scrollSensitivity = 32f;

            GameObject arViewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
            arViewport.transform.SetParent(arScrollObj.transform, false);
            StretchFull(arViewport.GetComponent<RectTransform>(), 8, 8, 8, 8);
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

            GameObject arTemplate = CreateSlicedPanel("ARMarkerButtonTemplate", arContainer.transform, btnSprite, ColSurfaceCard);
            arTemplate.AddComponent<LayoutElement>().preferredHeight = 68f;
            arTemplate.AddComponent<Button>();

            GameObject codeBadge = CreateSlicedPanel("MarkerCodeBadge", arTemplate.transform, pillSprite, ColAccentBlue);
            RectTransform cbRT = codeBadge.GetComponent<RectTransform>();
            cbRT.anchorMin = new Vector2(0f, 0.5f);
            cbRT.anchorMax = new Vector2(0f, 0.5f);
            cbRT.pivot = new Vector2(0f, 0.5f);
            cbRT.anchoredPosition = new Vector2(10f, 0f);
            cbRT.sizeDelta = new Vector2(74f, 30f);
            Text codeTxt = CreateText("CodeText", codeBadge.transform, uiFont, "MKR-01", 13, FontStyle.Bold, TextAnchor.MiddleCenter, ColTextPrimary, false);
            StretchFull(codeTxt.rectTransform, 4, 4, 2, 2);

            Text mkrName = CreateText("MarkerMenuName", arTemplate.transform, uiFont, "Menu Name", 15, FontStyle.Bold, TextAnchor.MiddleLeft, ColTextPrimary, true);
            RectTransform mnRT = mkrName.rectTransform;
            mnRT.anchorMin = new Vector2(0f, 1f);
            mnRT.anchorMax = new Vector2(1f, 1f);
            mnRT.offsetMin = new Vector2(94f, -34f);
            mnRT.offsetMax = new Vector2(-10f, -6f);

            Text mkrHint = CreateText("MarkerTargetHint", arTemplate.transform, uiFont, "Marker_01_Burger", 13, FontStyle.Normal, TextAnchor.MiddleLeft, ColTextSecondary, false);
            RectTransform mhRT = mkrHint.rectTransform;
            mhRT.anchorMin = new Vector2(0f, 0f);
            mhRT.anchorMax = new Vector2(1f, 0f);
            mhRT.offsetMin = new Vector2(94f, 6f);
            mhRT.offsetMax = new Vector2(-10f, 30f);

            Button clearStageBtn = CreateStyledButton("ClearStageButton", arScanGroup.transform, btnSprite, uiFont, "Bersihkan Meja", 15, ColBtnNeutral, ColTextPrimary);
            clearStageBtn.gameObject.AddComponent<LayoutElement>().preferredHeight = 44f;

            // ----- CENTER STAGE FEEDBACK (Anchored safely inside 0.30..0.70 center zone!) -----
            GameObject pendingBanner = CreateSlicedPanel("StagePendingBanner", arHudPanel.transform, glassCard, ColGlassPanel);
            RectTransform pbRT = pendingBanner.GetComponent<RectTransform>();
            pbRT.anchorMin = new Vector2(0.31f, 0.36f);
            pbRT.anchorMax = new Vector2(0.69f, 0.64f);
            pbRT.offsetMin = Vector2.zero;
            pbRT.offsetMax = Vector2.zero;
            VerticalLayoutGroup pbVLG = pendingBanner.AddComponent<VerticalLayoutGroup>();
            pbVLG.padding = new RectOffset(24, 24, 20, 20);
            pbVLG.spacing = 10f;
            pbVLG.childAlignment = TextAnchor.MiddleCenter;
            pbVLG.childControlWidth = true;
            pbVLG.childControlHeight = true;
            pbVLG.childForceExpandWidth = true;
            pbVLG.childForceExpandHeight = false;

            Text pbBadge = CreateText("PendingTag", pendingBanner.transform, uiFont, "SLOT MODEL 3D TIM", 14, FontStyle.Bold, TextAnchor.MiddleCenter, ColTextGold, true);
            pbBadge.gameObject.AddComponent<LayoutElement>().preferredHeight = 24f;
            Text pbTitle = CreateText("StagePendingTitleText", pendingBanner.transform, uiFont, "Nama Menu", 22, FontStyle.Bold, TextAnchor.MiddleCenter, ColTextPrimary, true);
            pbTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 34f;
            Text pbBody = CreateText("StagePendingBodyText", pendingBanner.transform, uiFont, "Model 3D sedang disiapkan...", 15, FontStyle.Normal, TextAnchor.MiddleCenter, ColTextSecondary, false);
            pbBody.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            // Floating 3D Controls Bar (Inside center 0.30..0.70 zone!)
            GameObject stageBar = CreateSlicedPanel("StageControlsBar", arHudPanel.transform, pillSprite, new Color(0.06f, 0.08f, 0.13f, 0.92f));
            RectTransform sbBarRT = stageBar.GetComponent<RectTransform>();
            sbBarRT.anchorMin = new Vector2(0.30f, 0.025f);
            sbBarRT.anchorMax = new Vector2(0.70f, 0.025f);
            sbBarRT.pivot = new Vector2(0.5f, 0f);
            sbBarRT.anchoredPosition = Vector2.zero;
            sbBarRT.sizeDelta = new Vector2(0f, 48f);

            HorizontalLayoutGroup scHLG = stageBar.AddComponent<HorizontalLayoutGroup>();
            scHLG.padding = new RectOffset(16, 8, 6, 6);
            scHLG.spacing = 8f;
            scHLG.childAlignment = TextAnchor.MiddleLeft;
            scHLG.childControlWidth = true;
            scHLG.childControlHeight = true;
            scHLG.childForceExpandWidth = false;

            Text scHint = CreateText("GestureHintText", stageBar.transform, uiFont, "Seret 3D: Putar  •  Scroll: Zoom", 14, FontStyle.Normal, TextAnchor.MiddleLeft, ColTextSecondary, false);
            scHint.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            Button resetBtn = CreateStyledButton("Reset1To1Button", stageBar.transform, pillSprite, uiFont, "Reset 1:1", 14, ColAccentBlue, ColTextPrimary);
            resetBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 96f;
            Button stageClearBtn = CreateStyledButton("StageClearPreviewButton", stageBar.transform, pillSprite, uiFont, "Tutup 3D", 14, ColBtnNeutral, ColTextPrimary);
            stageClearBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 92f;

            // ----- RIGHT PANEL (Percentage Anchors: 71.5%..98.5% width) -----
            GameObject rightContainer = new GameObject("RightPanelContainer", typeof(RectTransform));
            rightContainer.transform.SetParent(arHudPanel.transform, false);
            RectTransform rightRT = rightContainer.GetComponent<RectTransform>();
            rightRT.anchorMin = new Vector2(0.715f, 0.025f);
            rightRT.anchorMax = new Vector2(0.985f, 0.895f);
            rightRT.offsetMin = Vector2.zero;
            rightRT.offsetMax = Vector2.zero;

            GameObject emptyPrompt = CreateSlicedPanel("MenuEmptyPromptPanel", rightContainer.transform, glassCard, ColGlassPanel);
            StretchFull(emptyPrompt.GetComponent<RectTransform>());
            Text epTxt = CreateText("EmptyPromptText", emptyPrompt.transform, uiFont,
                "BELUM ADA MENU DIPILIH\n\nKlik salah satu hidangan di panel kiri untuk melihat tampilan 3D, kalori, alergen, dan memesan.",
                18, FontStyle.Normal, TextAnchor.MiddleCenter, ColTextSecondary, false);
            StretchFull(epTxt.rectTransform, 28, 28, 28, 28);

            GameObject menuInfoCard = CreateSlicedPanel("MenuInfoPanel", rightContainer.transform, glassCard, ColGlassPanel);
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
            mcHeader.AddComponent<LayoutElement>().preferredHeight = 32f;
            HorizontalLayoutGroup mchHLG = mcHeader.GetComponent<HorizontalLayoutGroup>();
            mchHLG.spacing = 6f;
            mchHLG.childControlWidth = true;
            mchHLG.childControlHeight = true;
            mchHLG.childForceExpandWidth = false;

            GameObject catPill = CreateSlicedPanel("CategoryPill", mcHeader.transform, pillSprite, new Color(0.18f, 0.52f, 0.85f, 0.30f));
            catPill.AddComponent<LayoutElement>().preferredWidth = 155f;
            Text catBadgeTxt = CreateText("MenuCategoryBadgeText", catPill.transform, uiFont, "MAIN COURSE", 13, FontStyle.Bold, TextAnchor.MiddleCenter, ColTextPrimary, false);
            StretchFull(catBadgeTxt.rectTransform, 8, 8, 2, 2);

            GameObject codePill = CreateSlicedPanel("CodePill", mcHeader.transform, pillSprite, ColSurfaceInner);
            codePill.AddComponent<LayoutElement>().preferredWidth = 78f;
            Text codeBadgeTxt = CreateText("MenuCodeBadgeText", codePill.transform, uiFont, "MKR-01", 13, FontStyle.Bold, TextAnchor.MiddleCenter, ColTextGold, false);
            StretchFull(codeBadgeTxt.rectTransform, 4, 4, 2, 2);

            CreateSpacer(mcHeader.transform, 0f, true);
            Button closeMenuBtn = CreateStyledButton("CloseMenuCardButton", mcHeader.transform, pillSprite, uiFont, "X", 15, ColBtnNeutral, ColTextPrimary);
            closeMenuBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 36f;

            // Title & Price
            Text menuTitleTxt = CreateText("MenuTitleText", menuInfoCard.transform, uiFont, "Nama Menu", 24, FontStyle.Bold, TextAnchor.MiddleLeft, ColTextPrimary, true);
            var mtLE = menuTitleTxt.gameObject.AddComponent<LayoutElement>();
            mtLE.preferredHeight = 58f;
            mtLE.minHeight = 46f;

            Text menuPriceTxt = CreateText("MenuPriceText", menuInfoCard.transform, uiFont, "Rp 0", 24, FontStyle.Bold, TextAnchor.MiddleLeft, ColTextGold, true);
            menuPriceTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 32f;

            CreateDivider(menuInfoCard.transform, dividerSprite, 8f);

            // Description
            Text menuDescTxt = CreateText("MenuDescriptionText", menuInfoCard.transform, uiFont, "Deskripsi menu...", 16, FontStyle.Normal, TextAnchor.UpperLeft, ColTextSecondary, false);
            menuDescTxt.lineSpacing = 1.2f;
            var mdLE = menuDescTxt.gameObject.AddComponent<LayoutElement>();
            mdLE.preferredHeight = 76f;
            mdLE.flexibleHeight = 0.5f;

            // Nutrition Row
            GameObject nutriRow = new GameObject("NutriGridRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            nutriRow.transform.SetParent(menuInfoCard.transform, false);
            nutriRow.AddComponent<LayoutElement>().preferredHeight = 50f;
            HorizontalLayoutGroup nrHLG = nutriRow.GetComponent<HorizontalLayoutGroup>();
            nrHLG.spacing = 8f;
            nrHLG.childControlWidth = true;
            nrHLG.childControlHeight = true;
            nrHLG.childForceExpandWidth = true;

            GameObject calBox = CreateSlicedPanel("CaloriesBox", nutriRow.transform, btnSprite, ColSurfaceCard);
            Text calTxt = CreateText("MenuCaloriesText", calBox.transform, uiFont, "720 kcal", 15, FontStyle.Bold, TextAnchor.MiddleCenter, ColTextSuccess, false);
            StretchFull(calTxt.rectTransform, 8, 8, 4, 4);

            GameObject spcBox = CreateSlicedPanel("SpiceBox", nutriRow.transform, btnSprite, ColSurfaceCard);
            Text spcTxt = CreateText("MenuSpiceText", spcBox.transform, uiFont, "Tidak Pedas", 15, FontStyle.Bold, TextAnchor.MiddleCenter, ColTextGold, false);
            StretchFull(spcTxt.rectTransform, 8, 8, 4, 4);

            // Allergen Box
            GameObject allBox = CreateSlicedPanel("AllergenBox", menuInfoCard.transform, btnSprite, ColSurfaceCard);
            allBox.AddComponent<LayoutElement>().preferredHeight = 46f;
            Text allTxt = CreateText("MenuAllergenText", allBox.transform, uiFont, "Alergen: -", 14, FontStyle.Bold, TextAnchor.MiddleLeft, new Color(1f, 0.82f, 0.44f), false);
            StretchFull(allTxt.rectTransform, 12, 12, 4, 4);

            // Creator & Pending
            Text creatorTxt = CreateText("AssetCreatorText", menuInfoCard.transform, uiFont, "Kreator 3D: -", 13, FontStyle.Italic, TextAnchor.MiddleLeft, ColTextSecondary, false);
            creatorTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 22f;

            Text pendingTxt = CreateText("ModelStatusNoticeText", menuInfoCard.transform, uiFont, "", 13, FontStyle.Bold, TextAnchor.MiddleLeft, new Color(1f, 0.56f, 0.45f), false);
            pendingTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 32f;

            GameObject flexSp = new GameObject("FlexSpacer", typeof(RectTransform), typeof(LayoutElement));
            flexSp.transform.SetParent(menuInfoCard.transform, false);
            flexSp.GetComponent<LayoutElement>().flexibleHeight = 1f;

            CreateDivider(menuInfoCard.transform, dividerSprite, 8f);

            // Qty + Line Total
            GameObject qtyRow = new GameObject("QtyRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            qtyRow.transform.SetParent(menuInfoCard.transform, false);
            qtyRow.AddComponent<LayoutElement>().preferredHeight = 44f;
            HorizontalLayoutGroup qrHLG = qtyRow.GetComponent<HorizontalLayoutGroup>();
            qrHLG.spacing = 6f;
            qrHLG.childAlignment = TextAnchor.MiddleLeft;
            qrHLG.childControlWidth = true;
            qrHLG.childControlHeight = true;
            qrHLG.childForceExpandWidth = false;

            Button qtyMinusBtn = CreateStyledButton("QtyMinusButton", qtyRow.transform, btnSprite, uiFont, "-", 22, ColBtnNeutral, ColTextPrimary);
            qtyMinusBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 44f;
            GameObject qtyBox = CreateSlicedPanel("QtyBox", qtyRow.transform, btnSprite, ColSurfaceCard);
            qtyBox.AddComponent<LayoutElement>().preferredWidth = 48f;
            Text selectedQtyTxt = CreateText("SelectedQtyText", qtyBox.transform, uiFont, "1", 18, FontStyle.Bold, TextAnchor.MiddleCenter, ColTextPrimary, false);
            StretchFull(selectedQtyTxt.rectTransform);
            Button qtyPlusBtn = CreateStyledButton("QtyPlusButton", qtyRow.transform, btnSprite, uiFont, "+", 22, ColBtnNeutral, ColTextPrimary);
            qtyPlusBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 44f;

            Text orderLinePrevTxt = CreateText("OrderLinePreviewText", qtyRow.transform, uiFont, "Subtotal: Rp 0", 15, FontStyle.Bold, TextAnchor.MiddleRight, ColTextGold, true);
            orderLinePrevTxt.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            Button addCartBtn = CreateStyledButton("AddToCartButton", menuInfoCard.transform, btnSprite, uiFont, "+ TAMBAH KE PESANAN", 18, ColAccentEmerald, ColTextPrimary);
            addCartBtn.gameObject.AddComponent<LayoutElement>().preferredHeight = 52f;

            // ----- TOAST BANNER -----
            GameObject toastObj = CreateSlicedPanel("ToastBanner", arHudPanel.transform, pillSprite, ColAccentEmerald);
            RectTransform toastRT = toastObj.GetComponent<RectTransform>();
            toastRT.anchorMin = new Vector2(0.5f, 1f);
            toastRT.anchorMax = new Vector2(0.5f, 1f);
            toastRT.pivot = new Vector2(0.5f, 1f);
            toastRT.anchoredPosition = new Vector2(0f, -84f);
            toastRT.sizeDelta = new Vector2(460f, 44f);
            Text toastMsgTxt = CreateText("ToastMessageText", toastObj.transform, uiFont, "", 16, FontStyle.Bold, TextAnchor.MiddleCenter, ColTextPrimary, true);
            StretchFull(toastMsgTxt.rectTransform, 16, 16, 4, 4);

            // =================================================================
            //  SCREEN 3: ORDER CART MODAL (Percentage Centered — Fits All Aspect Ratios)
            // =================================================================
            GameObject cartBackdrop = CreateImagePanel("CartDrawerPanel", canvasObj.transform, null, ColOverlayDim);
            StretchFull(cartBackdrop.GetComponent<RectTransform>());

            GameObject cartCard = CreateSlicedPanel("CartCard", cartBackdrop.transform, glassCard, ColGlassPanel);
            RectTransform cartCardRT = cartCard.GetComponent<RectTransform>();
            cartCardRT.anchorMin = new Vector2(0.16f, 0.08f);
            cartCardRT.anchorMax = new Vector2(0.84f, 0.92f);
            cartCardRT.offsetMin = Vector2.zero;
            cartCardRT.offsetMax = Vector2.zero;

            VerticalLayoutGroup cartVLG = cartCard.AddComponent<VerticalLayoutGroup>();
            cartVLG.padding = new RectOffset(30, 30, 26, 26);
            cartVLG.spacing = 12f;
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

            Text cartHdrTitle = CreateText("CartTitle", cartHdr.transform, uiFont, "RINGKASAN PESANAN", 24, FontStyle.Bold, TextAnchor.MiddleLeft, ColTextPrimary, true);
            cartHdrTitle.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            Button tblMinusBtn = CreateStyledButton("TableMinusBtn", cartHdr.transform, btnSprite, uiFont, "-", 20, ColBtnNeutral, ColTextPrimary);
            tblMinusBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 40f;
            GameObject tblBox = CreateSlicedPanel("TableNumBox", cartHdr.transform, pillSprite, ColSurfaceInner);
            tblBox.AddComponent<LayoutElement>().preferredWidth = 105f;
            Text tblNumTxt = CreateText("TableNumberText", tblBox.transform, uiFont, "Meja 04", 16, FontStyle.Bold, TextAnchor.MiddleCenter, ColTextGold, false);
            StretchFull(tblNumTxt.rectTransform);
            Button tblPlusBtn = CreateStyledButton("TablePlusBtn", cartHdr.transform, btnSprite, uiFont, "+", 20, ColBtnNeutral, ColTextPrimary);
            tblPlusBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 40f;

            CreateSpacer(cartHdr.transform, 6f);
            Button closeCartBtn = CreateStyledButton("CloseCartButton", cartHdr.transform, pillSprite, uiFont, "Tutup", 16, ColBtnNeutral, ColTextPrimary);
            closeCartBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 90f;

            GameObject scrollArea = CreateSlicedPanel("CartScrollArea", cartCard.transform, btnSprite, new Color(0.05f, 0.06f, 0.10f, 0.85f));
            scrollArea.AddComponent<LayoutElement>().flexibleHeight = 1f;
            ScrollRect scrollRect = scrollArea.AddComponent<ScrollRect>();
            scrollRect.horizontal = false;
            scrollRect.vertical = true;
            scrollRect.scrollSensitivity = 32f;

            GameObject viewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
            viewport.transform.SetParent(scrollArea.transform, false);
            StretchFull(viewport.GetComponent<RectTransform>(), 8, 8, 8, 8);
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
                "Keranjang pesanan masih kosong.\nPilih hidangan dari katalog dan tekan '+ TAMBAH KE PESANAN'.",
                18, FontStyle.Normal, TextAnchor.MiddleCenter, ColTextSecondary, false);
            StretchFull(emptyTxt.rectTransform, 24, 24, 24, 24);

            GameObject rowTemplate = CreateSlicedPanel("CartItemRowTemplate", itemsContainer.transform, btnSprite, ColSurfaceCard);
            rowTemplate.AddComponent<LayoutElement>().preferredHeight = 76f;
            HorizontalLayoutGroup rowHLG = rowTemplate.AddComponent<HorizontalLayoutGroup>();
            rowHLG.padding = new RectOffset(16, 14, 10, 10);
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

            CreateText("ItemNameText", leftCol.transform, uiFont, "Nama Menu", 18, FontStyle.Bold, TextAnchor.MiddleLeft, ColTextPrimary, true);
            CreateText("ItemUnitPriceText", leftCol.transform, uiFont, "Rp 0 / porsi", 14, FontStyle.Normal, TextAnchor.MiddleLeft, ColTextSecondary, false);

            GameObject qtyCtrl = new GameObject("QtyControls", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            qtyCtrl.transform.SetParent(rowTemplate.transform, false);
            qtyCtrl.GetComponent<LayoutElement>().preferredWidth = 124f;
            HorizontalLayoutGroup qcHLG = qtyCtrl.GetComponent<HorizontalLayoutGroup>();
            qcHLG.spacing = 4f;
            qcHLG.childControlWidth = true;
            qcHLG.childControlHeight = true;
            qcHLG.childForceExpandWidth = false;

            Button rowMinusBtn = CreateStyledButton("MinusBtn", qtyCtrl.transform, btnSprite, uiFont, "-", 20, ColBtnNeutral, ColTextPrimary);
            rowMinusBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 38f;
            Text rowQtyTxt = CreateText("QtyText", qtyCtrl.transform, uiFont, "1", 18, FontStyle.Bold, TextAnchor.MiddleCenter, ColTextPrimary, false);
            rowQtyTxt.gameObject.AddComponent<LayoutElement>().preferredWidth = 36f;
            Button rowPlusBtn = CreateStyledButton("PlusBtn", qtyCtrl.transform, btnSprite, uiFont, "+", 20, ColBtnNeutral, ColTextPrimary);
            rowPlusBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 38f;

            Text rowLineTotalTxt = CreateText("LineTotalText", rowTemplate.transform, uiFont, "Rp 0", 17, FontStyle.Bold, TextAnchor.MiddleRight, ColTextGold, true);
            rowLineTotalTxt.gameObject.AddComponent<LayoutElement>().preferredWidth = 135f;

            Button rowRemoveBtn = CreateStyledButton("RemoveBtn", rowTemplate.transform, btnSprite, uiFont, "Hapus", 14, ColBtnDanger, ColTextPrimary);
            rowRemoveBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 76f;

            GameObject billBox = CreateSlicedPanel("BillingSummaryBox", cartCard.transform, btnSprite, ColSurfaceCard);
            billBox.AddComponent<LayoutElement>().preferredHeight = 148f;
            VerticalLayoutGroup billVLG = billBox.AddComponent<VerticalLayoutGroup>();
            billVLG.padding = new RectOffset(20, 20, 12, 12);
            billVLG.spacing = 5f;
            billVLG.childControlWidth = true;
            billVLG.childControlHeight = true;
            billVLG.childForceExpandHeight = true;

            Text subTxt = CreateBillRow(billBox.transform, uiFont, "Subtotal Menu", 16, ColTextPrimary, ColTextPrimary);
            Text taxTxt = CreateBillRow(billBox.transform, uiFont, "Pajak Restoran (PB1 10%)", 15, ColTextSecondary, ColTextSecondary);
            Text svcTxt = CreateBillRow(billBox.transform, uiFont, "Biaya Layanan (5%)", 15, ColTextSecondary, ColTextSecondary);
            CreateDivider(billBox.transform, dividerSprite, 8f);
            Text grandTxt = CreateBillRow(billBox.transform, uiFont, "TOTAL BAYAR", 21, ColTextPrimary, ColTextGold, true);

            GameObject cartFooter = new GameObject("CartFooterRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            cartFooter.transform.SetParent(cartCard.transform, false);
            cartFooter.AddComponent<LayoutElement>().preferredHeight = 54f;
            HorizontalLayoutGroup cfHLG = cartFooter.GetComponent<HorizontalLayoutGroup>();
            cfHLG.spacing = 14f;
            cfHLG.childControlWidth = true;
            cfHLG.childControlHeight = true;
            cfHLG.childForceExpandWidth = true;

            Button continueBtn = CreateStyledButton("ContinueBrowseButton", cartFooter.transform, btnSprite, uiFont, "< Kembali Pilih Menu", 17, ColBtnNeutral, ColTextPrimary);
            Button checkoutBtn = CreateStyledButton("CheckoutButton", cartFooter.transform, btnSprite, uiFont, "KIRIM PESANAN SEKARANG", 18, ColAccentEmerald, ColTextPrimary);

            // =================================================================
            //  SCREEN 4: ORDER CONFIRMATION MODAL
            // =================================================================
            GameObject orderSuccessBackdrop = CreateImagePanel("OrderSuccessPanel", canvasObj.transform, null, ColOverlayDim);
            StretchFull(orderSuccessBackdrop.GetComponent<RectTransform>());

            GameObject orderCard = CreateSlicedPanel("OrderSuccessCard", orderSuccessBackdrop.transform, glassCard, ColGlassPanel);
            RectTransform ocRT = orderCard.GetComponent<RectTransform>();
            ocRT.anchorMin = new Vector2(0.24f, 0.14f);
            ocRT.anchorMax = new Vector2(0.76f, 0.86f);
            ocRT.offsetMin = Vector2.zero;
            ocRT.offsetMax = Vector2.zero;

            VerticalLayoutGroup ocVLG = orderCard.AddComponent<VerticalLayoutGroup>();
            ocVLG.padding = new RectOffset(34, 34, 28, 28);
            ocVLG.spacing = 14f;
            ocVLG.childAlignment = TextAnchor.UpperCenter;
            ocVLG.childControlWidth = true;
            ocVLG.childControlHeight = true;
            ocVLG.childForceExpandWidth = true;
            ocVLG.childForceExpandHeight = false;

            GameObject iconChkWrap = new GameObject("CheckWrap", typeof(RectTransform));
            iconChkWrap.transform.SetParent(orderCard.transform, false);
            iconChkWrap.AddComponent<LayoutElement>().preferredHeight = 56f;
            GameObject iconChk = CreateImagePanel("SuccessIcon", iconChkWrap.transform, iconCheck, ColTextSuccess);
            RectTransform chkRT = iconChk.GetComponent<RectTransform>();
            chkRT.anchorMin = new Vector2(0.5f, 0.5f);
            chkRT.anchorMax = new Vector2(0.5f, 0.5f);
            chkRT.sizeDelta = new Vector2(56f, 56f);

            Text osTitle = CreateText("OrderSuccessTitle", orderCard.transform, uiFont, "PESANAN BERHASIL DIKIRIM!", 25, FontStyle.Bold, TextAnchor.MiddleCenter, ColTextSuccess, true);
            osTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 36f;

            CreateDivider(orderCard.transform, dividerSprite, 8f);

            GameObject receiptBox = CreateSlicedPanel("ReceiptBox", orderCard.transform, btnSprite, ColSurfaceCard);
            receiptBox.AddComponent<LayoutElement>().flexibleHeight = 1f;
            Text orderReceiptTxt = CreateText("OrderReceiptSummaryText", receiptBox.transform, uiFont, "", 16, FontStyle.Normal, TextAnchor.MiddleCenter, ColTextPrimary, false);
            StretchFull(orderReceiptTxt.rectTransform, 20, 20, 14, 14);

            Button finishOrderBtn = CreateStyledButton("FinishOrderButton", orderCard.transform, btnSprite, uiFont, "Selesai & Kembali ke Beranda", 18, ColAccentAmber, ColTextPrimary);
            finishOrderBtn.gameObject.AddComponent<LayoutElement>().preferredHeight = 52f;

            // =================================================================
            //  MODALS: PANDUAN & LISENSI 80/20
            // =================================================================
            GameObject guideBackdrop = CreateImagePanel("GuideModalPanel", canvasObj.transform, null, ColOverlayDim);
            StretchFull(guideBackdrop.GetComponent<RectTransform>());
            GameObject guideCard = CreateSlicedPanel("GuideCard", guideBackdrop.transform, glassCard, ColGlassPanel);
            RectTransform gcRT = guideCard.GetComponent<RectTransform>();
            gcRT.anchorMin = new Vector2(0.22f, 0.14f);
            gcRT.anchorMax = new Vector2(0.78f, 0.86f);
            gcRT.offsetMin = Vector2.zero;
            gcRT.offsetMax = Vector2.zero;

            VerticalLayoutGroup gcVLG = guideCard.AddComponent<VerticalLayoutGroup>();
            gcVLG.padding = new RectOffset(34, 34, 28, 28);
            gcVLG.spacing = 14f;
            gcVLG.childControlWidth = true;
            gcVLG.childControlHeight = true;
            gcVLG.childForceExpandWidth = true;
            gcVLG.childForceExpandHeight = false;

            Text gTitle = CreateText("GuideTitle", guideCard.transform, uiFont, "PANDUAN PENGGUNAAN AR MENU", 24, FontStyle.Bold, TextAnchor.MiddleCenter, ColTextGold, true);
            gTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 34f;
            CreateDivider(guideCard.transform, dividerSprite, 8f);

            Text gBody = CreateText("GuideBody", guideCard.transform, uiFont,
                "1. Pilih 'Buka Katalog Menu & 3D' di halaman utama untuk langsung melihat daftar hidangan.\n\n" +
                "2. Gunakan filter kategori (Main, Dessert, Minum) dan klik kartu menu untuk memunculkan model 3D di panggung meja.\n\n" +
                "3. Seret objek 3D ke kiri/kanan untuk memutar 360°, gunakan Scroll atau Cubit layar untuk memperbesar skala.\n\n" +
                "4. Gunakan Tab 'Scan Kartu AR' (atau tombol angka 1–0 pada keyboard) untuk menguji simulasi 10 marker fisik (MKR-01 s/d MKR-10).\n\n" +
                "5. Atur porsi di panel kanan, tekan '+ Tambah ke Pesanan', pilih Nomor Meja di keranjang, lalu kirim pesanan.",
                16, FontStyle.Normal, TextAnchor.UpperLeft, ColTextPrimary, false);
            gBody.lineSpacing = 1.2f;
            gBody.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            Button closeGuideBtn = CreateStyledButton("CloseGuideButton", guideCard.transform, btnSprite, uiFont, "Saya Mengerti", 18, ColAccentBlue, ColTextPrimary);
            closeGuideBtn.gameObject.AddComponent<LayoutElement>().preferredHeight = 50f;

            GameObject creditsBackdrop = CreateImagePanel("CreditsModalPanel", canvasObj.transform, null, ColOverlayDim);
            StretchFull(creditsBackdrop.GetComponent<RectTransform>());
            GameObject creditsCard = CreateSlicedPanel("CreditsCard", creditsBackdrop.transform, glassCard, ColGlassPanel);
            RectTransform crtRT = creditsCard.GetComponent<RectTransform>();
            crtRT.anchorMin = new Vector2(0.20f, 0.12f);
            crtRT.anchorMax = new Vector2(0.80f, 0.88f);
            crtRT.offsetMin = Vector2.zero;
            crtRT.offsetMax = Vector2.zero;

            VerticalLayoutGroup crVLG = creditsCard.AddComponent<VerticalLayoutGroup>();
            crVLG.padding = new RectOffset(34, 34, 28, 28);
            crVLG.spacing = 14f;
            crVLG.childControlWidth = true;
            crVLG.childControlHeight = true;
            crVLG.childForceExpandWidth = true;
            crVLG.childForceExpandHeight = false;

            Text cTitle = CreateText("CreditsTitle", creditsCard.transform, uiFont, "INFO TIM & KEPATUHAN LISENSI (80/20)", 23, FontStyle.Bold, TextAnchor.MiddleCenter, ColTextGold, true);
            cTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 34f;
            CreateDivider(creditsCard.transform, dividerSprite, 8f);

            Text auditTxt = CreateText("ComplianceAuditText", creditsCard.transform, uiFont, "", 16, FontStyle.Normal, TextAnchor.UpperLeft, ColTextPrimary, false);
            auditTxt.lineSpacing = 1.22f;
            auditTxt.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            Button closeCreditsBtn = CreateStyledButton("CloseCreditsButton", creditsCard.transform, btnSprite, uiFont, "Tutup", 18, ColBtnNeutral, ColTextPrimary);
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

            Debug.Log($"[ARMenuSceneSetup] BUILD FINISHED. SaveScene={saved}. MainARScene v3.1 Crisp Responsive ready!");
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
            FontStyle style, TextAnchor align, Color color, bool addDropShadow)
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
            if (addDropShadow)
            {
                Shadow sh = go.AddComponent<Shadow>();
                sh.effectColor = new Color(0f, 0f, 0f, 0.55f);
                sh.effectDistance = new Vector2(1.2f, -1.2f);
            }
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
            Text txt = CreateText("Label", go.transform, font, label, fontSize, FontStyle.Bold, TextAnchor.MiddleCenter, textColor, true);
            StretchFull(txt.rectTransform, 8, 8, 4, 4);
            return go.GetComponent<Button>();
        }

        private static void CreateFeatureRow(Transform parent, Sprite outlineSprite, Sprite iconSprite, Font font,
            Color accentColor, string title, string desc)
        {
            GameObject row = CreateSlicedPanel("FeatureRow", parent, outlineSprite, new Color(0.14f, 0.17f, 0.25f, 0.78f));
            var le = row.AddComponent<LayoutElement>();
            le.preferredHeight = 72f;
            le.minHeight = 62f;

            GameObject iconBg = CreateSlicedPanel("IconBg", row.transform, outlineSprite, new Color(accentColor.r, accentColor.g, accentColor.b, 0.25f));
            RectTransform ibRT = iconBg.GetComponent<RectTransform>();
            ibRT.anchorMin = new Vector2(0f, 0.5f);
            ibRT.anchorMax = new Vector2(0f, 0.5f);
            ibRT.pivot = new Vector2(0f, 0.5f);
            ibRT.anchoredPosition = new Vector2(14f, 0f);
            ibRT.sizeDelta = new Vector2(44f, 44f);

            GameObject ic = CreateImagePanel("Icon", iconBg.transform, iconSprite, accentColor);
            StretchFull(ic.GetComponent<RectTransform>(), 9, 9, 9, 9);

            Text tTxt = CreateText("Title", row.transform, font, title, 18, FontStyle.Bold, TextAnchor.MiddleLeft, ColTextPrimary, true);
            RectTransform ttRT = tTxt.rectTransform;
            ttRT.anchorMin = new Vector2(0f, 1f);
            ttRT.anchorMax = new Vector2(1f, 1f);
            ttRT.offsetMin = new Vector2(72f, -34f);
            ttRT.offsetMax = new Vector2(-12f, -6f);

            Text dTxt = CreateText("Desc", row.transform, font, desc, 15, FontStyle.Normal, TextAnchor.MiddleLeft, ColTextSecondary, false);
            RectTransform dtRT = dTxt.rectTransform;
            dtRT.anchorMin = new Vector2(0f, 0f);
            dtRT.anchorMax = new Vector2(1f, 0f);
            dtRT.offsetMin = new Vector2(72f, 6f);
            dtRT.offsetMax = new Vector2(-12f, 32f);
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
            Text lbl = CreateText("Label", row.transform, font, label, fontSize, style, TextAnchor.MiddleLeft, labelColor, isBold);
            lbl.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            Text val = CreateText("Value", row.transform, font, "Rp 0", fontSize, FontStyle.Bold, TextAnchor.MiddleRight, valueColor, isBold);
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
            dRT.anchorMin = new Vector2(0.02f, 0.5f);
            dRT.anchorMax = new Vector2(0.98f, 0.5f);
            dRT.sizeDelta = new Vector2(0f, 2f);
            Image dImg = divImg.GetComponent<Image>();
            dImg.color = new Color(1f, 1f, 1f, 0.22f);
            if (dividerSprite != null) dImg.sprite = dividerSprite;
        }
    }
}
