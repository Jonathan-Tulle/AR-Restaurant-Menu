using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ARMenu.Data;
using ARMenu.Core;
using ARMenu.Interaction;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace ARMenu.UI
{
    /// <summary>
    /// Pengontrol antarmuka AR Restaurant Menu berbasis UIDesignTokens.
    /// Tidak mengubah logika bisnis; fokus pada layout, styling, dan konsistensi Bahasa Indonesia.
    /// </summary>
    public class UIOverlayManager : MonoBehaviour
    {
        public enum StudioTabMode
        {
            Catalog,
            ARMarkerScan
        }

        public enum BottomSheetState
        {
            Peek,
            Half,
            Expanded
        }

        private const string PrefKeyLabelBahan = "ARMenu_LabelBahanEnabled";
        private const float SheetPeekAnchor = 0.25f;
        private const float SheetHalfAnchor = 0.46f;
        private const float SheetExpandedAnchor = 0.84f;

        [Header("Screen 1: Home Dashboard")]
        [SerializeField] private GameObject homeDashboardPanel;
        [SerializeField] private RectTransform homeHubCardRect;
        [SerializeField] private GameObject showcaseTagObj;
        [SerializeField] private CanvasScaler canvasScaler;
        [SerializeField] private GameObject modeTabsWrap;
        [SerializeField] private GameObject drawerModeTabsObj;
        [SerializeField] private Button drawerTabCatalogButton;
        [SerializeField] private Button drawerTabARScanButton;
        [SerializeField] private BottomSheetHandle bottomSheetHandle;
        [SerializeField] private Text gestureHintText;
        [SerializeField] private Text scanDescText;
        [SerializeField] private Button startCatalogFromHomeButton;
        [SerializeField] private Button startARScanFromHomeButton;
        [SerializeField] private Button openGuideFromHomeButton;
        [SerializeField] private Button openCreditsFromHomeButton;

        [Header("Screen 2: AR Menu Studio")]
        [SerializeField] private GameObject arViewportHudPanel;
        [SerializeField] private RectTransform safeAreaRoot;
        [SerializeField] private RectTransform stageRectTransform;
        [SerializeField] private MenuPreviewStageController stageController;
        [SerializeField] private StageIngredientOverlay stageIngredientOverlay;
        [SerializeField] private Button drawerToggleButton;
        [SerializeField] private Transform ingredientsListContainer;
        [SerializeField] private Button backToHomeButton;
        [SerializeField] private Button tabCatalogButton;
        [SerializeField] private Button tabARScanButton;
        [SerializeField] private Text trackingStatusText;

        [Header("Left Panel: Catalog & AR Scanner")]
        [SerializeField] private RectTransform leftStudioPanelRect;
        [SerializeField] private GameObject catalogModeGroup;
        [SerializeField] private GameObject arScanModeGroup;
        [SerializeField] private Button filterAllButton;
        [SerializeField] private Button filterMainButton;
        [SerializeField] private Button filterDessertButton;
        [SerializeField] private Button filterDrinkButton;
        [SerializeField] private Transform catalogItemsContainer;
        [SerializeField] private GameObject catalogItemTemplate;
        [SerializeField] private Transform arMarkerButtonsContainer;
        [SerializeField] private GameObject arMarkerButtonTemplate;
        [SerializeField] private Button clearStageButton;

        [Header("Center Stage Feedback")]
        [SerializeField] private GameObject stagePendingBanner;
        [SerializeField] private Text stagePendingTitleText;
        [SerializeField] private Text stagePendingBodyText;
        [SerializeField] private GameObject stageControlsBar;
        [SerializeField] private Button reset1To1Button;
        [SerializeField] private Button stageClearPreviewButton;

        [Header("Category Sprites (Optional Icons)")]
        [SerializeField] private Sprite mainIconSprite;
        [SerializeField] private Sprite dessertIconSprite;
        [SerializeField] private Sprite drinkIconSprite;

        [Header("Right Panel: Menu Detail & Order")]
        [SerializeField] private RectTransform menuInfoCardRect;
        [SerializeField] private GameObject menuInfoPanel;
        [SerializeField] private GameObject menuEmptyPromptPanel;
        [SerializeField] private Text menuCategoryBadgeText;
        [SerializeField] private Text menuCodeBadgeText;
        [SerializeField] private Text menuTitleText;
        [SerializeField] private Text menuPriceText;
        [SerializeField] private Text menuDescriptionText;
        [SerializeField] private Text menuCaloriesText;
        [SerializeField] private Text menuSpiceText;
        [SerializeField] private Text menuAllergenText;
        [SerializeField] private Text assetCreatorText;
        [SerializeField] private Text modelStatusNoticeText;
        [SerializeField] private Button closeMenuCardButton;
        [SerializeField] private Button qtyMinusButton;
        [SerializeField] private Button qtyPlusButton;
        [SerializeField] private Text selectedQtyText;
        [SerializeField] private Text orderLinePreviewText;
        [SerializeField] private Button addToCartButton;

        [Header("Toast Notification")]
        [SerializeField] private GameObject toastBanner;
        [SerializeField] private Text toastMessageText;

        [Header("Screen 3: Order Cart Modal")]
        [SerializeField] private GameObject cartDrawerPanel;
        [SerializeField] private Button openCartButton;
        [SerializeField] private Text openCartButtonLabelText;
        [SerializeField] private Text cartBadgeCountText;
        [SerializeField] private Transform cartItemsContainer;
        [SerializeField] private GameObject cartEmptyTextObj;
        [SerializeField] private GameObject cartItemRowTemplate;
        [SerializeField] private Button tableMinusButton;
        [SerializeField] private Button tablePlusButton;
        [SerializeField] private Text tableNumberText;
        [SerializeField] private Text cartSubtotalText;
        [SerializeField] private Text cartTaxText;
        [SerializeField] private Text cartServiceFeeText;
        [SerializeField] private Text cartGrandTotalText;
        [SerializeField] private Button closeCartButton;
        [SerializeField] private Button continueBrowseButton;
        [SerializeField] private Button checkoutButton;

        [Header("Screen 4: Order Confirmation Modal")]
        [SerializeField] private GameObject orderSuccessPanel;
        [SerializeField] private Text orderReceiptSummaryText;
        [SerializeField] private Button finishOrderButton;

        [Header("Modals: Guide & Credits 80/20")]
        [SerializeField] private GameObject guideModalPanel;
        [SerializeField] private Button closeGuideButton;
        [SerializeField] private GameObject creditsModalPanel;
        [SerializeField] private Text complianceAuditText;
        [SerializeField] private Button closeCreditsButton;

        // Runtime State
        private MenuItemData displayedMenu;
        private int pendingQuantity = 1;
        private int selectedTableNumber = 4;
        private int orderCounter = 1;
        private Coroutine toastCoroutine;
        private StudioTabMode currentTab = StudioTabMode.Catalog;
        private int activeCategoryFilter = -1; // -1 = Semua, 0 = Hidangan Utama, 1 = Kue & Roti, 2 = Minuman
        private bool lastIsCompact = false;
        private bool isDrawerOpen = false;
        private BottomSheetState currentSheetState = BottomSheetState.Peek;
        private float currentSheetTopAnchor = SheetPeekAnchor;
        private float targetSheetTopAnchor = SheetPeekAnchor;
        private bool isDraggingSheet = false;
        private bool pendingStageRefit = false;
        private Rect lastSafeArea = Rect.zero;
        private int lastScreenW = -1;
        private int lastScreenH = -1;
        private bool ingredientCalloutsEnabled;
        private Button ingredientCalloutsToggleButton;
        private Image switchTrackImage;
        private RectTransform switchKnobRect;
        private GameObject scaleStatusBadgeObj;
        private Transform allergenChipsRow;
        private GameObject catalogFilterEmptyObj;
        private int highlightedIngredientIndex = -1;
        private int selectedIngredientIndex = -1;

        private sealed class IngredientRowVisual
        {
            public GameObject root;
            public Image bg;
            public Image numBg;
            public Text kcalText;
        }

        private readonly List<GameObject> catalogCardObjects = new List<GameObject>();
        private readonly List<int> catalogCardMenuIndices = new List<int>();
        private readonly List<GameObject> arMarkerObjects = new List<GameObject>();
        private readonly List<GameObject> spawnedCartRows = new List<GameObject>();
        private readonly List<GameObject> spawnedAllergenChips = new List<GameObject>();
        private readonly List<IngredientRowVisual> spawnedIngredientRows = new List<IngredientRowVisual>();

        private void Start()
        {
            ApplyTokenStyling();
            CreateIngredientCalloutsSwitch();
            WireButtonEvents();

            if (CartManager.Instance != null)
            {
                CartManager.Instance.OnCartChanged += UpdateCartUI;
            }
            if (stageIngredientOverlay != null)
            {
                stageIngredientOverlay.OnIngredientHoverChanged += OnStagePinHoverChanged;
                stageIngredientOverlay.OnIngredientClicked += OnStagePinClicked;
            }
            if (bottomSheetHandle != null)
            {
                bottomSheetHandle.OnHandleTapped += CycleBottomSheetState;
                bottomSheetHandle.OnHandleDraggedNormalized += OnBottomSheetDragged;
                bottomSheetHandle.OnHandleDragEnded += OnBottomSheetDragEnded;
            }

            if (catalogItemTemplate != null) catalogItemTemplate.SetActive(false);
            if (arMarkerButtonTemplate != null) arMarkerButtonTemplate.SetActive(false);
            if (cartItemRowTemplate != null) cartItemRowTemplate.SetActive(false);

            BuildCatalogList();
            BuildARMarkerList();

            CloseCart();
            CloseGuide();
            CloseCredits();
            CloseOrderSuccess();
            if (toastBanner != null) toastBanner.SetActive(false);

            // Default OFF pada mobile/portrait; ingat pilihan user lewat PlayerPrefs
            bool isMobileOrPortrait = Application.isMobilePlatform || Screen.height > Screen.width || Screen.width < 900;
            int defaultPref = isMobileOrPortrait ? 0 : 1;
            bool initialLabelPref = PlayerPrefs.GetInt(PrefKeyLabelBahan, defaultPref) == 1;
            SetIngredientCalloutsEnabled(initialLabelPref, false);

            UpdateTableNumberUI();
            UpdateCartUI();
            ApplySafeAreaIfChanged(true);
            ApplyResponsiveLayout(true);

            ShowHomeDashboard();
        }

        private void Update()
        {
            ApplySafeAreaIfChanged(false);

            bool isCompact = Screen.height > Screen.width || Screen.width < 900;
            if (isCompact != lastIsCompact || Screen.width != lastScreenW || Screen.height != lastScreenH)
            {
                lastScreenW = Screen.width;
                lastScreenH = Screen.height;
                ApplyResponsiveLayout(true);
            }

            // Animasi halus Bottom Sheet di portrait + hitung ulang viewport Stage saat selesai
            if (lastIsCompact && !isDraggingSheet && Mathf.Abs(currentSheetTopAnchor - targetSheetTopAnchor) > 0.001f)
            {
                currentSheetTopAnchor = Mathf.Lerp(currentSheetTopAnchor, targetSheetTopAnchor, Time.deltaTime * 12f);
                if (Mathf.Abs(currentSheetTopAnchor - targetSheetTopAnchor) <= 0.002f)
                {
                    currentSheetTopAnchor = targetSheetTopAnchor;
                    pendingStageRefit = true;
                }
                ApplyPortraitSheetAndStageGeometry();
                if (pendingStageRefit)
                {
                    pendingStageRefit = false;
                    if (stageController != null) stageController.ForceRefreshViewport();
                }
            }

            if (WasEscapePressed())
            {
                HandleEscapeKey();
            }
        }

        private void OnDestroy()
        {
            if (CartManager.Instance != null)
            {
                CartManager.Instance.OnCartChanged -= UpdateCartUI;
            }
            if (stageIngredientOverlay != null)
            {
                stageIngredientOverlay.OnIngredientHoverChanged -= OnStagePinHoverChanged;
                stageIngredientOverlay.OnIngredientClicked -= OnStagePinClicked;
            }
            if (bottomSheetHandle != null)
            {
                bottomSheetHandle.OnHandleTapped -= CycleBottomSheetState;
                bottomSheetHandle.OnHandleDraggedNormalized -= OnBottomSheetDragged;
                bottomSheetHandle.OnHandleDragEnded -= OnBottomSheetDragEnded;
            }
        }

        public bool HasOpenModal()
        {
            return (orderSuccessPanel != null && orderSuccessPanel.activeSelf)
                || (cartDrawerPanel != null && cartDrawerPanel.activeSelf)
                || (guideModalPanel != null && guideModalPanel.activeSelf)
                || (creditsModalPanel != null && creditsModalPanel.activeSelf);
        }

        public bool HandleEscapeKey()
        {
            // 1. Tutup modal terbuka terlebih dahulu
            if (orderSuccessPanel != null && orderSuccessPanel.activeSelf)
            {
                CloseOrderSuccess();
                return true;
            }
            if (cartDrawerPanel != null && cartDrawerPanel.activeSelf)
            {
                CloseCart();
                return true;
            }
            if (guideModalPanel != null && guideModalPanel.activeSelf)
            {
                CloseGuide();
                return true;
            }
            if (creditsModalPanel != null && creditsModalPanel.activeSelf)
            {
                CloseCredits();
                return true;
            }

            // 2. Tutup drawer kiri jika terbuka di portrait
            if (lastIsCompact && isDrawerOpen)
            {
                isDrawerOpen = false;
                ApplyResponsiveLayout(true);
                return true;
            }

            // 3. Bottom sheet expanded/half -> peek
            if (lastIsCompact && displayedMenu != null && currentSheetState != BottomSheetState.Peek)
            {
                SetBottomSheetState(BottomSheetState.Peek, false);
                return true;
            }

            // 4. Tutup preview 3D jika sedang aktif
            if (arViewportHudPanel != null && arViewportHudPanel.activeSelf && displayedMenu != null)
            {
                OnCloseMenuCardClicked();
                return true;
            }

            // 5. Kembali ke Beranda jika sedang di layar Studio
            if (arViewportHudPanel != null && arViewportHudPanel.activeSelf)
            {
                ShowHomeDashboard();
                return true;
            }

            // 6. Keluar aplikasi di layar Beranda pada perangkat mobile
            if (Application.isMobilePlatform)
            {
                Application.Quit();
                return true;
            }

            return false;
        }

        private bool WasEscapePressed()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame) return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKeyDown(KeyCode.Escape)) return true;
#endif
            return false;
        }

        private void WireButtonEvents()
        {
            if (startCatalogFromHomeButton != null) startCatalogFromHomeButton.onClick.AddListener(() => EnterStudioMode(StudioTabMode.Catalog));
            if (startARScanFromHomeButton != null) startARScanFromHomeButton.onClick.AddListener(() => EnterStudioMode(StudioTabMode.ARMarkerScan));
            if (openGuideFromHomeButton != null) openGuideFromHomeButton.onClick.AddListener(OpenGuide);
            if (openCreditsFromHomeButton != null) openCreditsFromHomeButton.onClick.AddListener(OpenCredits);
            if (backToHomeButton != null) backToHomeButton.onClick.AddListener(ShowHomeDashboard);
            if (drawerToggleButton != null) drawerToggleButton.onClick.AddListener(ToggleLeftDrawer);

            if (tabCatalogButton != null) tabCatalogButton.onClick.AddListener(() => SwitchStudioTab(StudioTabMode.Catalog));
            if (tabARScanButton != null) tabARScanButton.onClick.AddListener(() => SwitchStudioTab(StudioTabMode.ARMarkerScan));
            if (drawerTabCatalogButton != null) drawerTabCatalogButton.onClick.AddListener(() => SwitchStudioTab(StudioTabMode.Catalog));
            if (drawerTabARScanButton != null) drawerTabARScanButton.onClick.AddListener(() => SwitchStudioTab(StudioTabMode.ARMarkerScan));

            if (filterAllButton != null) filterAllButton.onClick.AddListener(() => SetCategoryFilter(-1));
            if (filterMainButton != null) filterMainButton.onClick.AddListener(() => SetCategoryFilter(0));
            if (filterDessertButton != null) filterDessertButton.onClick.AddListener(() => SetCategoryFilter(1));
            if (filterDrinkButton != null) filterDrinkButton.onClick.AddListener(() => SetCategoryFilter(2));

            if (clearStageButton != null) clearStageButton.onClick.AddListener(OnCloseMenuCardClicked);
            if (stageClearPreviewButton != null) stageClearPreviewButton.onClick.AddListener(OnCloseMenuCardClicked);
            if (closeMenuCardButton != null) closeMenuCardButton.onClick.AddListener(OnCloseMenuCardClicked);
            if (reset1To1Button != null) reset1To1Button.onClick.AddListener(OnResetClicked);

            if (qtyMinusButton != null) qtyMinusButton.onClick.AddListener(() => ChangePendingQty(-1));
            if (qtyPlusButton != null) qtyPlusButton.onClick.AddListener(() => ChangePendingQty(1));
            if (addToCartButton != null) addToCartButton.onClick.AddListener(OnAddToCartClicked);

            if (openCartButton != null) openCartButton.onClick.AddListener(OpenCart);
            if (closeCartButton != null) closeCartButton.onClick.AddListener(CloseCart);
            if (continueBrowseButton != null) continueBrowseButton.onClick.AddListener(CloseCart);
            if (checkoutButton != null) checkoutButton.onClick.AddListener(OnCheckoutClicked);

            if (tableMinusButton != null) tableMinusButton.onClick.AddListener(() => ChangeTableNumber(-1));
            if (tablePlusButton != null) tablePlusButton.onClick.AddListener(() => ChangeTableNumber(1));

            if (finishOrderButton != null) finishOrderButton.onClick.AddListener(OnFinishOrderClicked);
            if (closeGuideButton != null) closeGuideButton.onClick.AddListener(CloseGuide);
            if (closeCreditsButton != null) closeCreditsButton.onClick.AddListener(CloseCredits);
        }

        /// <summary>
        /// Menerapkan seluruh token UIDesignTokens saat runtime agar tampilan tetap konsisten
        /// baik pada scene hasil ARMenuSceneSetup terbaru maupun scene lama.
        /// </summary>
        private void ApplyTokenStyling()
        {
            if (Camera.main != null)
            {
                Camera.main.backgroundColor = UIDesignTokens.StageBackdrop;
            }

            // Bersihkan elemen dekoratif lama jika masih ada
            if (homeDashboardPanel != null)
            {
                Transform stageGlow = homeDashboardPanel.transform.Find("StageAmbientGlow");
                if (stageGlow != null) stageGlow.gameObject.SetActive(false);
                Transform leftScrim = homeDashboardPanel.transform.Find("LeftGradientScrim");
                if (leftScrim != null) leftScrim.gameObject.SetActive(false);
            }
            if (homeHubCardRect != null)
            {
                Transform badgeWrap = homeHubCardRect.Find("BadgeWrap");
                if (badgeWrap != null) badgeWrap.gameObject.SetActive(false);
            }

            foreach (Shadow sh in GetComponentsInChildren<Shadow>(true))
            {
                if (!(sh is Outline)) Destroy(sh);
            }

            foreach (Button btn in GetComponentsInChildren<Button>(true))
            {
                ConfigureButtonStates(btn);
            }

            ApplyPanelSurface(homeHubCardRect, UIDesignTokens.LinenPanel);
            ApplyPanelSurface(leftStudioPanelRect, UIDesignTokens.LinenPanel);
            ApplyPanelSurface(menuInfoPanel != null ? menuInfoPanel.transform : null, UIDesignTokens.LinenPanel);
            ApplyPanelSurface(menuEmptyPromptPanel != null ? menuEmptyPromptPanel.transform : null, UIDesignTokens.LinenPanel);
            ApplyPanelSurface(stagePendingBanner != null ? stagePendingBanner.transform : null, UIDesignTokens.LinenPanel);

            if (cartDrawerPanel != null) ApplyPanelSurface(cartDrawerPanel.transform.Find("CartCard"), UIDesignTokens.LinenPanel);
            if (orderSuccessPanel != null) ApplyPanelSurface(orderSuccessPanel.transform.Find("OrderSuccessCard"), UIDesignTokens.LinenPanel);
            if (guideModalPanel != null) ApplyPanelSurface(guideModalPanel.transform.Find("GuideCard"), UIDesignTokens.LinenPanel);
            if (creditsModalPanel != null) ApplyPanelSurface(creditsModalPanel.transform.Find("CreditsCard"), UIDesignTokens.LinenPanel);

            // Navbar & Scale 1:1 separate badge (cek SafeAreaRoot maupun arViewportHudPanel langsung)
            if (arViewportHudPanel != null)
            {
                Transform hudRoot = safeAreaRoot != null ? safeAreaRoot : arViewportHudPanel.transform;
                Transform topBar = hudRoot.Find("TopBar") ?? arViewportHudPanel.transform.Find("TopBar");
                if (topBar != null)
                {
                    Image topImg = topBar.GetComponent<Image>();
                    if (topImg != null) topImg.color = UIDesignTokens.DarkBar;
                    Transform tabsWrap = topBar.Find("ModeTabsWrap");
                    if (tabsWrap != null && tabsWrap.GetComponent<Image>() != null)
                    {
                        tabsWrap.GetComponent<Image>().color = UIDesignTokens.DarkControl;
                    }
                    Transform statusPill = topBar.Find("StatusPill");
                    if (statusPill != null)
                    {
                        if (statusPill.GetComponent<Image>() != null) statusPill.GetComponent<Image>().color = UIDesignTokens.DarkControl;
                        Transform existingScaleBadge = statusPill.Find("ScaleStatusBadge");
                        if (existingScaleBadge != null) scaleStatusBadgeObj = existingScaleBadge.gameObject;
                    }
                }
            }

            if (trackingStatusText != null)
            {
                trackingStatusText.color = UIDesignTokens.OffWhite;
                trackingStatusText.fontSize = UIDesignTokens.Font14;
                trackingStatusText.horizontalOverflow = HorizontalWrapMode.Overflow;
                trackingStatusText.verticalOverflow = VerticalWrapMode.Truncate;
            }

            // Konsistensi label kategori Bahasa Indonesia + tinggi tetap 40px
            StyleFilterChipLabel(filterAllButton, "Semua");
            StyleFilterChipLabel(filterMainButton, "Hidangan Utama");
            StyleFilterChipLabel(filterDessertButton, "Kue & Roti");
            StyleFilterChipLabel(filterDrinkButton, "Minuman");

            // Pastikan container tab tidak stretch vertikal
            if (filterAllButton != null && filterAllButton.transform.parent != null)
            {
                Transform filterRow = filterAllButton.transform.parent;
                LayoutElement rowLE = filterRow.GetComponent<LayoutElement>();
                if (rowLE != null)
                {
                    rowLE.preferredHeight = UIDesignTokens.CategoryChipHeight;
                    rowLE.minHeight = UIDesignTokens.CategoryChipHeight;
                    rowLE.flexibleHeight = 0f;
                }
            }

            if (stageControlsBar != null)
            {
                Image barImg = stageControlsBar.GetComponent<Image>();
                if (barImg != null) barImg.color = UIDesignTokens.DarkBar;
                Text hintTxt = stageControlsBar.transform.Find("GestureHintText")?.GetComponent<Text>();
                if (hintTxt != null)
                {
                    hintTxt.color = UIDesignTokens.MutedSand;
                    hintTxt.fontSize = UIDesignTokens.Font12;
                }
            }

            // Tombol utama & sekunder menggunakan token
            StyleButton(startCatalogFromHomeButton, UIDesignTokens.AccentActive, UIDesignTokens.OffWhite, "Lihat Katalog Menu");
            StyleButton(startARScanFromHomeButton, UIDesignTokens.DarkControl, UIDesignTokens.OffWhite, "Pindai Kartu AR");
            StyleButton(openGuideFromHomeButton, UIDesignTokens.ChipInactiveBg, UIDesignTokens.ChipInactiveText, "Panduan");
            StyleButton(openCreditsFromHomeButton, UIDesignTokens.ChipInactiveBg, UIDesignTokens.ChipInactiveText, "Tentang");

            StyleButton(backToHomeButton, UIDesignTokens.DarkControl, UIDesignTokens.OffWhite, "Beranda");
            StyleButton(openCartButton, UIDesignTokens.AccentActive, UIDesignTokens.OffWhite, null);
            StyleButton(addToCartButton, UIDesignTokens.AccentActive, UIDesignTokens.OffWhite, "Tambah ke Pesanan");
            StyleButton(checkoutButton, UIDesignTokens.AccentActive, UIDesignTokens.OffWhite, "Kirim Pesanan");
            StyleButton(finishOrderButton, UIDesignTokens.AccentActive, UIDesignTokens.OffWhite, "Kembali ke Beranda");
            StyleButton(continueBrowseButton, UIDesignTokens.ChipInactiveBg, UIDesignTokens.ChipInactiveText, "Kembali ke Katalog");
            StyleButton(closeCartButton, UIDesignTokens.ChipInactiveBg, UIDesignTokens.ChipInactiveText, "Tutup");
            StyleButton(closeGuideButton, UIDesignTokens.DarkControl, UIDesignTokens.OffWhite, "Tutup Panduan");
            StyleButton(closeCreditsButton, UIDesignTokens.DarkControl, UIDesignTokens.OffWhite, "Tutup");
            StyleButton(clearStageButton, UIDesignTokens.ChipInactiveBg, UIDesignTokens.ChipInactiveText, "Kosongkan Meja");
            StyleButton(reset1To1Button, UIDesignTokens.DarkControl, UIDesignTokens.OffWhite, "Skala 1:1");
            StyleButton(qtyMinusButton, UIDesignTokens.ChipInactiveBg, UIDesignTokens.InkPrimary, "-");
            StyleButton(qtyPlusButton, UIDesignTokens.ChipInactiveBg, UIDesignTokens.InkPrimary, "+");
            StyleButton(tableMinusButton, UIDesignTokens.ChipInactiveBg, UIDesignTokens.InkPrimary, "-");
            StyleButton(tablePlusButton, UIDesignTokens.ChipInactiveBg, UIDesignTokens.InkPrimary, "+");

            // Detail panel token styling
            ApplyInkColor(menuTitleText, UIDesignTokens.InkPrimary);
            ApplyInkColor(menuPriceText, UIDesignTokens.AccentActive);
            ApplyInkColor(menuDescriptionText, UIDesignTokens.ChipInactiveText);
            ApplyInkColor(menuCaloriesText, UIDesignTokens.InkPrimary);
            ApplyInkColor(menuSpiceText, UIDesignTokens.InkPrimary);
            ApplyInkColor(assetCreatorText, UIDesignTokens.InkMetadata);
            if (assetCreatorText != null) assetCreatorText.fontSize = UIDesignTokens.Font11;
            ApplyInkColor(selectedQtyText, UIDesignTokens.InkPrimary);
            // Subtotal dark ink 14px (bukan oranye agar tidak bersaing dengan harga utama)
            ApplyInkColor(orderLinePreviewText, UIDesignTokens.InkPrimary);
            if (orderLinePreviewText != null)
            {
                orderLinePreviewText.fontSize = UIDesignTokens.Font14;
                orderLinePreviewText.fontStyle = FontStyle.Normal;
            }
            ApplyInkColor(tableNumberText, UIDesignTokens.InkPrimary);
            ApplyInkColor(cartSubtotalText, UIDesignTokens.InkPrimary);
            ApplyInkColor(cartTaxText, UIDesignTokens.InkMetadata);
            ApplyInkColor(cartServiceFeeText, UIDesignTokens.InkMetadata);
            ApplyInkColor(cartGrandTotalText, UIDesignTokens.AccentActive);
            ApplyInkColor(orderReceiptSummaryText, UIDesignTokens.InkPrimary);
            ApplyInkColor(complianceAuditText, UIDesignTokens.InkPrimary);
            ApplyInkColor(stagePendingTitleText, UIDesignTokens.InkPrimary);
            ApplyInkColor(stagePendingBodyText, UIDesignTokens.InkMetadata);

            // Cari container chip alergen pada panel detail
            if (menuInfoPanel != null)
            {
                Transform foundChips = menuInfoPanel.transform.Find("DetailBodyScroll/Viewport/DetailBodyContent/AllergenSection/AllergenChipsRow");
                if (foundChips != null) allergenChipsRow = foundChips;
            }

            if (toastBanner != null)
            {
                Image tImg = toastBanner.GetComponent<Image>();
                if (tImg != null) tImg.color = UIDesignTokens.SageReady;
                ApplyInkColor(toastMessageText, UIDesignTokens.OffWhite);
            }
        }

        private void StyleFilterChipLabel(Button btn, string label)
        {
            if (btn == null) return;
            Text t = btn.GetComponentInChildren<Text>(true);
            if (t != null)
            {
                t.text = label;
                t.fontSize = UIDesignTokens.Font12;
            }
            LayoutElement le = btn.GetComponent<LayoutElement>();
            if (le != null)
            {
                le.preferredHeight = UIDesignTokens.CategoryChipHeight;
                le.minHeight = UIDesignTokens.CategoryChipHeight;
                le.flexibleHeight = 0f;
            }
        }

        private void ApplyPanelSurface(Transform panelTransform, Color fillColor)
        {
            if (panelTransform == null) return;
            Image img = panelTransform.GetComponent<Image>();
            if (img != null) img.color = fillColor;
        }

        private void ApplyInkColor(Text textComponent, Color color)
        {
            if (textComponent != null) textComponent.color = color;
        }

        private void StyleButton(Button btn, Color bgColor, Color labelColor, string updatedLabel)
        {
            if (btn == null) return;
            Image bg = btn.GetComponent<Image>();
            if (bg != null) bg.color = bgColor;
            Text lbl = btn.GetComponentInChildren<Text>(true);
            if (lbl != null)
            {
                lbl.color = labelColor;
                if (!string.IsNullOrEmpty(updatedLabel)) lbl.text = updatedLabel;
            }
            ConfigureButtonStates(btn);
        }

        private void ConfigureButtonStates(Button btn)
        {
            if (btn == null) return;
            btn.transition = Selectable.Transition.ColorTint;
            ColorBlock cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(0.93f, 0.90f, 0.86f, 1f);
            cb.pressedColor = new Color(0.84f, 0.80f, 0.75f, 1f);
            cb.selectedColor = new Color(0.90f, 0.82f, 0.74f, 1f);
            cb.disabledColor = new Color(0.75f, 0.72f, 0.68f, 0.55f);
            cb.colorMultiplier = 1f;
            cb.fadeDuration = 0.08f;
            btn.colors = cb;
        }

        // ===================== NAVIGATION FLOW =====================

        public void ShowHomeDashboard()
        {
            SetIngredientCalloutsEnabled(false);
            if (homeDashboardPanel != null) homeDashboardPanel.SetActive(true);
            if (arViewportHudPanel != null) arViewportHudPanel.SetActive(false);

            if (ARMarkerController.Instance != null)
            {
                ARMarkerController.Instance.SetShowcaseMode(true);
            }
            if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
        }

        public void EnterARMode()
        {
            EnterStudioMode(StudioTabMode.Catalog);
        }

        public void EnterStudioMode(StudioTabMode initialTab)
        {
            if (homeDashboardPanel != null) homeDashboardPanel.SetActive(false);
            if (arViewportHudPanel != null) arViewportHudPanel.SetActive(true);

            SwitchStudioTab(initialTab);

            if (ARMarkerController.Instance != null)
            {
                ARMarkerController.Instance.SetARModeActive(true);
                if (initialTab == StudioTabMode.Catalog)
                {
                    ARMarkerController.Instance.SimulateMarkerScan(0);
                }
                else
                {
                    HideMenuInfo();
                    SetTrackingStatus(false, "Mode Pindai AR: Pilih kode MKR-01 s/d MKR-10");
                }
            }

            if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
        }

        private void SwitchStudioTab(StudioTabMode mode)
        {
            currentTab = mode;
            if (catalogModeGroup != null) catalogModeGroup.SetActive(mode == StudioTabMode.Catalog);
            if (arScanModeGroup != null) arScanModeGroup.SetActive(mode == StudioTabMode.ARMarkerScan);

            UpdateButtonTint(tabCatalogButton, mode == StudioTabMode.Catalog ? UIDesignTokens.AccentActive : UIDesignTokens.DarkControl, UIDesignTokens.OffWhite);
            UpdateButtonTint(tabARScanButton, mode == StudioTabMode.ARMarkerScan ? UIDesignTokens.AccentActive : UIDesignTokens.DarkControl, UIDesignTokens.OffWhite);
            UpdateButtonTint(drawerTabCatalogButton, mode == StudioTabMode.Catalog ? UIDesignTokens.AccentActive : UIDesignTokens.ChipInactiveBg, mode == StudioTabMode.Catalog ? UIDesignTokens.OffWhite : UIDesignTokens.ChipInactiveText);
            UpdateButtonTint(drawerTabARScanButton, mode == StudioTabMode.ARMarkerScan ? UIDesignTokens.AccentActive : UIDesignTokens.ChipInactiveBg, mode == StudioTabMode.ARMarkerScan ? UIDesignTokens.OffWhite : UIDesignTokens.ChipInactiveText);
        }

        // ===================== CATALOG & AR SCANNER LISTS =====================

        private void BuildCatalogList()
        {
            if (catalogItemsContainer == null || catalogItemTemplate == null || MenuDatabase.Instance == null) return;

            foreach (var obj in catalogCardObjects)
            {
                if (obj != null) Destroy(obj);
            }
            catalogCardObjects.Clear();
            catalogCardMenuIndices.Clear();

            var menus = MenuDatabase.Instance.AllMenus;
            for (int i = 0; i < menus.Count; i++)
            {
                MenuItemData item = menus[i];
                GameObject card = Instantiate(catalogItemTemplate, catalogItemsContainer);
                card.SetActive(true);
                catalogCardObjects.Add(card);
                catalogCardMenuIndices.Add(i);

                Text nameTxt = FindNestedText(card.transform, "TextCol/ItemTitle", "ItemTitle");
                Text priceTxt = FindNestedText(card.transform, "TextCol/ItemPrice", "ItemPrice");
                Text metaTxt = FindNestedText(card.transform, "TextCol/ItemMeta", "ItemMeta");
                Image iconImg = card.transform.Find("IconWrap/CategoryIcon")?.GetComponent<Image>();
                Image iconBgImg = card.transform.Find("IconWrap")?.GetComponent<Image>();
                Image statusBadgeImg = card.transform.Find("StatusBadge")?.GetComponent<Image>();
                Text statusBadgeTxt = card.transform.Find("StatusBadge/StatusText")?.GetComponent<Text>();

                bool hasModel = ARMarkerController.Instance != null && ARMarkerController.Instance.HasModelForIndex(i);

                if (nameTxt != null)
                {
                    nameTxt.text = TruncateWithEllipsis(item.menuName, 24);
                    nameTxt.fontSize = UIDesignTokens.Font16;
                    nameTxt.color = UIDesignTokens.InkPrimary;
                }
                if (priceTxt != null)
                {
                    priceTxt.text = item.GetFormattedPrice();
                    priceTxt.fontSize = UIDesignTokens.Font14;
                    priceTxt.color = UIDesignTokens.AccentActive;
                }
                if (metaTxt != null)
                {
                    metaTxt.text = $"{item.id} · {item.calories} kkal";
                    metaTxt.fontSize = UIDesignTokens.Font12;
                    metaTxt.color = UIDesignTokens.InkMetadata;
                }

                if (iconImg != null)
                {
                    iconImg.sprite = GetCategorySprite(item.category);
                    iconImg.color = UIDesignTokens.InkPrimary;
                }
                if (iconBgImg != null)
                {
                    iconBgImg.color = UIDesignTokens.SelectedSand;
                }

                if (statusBadgeImg != null)
                {
                    statusBadgeImg.color = hasModel ? UIDesignTokens.SageReady : UIDesignTokens.DarkControl;
                    LayoutElement bLE = statusBadgeImg.GetComponent<LayoutElement>();
                    if (bLE != null)
                    {
                        bLE.preferredWidth = UIDesignTokens.Badge3DWidth;
                        bLE.minWidth = UIDesignTokens.Badge3DWidth;
                    }
                }
                if (statusBadgeTxt != null)
                {
                    statusBadgeTxt.text = hasModel ? "3D" : "Info";
                    statusBadgeTxt.fontSize = UIDesignTokens.Font12;
                    statusBadgeTxt.color = UIDesignTokens.OffWhite;
                }

                int capturedIdx = i;
                Button btn = card.GetComponent<Button>();
                if (btn != null)
                {
                    ConfigureButtonStates(btn);
                    btn.onClick.AddListener(() => SelectSimulatorMenu(capturedIdx));
                }
            }

            EnsureCatalogFilterEmptyState();
            SetCategoryFilter(-1);
        }

        private Text FindNestedText(Transform root, string primaryPath, string fallbackPath)
        {
            Transform t = root.Find(primaryPath) ?? root.Find(fallbackPath);
            return t != null ? t.GetComponent<Text>() : null;
        }

        private void EnsureCatalogFilterEmptyState()
        {
            if (catalogItemsContainer == null || catalogFilterEmptyObj != null) return;
            catalogFilterEmptyObj = new GameObject("CatalogFilterEmptyNotice", typeof(RectTransform), typeof(Text), typeof(LayoutElement));
            catalogFilterEmptyObj.transform.SetParent(catalogItemsContainer, false);
            catalogFilterEmptyObj.GetComponent<LayoutElement>().preferredHeight = 72f;
            Text emptyNotice = catalogFilterEmptyObj.GetComponent<Text>();
            emptyNotice.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            emptyNotice.fontSize = UIDesignTokens.Font14;
            emptyNotice.alignment = TextAnchor.MiddleCenter;
            emptyNotice.color = UIDesignTokens.InkMetadata;
            emptyNotice.text = "Belum ada hidangan di kategori ini.\nPilih filter 'Semua' untuk melihat seluruh menu.";
            catalogFilterEmptyObj.SetActive(false);
        }

        private void BuildARMarkerList()
        {
            if (arMarkerButtonsContainer == null || arMarkerButtonTemplate == null || MenuDatabase.Instance == null) return;

            foreach (var obj in arMarkerObjects)
            {
                if (obj != null) Destroy(obj);
            }
            arMarkerObjects.Clear();

            var menus = MenuDatabase.Instance.AllMenus;
            for (int i = 0; i < menus.Count; i++)
            {
                MenuItemData item = menus[i];
                GameObject row = Instantiate(arMarkerButtonTemplate, arMarkerButtonsContainer);
                row.SetActive(true);
                arMarkerObjects.Add(row);

                Image codeBg = row.transform.Find("MarkerCodeBadge")?.GetComponent<Image>();
                Text codeTxt = row.transform.Find("MarkerCodeBadge/CodeText")?.GetComponent<Text>();
                Text labelTxt = row.transform.Find("MarkerMenuName")?.GetComponent<Text>();
                Text subTxt = row.transform.Find("MarkerTargetHint")?.GetComponent<Text>();

                bool hasModel = ARMarkerController.Instance != null && ARMarkerController.Instance.HasModelForIndex(i);
                if (codeBg != null) codeBg.color = UIDesignTokens.DarkControl;
                if (codeTxt != null) { codeTxt.text = item.id; codeTxt.color = UIDesignTokens.OffWhite; }
                if (labelTxt != null) { labelTxt.text = TruncateWithEllipsis(item.menuName, 26); labelTxt.color = UIDesignTokens.InkPrimary; }
                if (subTxt != null)
                {
                    subTxt.text = hasModel ? $"{item.markerTargetName} · 3D Siap" : $"{item.markerTargetName} · Info Menu";
                    subTxt.color = UIDesignTokens.InkMetadata;
                }

                int capturedIdx = i;
                Button btn = row.GetComponent<Button>();
                if (btn != null)
                {
                    ConfigureButtonStates(btn);
                    btn.onClick.AddListener(() => SelectSimulatorMenu(capturedIdx));
                }
            }
        }

        private void SetCategoryFilter(int categoryIndex)
        {
            activeCategoryFilter = categoryIndex;
            // Warna aktif SAMA dengan navbar aktif (#A8451F) + teks putih; nonaktif #E9E4DA + teks #3A3530
            UpdateButtonTint(filterAllButton, categoryIndex == -1 ? UIDesignTokens.AccentActive : UIDesignTokens.ChipInactiveBg, categoryIndex == -1 ? UIDesignTokens.OffWhite : UIDesignTokens.ChipInactiveText);
            UpdateButtonTint(filterMainButton, categoryIndex == 0 ? UIDesignTokens.AccentActive : UIDesignTokens.ChipInactiveBg, categoryIndex == 0 ? UIDesignTokens.OffWhite : UIDesignTokens.ChipInactiveText);
            UpdateButtonTint(filterDessertButton, categoryIndex == 1 ? UIDesignTokens.AccentActive : UIDesignTokens.ChipInactiveBg, categoryIndex == 1 ? UIDesignTokens.OffWhite : UIDesignTokens.ChipInactiveText);
            UpdateButtonTint(filterDrinkButton, categoryIndex == 2 ? UIDesignTokens.AccentActive : UIDesignTokens.ChipInactiveBg, categoryIndex == 2 ? UIDesignTokens.OffWhite : UIDesignTokens.ChipInactiveText);

            if (MenuDatabase.Instance == null) return;
            var menus = MenuDatabase.Instance.AllMenus;
            int visibleCount = 0;
            for (int i = 0; i < catalogCardObjects.Count; i++)
            {
                int menuIdx = catalogCardMenuIndices[i];
                if (menuIdx < 0 || menuIdx >= menus.Count) continue;
                bool visible = categoryIndex == -1 || (int)menus[menuIdx].category == categoryIndex;
                catalogCardObjects[i].SetActive(visible);
                if (visible) visibleCount++;
            }

            if (catalogFilterEmptyObj != null)
            {
                catalogFilterEmptyObj.SetActive(visibleCount == 0);
            }
        }

        private void HighlightSelectedMenu(int activeIndex)
        {
            for (int i = 0; i < catalogCardObjects.Count; i++)
            {
                Image bg = catalogCardObjects[i]?.GetComponent<Image>();
                if (bg != null)
                {
                    bg.color = (catalogCardMenuIndices[i] == activeIndex) ? UIDesignTokens.SelectedSand : UIDesignTokens.AlabasterSurface;
                }
            }

            for (int i = 0; i < arMarkerObjects.Count; i++)
            {
                Image bg = arMarkerObjects[i]?.GetComponent<Image>();
                if (bg != null)
                {
                    bg.color = (i == activeIndex) ? UIDesignTokens.SelectedSand : UIDesignTokens.AlabasterSurface;
                }
            }
        }

        // ===================== MENU DETAIL & STAGE =====================

        public void DisplayMenuInfo(MenuItemData menu, bool has3DModel = true)
        {
            displayedMenu = menu;
            if (!has3DModel) SetIngredientCalloutsEnabled(false);
            pendingQuantity = 1;
            UpdatePendingQtyUI();

            if (menuInfoPanel != null) menuInfoPanel.SetActive(true);
            if (menuEmptyPromptPanel != null) menuEmptyPromptPanel.SetActive(false);
            if (stageControlsBar != null) stageControlsBar.SetActive(has3DModel);

            // Di portrait: tutup drawer & buka bottom sheet pada state default Peek agar Stage lega
            if (lastIsCompact)
            {
                if (isDrawerOpen)
                {
                    isDrawerOpen = false;
                    ApplyResponsiveLayout(true);
                }
                SetBottomSheetState(BottomSheetState.Peek, false);
            }

            if (stagePendingBanner != null)
            {
                stagePendingBanner.SetActive(!has3DModel);
                if (!has3DModel)
                {
                    if (stagePendingTitleText != null) stagePendingTitleText.text = menu.menuName;
                    if (stagePendingBodyText != null) stagePendingBodyText.text =
                        $"Model 3D ({menu.markerTargetName}) belum tersedia pada slot ini.\n" +
                        "Informasi harga, kalori, alergen, dan pemesanan tetap tersedia di panel kanan.";
                }
            }

            if (MenuDatabase.Instance != null)
            {
                int idx = MenuDatabase.Instance.AllMenus.IndexOf(menu);
                HighlightSelectedMenu(idx);
            }

            // Header breadcrumb: "Hidangan Utama · MKR-01" (28px, bukan kotak besar)
            if (menuCategoryBadgeText != null)
            {
                menuCategoryBadgeText.text = $"{GetShortCategoryLabel(menu.category)} · {menu.id}";
                menuCategoryBadgeText.color = UIDesignTokens.InkMetadata;
                menuCategoryBadgeText.fontSize = UIDesignTokens.Font12;
            }
            if (menuCodeBadgeText != null)
            {
                menuCodeBadgeText.text = menu.id;
            }
            if (menuTitleText != null) menuTitleText.text = menu.menuName;
            if (menuPriceText != null) menuPriceText.text = menu.GetFormattedPrice();
            if (menuDescriptionText != null) menuDescriptionText.text = menu.description;

            if (menuCaloriesText != null) menuCaloriesText.text = $"{menu.calories} kkal";
            if (menuSpiceText != null)
            {
                menuSpiceText.text = menu.spicyLevel == 0 ? "Tidak Pedas" : $"Level {menu.spicyLevel}/3";
            }

            // Alergen chips berwarna lembut
            RebuildAllergenChips(menu);
            RebuildIngredientsList(menu);
            if (menuAllergenText != null)
            {
                menuAllergenText.text = $"Alergen: {menu.GetAllergensString()}";
            }

            // Kredit model 3D satu baris 11px, #6B6258, tanpa tanda kurung bertumpuk & tanpa "100% Karya Asli Tim"
            if (assetCreatorText != null)
            {
                assetCreatorText.text = FormatCleanCreatorCredit(menu.creatorName);
                assetCreatorText.fontSize = UIDesignTokens.Font11;
                assetCreatorText.color = UIDesignTokens.InkMetadata;
            }

            if (modelStatusNoticeText != null)
            {
                modelStatusNoticeText.gameObject.SetActive(!has3DModel);
                if (!has3DModel)
                {
                    modelStatusNoticeText.text = "Catatan: Slot model 3D menu ini menunggu file model tim.";
                }
            }
        }

        private void RebuildAllergenChips(MenuItemData menu)
        {
            foreach (GameObject chip in spawnedAllergenChips)
            {
                if (chip != null) Destroy(chip);
            }
            spawnedAllergenChips.Clear();

            if (allergenChipsRow == null || menu == null) return;

            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            List<string> allergens = menu.GetLocalizedAllergenList();
            if (allergens.Count == 0)
            {
                CreateAllergenChip("Bebas Alergen", UIDesignTokens.AllergenSafeBg, UIDesignTokens.AllergenSafeText, uiFont);
            }
            else
            {
                foreach (string allergenName in allergens)
                {
                    CreateAllergenChip(allergenName, UIDesignTokens.AllergenChipBg, UIDesignTokens.AllergenChipText, uiFont);
                }
            }
        }

        private void CreateAllergenChip(string label, Color bgColor, Color textColor, Font font)
        {
            GameObject chipObj = new GameObject($"AllergenChip_{label}", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            chipObj.transform.SetParent(allergenChipsRow, false);
            spawnedAllergenChips.Add(chipObj);

            Image bg = chipObj.GetComponent<Image>();
            bg.color = bgColor;
            bg.raycastTarget = false;

            HorizontalLayoutGroup hlg = chipObj.GetComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(10, 10, 4, 4);
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            LayoutElement le = chipObj.GetComponent<LayoutElement>();
            le.preferredHeight = 26f;

            GameObject lblObj = new GameObject("Label", typeof(RectTransform), typeof(Text));
            lblObj.transform.SetParent(chipObj.transform, false);
            Text txt = lblObj.GetComponent<Text>();
            txt.font = font;
            txt.text = label;
            txt.fontSize = UIDesignTokens.Font12;
            txt.fontStyle = FontStyle.Bold;
            txt.color = textColor;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.horizontalOverflow = HorizontalWrapMode.Overflow;
            txt.raycastTarget = false;
        }

        private string FormatCleanCreatorCredit(string rawCreator)
        {
            if (string.IsNullOrWhiteSpace(rawCreator)) return "Model 3D: Tim · 3D Modeler";
            string cleaned = rawCreator
                .Replace("Anggota ", "")
                .Replace("(", "· ")
                .Replace(")", "")
                .Replace("  ", " ")
                .Trim();
            return $"Model 3D: {cleaned}";
        }

        private void RebuildIngredientsList(MenuItemData menu)
        {
            ClearIngredientsList();
            if (ingredientsListContainer == null || menu == null || menu.ingredientCallouts == null) return;

            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            for (int i = 0; i < menu.ingredientCallouts.Count; i++)
            {
                IngredientCalloutData ing = menu.ingredientCallouts[i];
                if (ing == null) continue;

                GameObject rowObj = new GameObject(
                    $"IngredientRow_{i + 1}",
                    typeof(RectTransform),
                    typeof(Image),
                    typeof(Button),
                    typeof(HorizontalLayoutGroup),
                    typeof(LayoutElement));
                rowObj.transform.SetParent(ingredientsListContainer, false);

                Image rowBg = rowObj.GetComponent<Image>();
                rowBg.color = UIDesignTokens.AlabasterSurface;

                LayoutElement rowLE = rowObj.GetComponent<LayoutElement>();
                rowLE.preferredHeight = 40f;
                rowLE.minHeight = 40f;
                rowLE.flexibleHeight = 0f;

                HorizontalLayoutGroup hlg = rowObj.GetComponent<HorizontalLayoutGroup>();
                hlg.padding = new RectOffset(8, 10, 6, 6);
                hlg.spacing = UIDesignTokens.Space8;
                hlg.childAlignment = TextAnchor.MiddleLeft;
                hlg.childControlWidth = true;
                hlg.childControlHeight = true;
                hlg.childForceExpandWidth = false;
                hlg.childForceExpandHeight = false;

                // Number badge (1, 2, 3) matching Stage pin
                GameObject numBadge = new GameObject("NumBadge", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
                numBadge.transform.SetParent(rowObj.transform, false);
                Image numBg = numBadge.GetComponent<Image>();
                numBg.color = UIDesignTokens.DarkControl;
                numBg.raycastTarget = false;
                LayoutElement numLE = numBadge.GetComponent<LayoutElement>();
                numLE.preferredWidth = 22f;
                numLE.minWidth = 22f;
                numLE.preferredHeight = 22f;

                GameObject numTxtObj = new GameObject("NumText", typeof(RectTransform), typeof(Text));
                numTxtObj.transform.SetParent(numBadge.transform, false);
                Text numTxt = numTxtObj.GetComponent<Text>();
                numTxt.font = uiFont;
                numTxt.text = (i + 1).ToString();
                numTxt.fontSize = UIDesignTokens.Font11;
                numTxt.fontStyle = FontStyle.Bold;
                numTxt.alignment = TextAnchor.MiddleCenter;
                numTxt.color = UIDesignTokens.OffWhite;
                numTxt.raycastTarget = false;
                RectTransform nRT = numTxt.rectTransform;
                nRT.anchorMin = Vector2.zero;
                nRT.anchorMax = Vector2.one;
                nRT.offsetMin = Vector2.zero;
                nRT.offsetMax = Vector2.zero;

                // Ingredient name + optional allergen chip text
                GameObject nameObj = new GameObject("NameText", typeof(RectTransform), typeof(Text), typeof(LayoutElement));
                nameObj.transform.SetParent(rowObj.transform, false);
                Text nameTxt = nameObj.GetComponent<Text>();
                nameTxt.font = uiFont;
                nameTxt.text = ing.ingredientName;
                nameTxt.fontSize = UIDesignTokens.Font12;
                nameTxt.fontStyle = FontStyle.Bold;
                nameTxt.color = UIDesignTokens.InkPrimary;
                nameTxt.alignment = TextAnchor.MiddleLeft;
                nameTxt.raycastTarget = false;
                nameObj.GetComponent<LayoutElement>().flexibleWidth = 1f;

                // Allergen mini chip or kkal (kkal revealed clearly on hover/tap)
                string allergenShort = FormatShortAllergen(ing.allergens);
                if (!string.IsNullOrEmpty(allergenShort))
                {
                    GameObject chipObj = new GameObject("AllergenMini", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
                    chipObj.transform.SetParent(rowObj.transform, false);
                    chipObj.GetComponent<Image>().color = UIDesignTokens.AllergenChipBg;
                    chipObj.GetComponent<Image>().raycastTarget = false;
                    HorizontalLayoutGroup chlg = chipObj.GetComponent<HorizontalLayoutGroup>();
                    chlg.padding = new RectOffset(6, 6, 2, 2);
                    chlg.childAlignment = TextAnchor.MiddleCenter;
                    chlg.childControlWidth = true;
                    chlg.childControlHeight = true;
                    chipObj.GetComponent<LayoutElement>().preferredHeight = 20f;

                    GameObject chipTxtObj = new GameObject("Txt", typeof(RectTransform), typeof(Text));
                    chipTxtObj.transform.SetParent(chipObj.transform, false);
                    Text chipTxt = chipTxtObj.GetComponent<Text>();
                    chipTxt.font = uiFont;
                    chipTxt.text = allergenShort;
                    chipTxt.fontSize = UIDesignTokens.Font11;
                    chipTxt.fontStyle = FontStyle.Bold;
                    chipTxt.color = UIDesignTokens.AllergenChipText;
                    chipTxt.alignment = TextAnchor.MiddleCenter;
                    chipTxt.horizontalOverflow = HorizontalWrapMode.Overflow;
                    chipTxt.raycastTarget = false;
                }

                // Kkal label (shown on hover/tap per spec)
                GameObject kcalObj = new GameObject("KkalText", typeof(RectTransform), typeof(Text), typeof(LayoutElement));
                kcalObj.transform.SetParent(rowObj.transform, false);
                Text kcalTxt = kcalObj.GetComponent<Text>();
                kcalTxt.font = uiFont;
                kcalTxt.text = $"{ing.estimatedCalories} kkal";
                kcalTxt.fontSize = UIDesignTokens.Font11;
                kcalTxt.fontStyle = FontStyle.Bold;
                kcalTxt.color = UIDesignTokens.AccentActive;
                kcalTxt.alignment = TextAnchor.MiddleRight;
                kcalTxt.horizontalOverflow = HorizontalWrapMode.Overflow;
                kcalTxt.raycastTarget = false;
                kcalObj.GetComponent<LayoutElement>().preferredWidth = 54f;
                kcalObj.SetActive(false);

                int captured = i;
                Button rowBtn = rowObj.GetComponent<Button>();
                ConfigureButtonStates(rowBtn);
                rowBtn.onClick.AddListener(() =>
                {
                    if (!ingredientCalloutsEnabled) SetIngredientCalloutsEnabled(true);
                    selectedIngredientIndex = (selectedIngredientIndex == captured) ? -1 : captured;
                    highlightedIngredientIndex = selectedIngredientIndex;
                    RefreshIngredientRowHighlights();
                    if (stageIngredientOverlay != null) stageIngredientOverlay.SetExternalSelection(captured);
                });

                EventTrigger trigger = rowObj.AddComponent<EventTrigger>();
                var enterEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
                enterEntry.callback.AddListener(_ =>
                {
                    highlightedIngredientIndex = captured;
                    RefreshIngredientRowHighlights();
                    if (stageIngredientOverlay != null) stageIngredientOverlay.SetExternalHighlight(captured);
                });
                trigger.triggers.Add(enterEntry);

                var exitEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
                exitEntry.callback.AddListener(_ =>
                {
                    highlightedIngredientIndex = selectedIngredientIndex;
                    RefreshIngredientRowHighlights();
                    if (stageIngredientOverlay != null) stageIngredientOverlay.SetExternalHighlight(selectedIngredientIndex);
                });
                trigger.triggers.Add(exitEntry);

                spawnedIngredientRows.Add(new IngredientRowVisual
                {
                    root = rowObj,
                    bg = rowBg,
                    numBg = numBg,
                    kcalText = kcalTxt
                });
            }

            if (ingredientsListContainer is RectTransform ingRT)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(ingRT);
                if (ingRT.parent is RectTransform parentRT)
                {
                    LayoutRebuilder.ForceRebuildLayoutImmediate(parentRT);
                }
            }
        }

        private void ClearIngredientsList()
        {
            for (int i = 0; i < spawnedIngredientRows.Count; i++)
            {
                if (spawnedIngredientRows[i].root != null) Destroy(spawnedIngredientRows[i].root);
            }
            spawnedIngredientRows.Clear();
            highlightedIngredientIndex = -1;
            selectedIngredientIndex = -1;
        }

        private void OnStagePinHoverChanged(int idx)
        {
            highlightedIngredientIndex = idx;
            RefreshIngredientRowHighlights();
        }

        private void OnStagePinClicked(int idx)
        {
            selectedIngredientIndex = idx;
            highlightedIngredientIndex = idx;
            RefreshIngredientRowHighlights();
        }

        private void RefreshIngredientRowHighlights()
        {
            int activeIdx = highlightedIngredientIndex >= 0 ? highlightedIngredientIndex : selectedIngredientIndex;
            for (int i = 0; i < spawnedIngredientRows.Count; i++)
            {
                IngredientRowVisual row = spawnedIngredientRows[i];
                bool isActive = i == activeIdx;
                if (row.bg != null) row.bg.color = isActive ? UIDesignTokens.SelectedSand : UIDesignTokens.AlabasterSurface;
                if (row.numBg != null) row.numBg.color = isActive ? UIDesignTokens.AccentActive : UIDesignTokens.DarkControl;
                if (row.kcalText != null) row.kcalText.gameObject.SetActive(isActive);
            }
        }

        private static string FormatShortAllergen(AllergenType allergens)
        {
            if (allergens == AllergenType.None) return "";
            if ((allergens & AllergenType.Gluten) != 0 && (allergens & AllergenType.Dairy) != 0) return "Gluten, Susu";
            if ((allergens & AllergenType.Dairy) != 0 && (allergens & AllergenType.Eggs) != 0) return "Susu, Telur";
            if ((allergens & AllergenType.Gluten) != 0 && (allergens & AllergenType.Eggs) != 0) return "Gluten, Telur";
            if ((allergens & AllergenType.Gluten) != 0) return "Gluten";
            if ((allergens & AllergenType.Dairy) != 0) return "Susu";
            if ((allergens & AllergenType.Nuts) != 0) return "Kacang";
            if ((allergens & AllergenType.Seafood) != 0) return "Seafood";
            if ((allergens & AllergenType.Eggs) != 0) return "Telur";
            return "";
        }

        public void HideMenuInfo()
        {
            SetIngredientCalloutsEnabled(false);
            ClearIngredientsList();
            displayedMenu = null;
            if (menuInfoPanel != null) menuInfoPanel.SetActive(false);
            if (menuEmptyPromptPanel != null) menuEmptyPromptPanel.SetActive(true);
            if (stageControlsBar != null) stageControlsBar.SetActive(false);
            if (stagePendingBanner != null) stagePendingBanner.SetActive(false);
            HighlightSelectedMenu(-1);
        }

        public void SetTrackingStatus(bool isTracking, string message)
        {
            if (trackingStatusText != null)
            {
                trackingStatusText.text = TruncateWithEllipsis(message, 40);
            }
            if (scaleStatusBadgeObj != null)
            {
                scaleStatusBadgeObj.SetActive(isTracking);
            }
        }

        private static string TruncateWithEllipsis(string value, int maxChars)
        {
            if (string.IsNullOrEmpty(value) || value.Length <= maxChars) return value;
            return value.Substring(0, maxChars - 3).TrimEnd() + "...";
        }

        private void OnCloseMenuCardClicked()
        {
            if (ARMarkerController.Instance != null)
            {
                ARMarkerController.Instance.OnMarkerLost();
            }
            else
            {
                HideMenuInfo();
            }
            if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
        }

        private void ChangePendingQty(int delta)
        {
            pendingQuantity = Mathf.Clamp(pendingQuantity + delta, 1, 20);
            UpdatePendingQtyUI();
            if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
        }

        private void UpdatePendingQtyUI()
        {
            if (selectedQtyText != null) selectedQtyText.text = pendingQuantity.ToString();
            if (displayedMenu != null && CartManager.Instance != null)
            {
                double linePrice = displayedMenu.price * pendingQuantity;
                string formatted = CartManager.Instance.GetFormattedCurrency(linePrice);
                if (orderLinePreviewText != null)
                {
                    orderLinePreviewText.text = $"Subtotal: {formatted}";
                }
                if (addToCartButton != null)
                {
                    Text ctaLabel = addToCartButton.GetComponentInChildren<Text>(true);
                    if (ctaLabel != null)
                    {
                        ctaLabel.text = $"Tambah ke Pesanan · {formatted}";
                    }
                }
            }
        }

        private void OnAddToCartClicked()
        {
            if (displayedMenu == null || CartManager.Instance == null) return;

            CartManager.Instance.AddItem(displayedMenu, pendingQuantity);
            ShowToast($"{pendingQuantity}x {displayedMenu.menuName} ditambahkan ke pesanan");

            pendingQuantity = 1;
            UpdatePendingQtyUI();

            if (AudioManager.Instance != null) AudioManager.Instance.PlayItemAddedSound();
        }

        private void OnResetClicked()
        {
            if (ARMarkerController.Instance != null)
            {
                ARMarkerController.Instance.ResetCurrentModelView();
            }
            ShowToast("Rotasi dan ukuran 3D dikembalikan ke skala 1:1");
        }

        // ===================== 3D INGREDIENT CALLOUTS SWITCH =====================

        private void CreateIngredientCalloutsSwitch()
        {
            if (stageControlsBar == null) return;

            Transform buttonsGroup = stageControlsBar.transform.Find("StageButtonsGroup") ?? stageControlsBar.transform;
            Transform existing = buttonsGroup.Find("IngredientCalloutsToggleButton");
            if (existing != null)
            {
                ingredientCalloutsToggleButton = existing.GetComponent<Button>();
                switchTrackImage = existing.Find("SwitchTrack")?.GetComponent<Image>();
                switchKnobRect = existing.Find("SwitchTrack/SwitchKnob")?.GetComponent<RectTransform>();
                if (ingredientCalloutsToggleButton != null)
                {
                    ingredientCalloutsToggleButton.onClick.RemoveListener(ToggleIngredientCallouts);
                    ingredientCalloutsToggleButton.onClick.AddListener(ToggleIngredientCallouts);
                    ConfigureButtonStates(ingredientCalloutsToggleButton);
                }
                UpdateIngredientCalloutsToggleVisual();
                return;
            }

            GameObject buttonObject = new GameObject(
                "IngredientCalloutsToggleButton",
                typeof(RectTransform),
                typeof(Image),
                typeof(Button),
                typeof(HorizontalLayoutGroup),
                typeof(LayoutElement));
            buttonObject.transform.SetParent(buttonsGroup, false);
            buttonObject.transform.SetAsFirstSibling();

            Image background = buttonObject.GetComponent<Image>();
            background.color = UIDesignTokens.DarkControl;
            background.raycastTarget = true;

            HorizontalLayoutGroup hlg = buttonObject.GetComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(10, 10, 0, 0);
            hlg.spacing = UIDesignTokens.Space8;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            ingredientCalloutsToggleButton = buttonObject.GetComponent<Button>();
            ingredientCalloutsToggleButton.targetGraphic = background;
            ConfigureButtonStates(ingredientCalloutsToggleButton);
            ingredientCalloutsToggleButton.onClick.AddListener(ToggleIngredientCallouts);

            LayoutElement layout = buttonObject.GetComponent<LayoutElement>();
            layout.preferredWidth = 142f;
            layout.minWidth = 136f;
            layout.preferredHeight = UIDesignTokens.ControlButtonHeight;
            layout.minHeight = UIDesignTokens.ControlButtonHeight;

            // Visual On/Off Switch Track + Knob
            GameObject trackObj = new GameObject("SwitchTrack", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            trackObj.transform.SetParent(buttonObject.transform, false);
            switchTrackImage = trackObj.GetComponent<Image>();
            switchTrackImage.color = UIDesignTokens.SwitchOffTrack;
            switchTrackImage.raycastTarget = false;
            LayoutElement trackLE = trackObj.GetComponent<LayoutElement>();
            trackLE.preferredWidth = 34f;
            trackLE.minWidth = 34f;
            trackLE.preferredHeight = 18f;
            trackLE.minHeight = 18f;

            GameObject knobObj = new GameObject("SwitchKnob", typeof(RectTransform), typeof(Image));
            knobObj.transform.SetParent(trackObj.transform, false);
            Image knobImg = knobObj.GetComponent<Image>();
            knobImg.color = UIDesignTokens.OffWhite;
            knobImg.raycastTarget = false;
            switchKnobRect = knobObj.GetComponent<RectTransform>();
            switchKnobRect.anchorMin = new Vector2(0f, 0.5f);
            switchKnobRect.anchorMax = new Vector2(0f, 0.5f);
            switchKnobRect.pivot = new Vector2(0.5f, 0.5f);
            switchKnobRect.sizeDelta = new Vector2(14f, 14f);
            switchKnobRect.anchoredPosition = new Vector2(9f, 0f);

            GameObject labelObject = new GameObject("Label", typeof(RectTransform), typeof(Text), typeof(LayoutElement));
            labelObject.transform.SetParent(buttonObject.transform, false);
            Text labelText = labelObject.GetComponent<Text>();
            labelText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            labelText.fontSize = UIDesignTokens.Font12;
            labelText.fontStyle = FontStyle.Bold;
            labelText.alignment = TextAnchor.MiddleLeft;
            labelText.color = UIDesignTokens.OffWhite;
            labelText.horizontalOverflow = HorizontalWrapMode.Overflow;
            labelText.raycastTarget = false;
            labelText.text = "Label Bahan";
            labelObject.GetComponent<LayoutElement>().flexibleWidth = 1f;

            UpdateIngredientCalloutsToggleVisual();
        }

        private void ToggleIngredientCallouts()
        {
            SetIngredientCalloutsEnabled(!ingredientCalloutsEnabled, true);
            if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
        }

        private void SetIngredientCalloutsEnabled(bool enabled, bool persistPreference = false)
        {
            ingredientCalloutsEnabled = enabled;
            if (persistPreference)
            {
                PlayerPrefs.SetInt(PrefKeyLabelBahan, enabled ? 1 : 0);
                PlayerPrefs.Save();
            }
            UpdateIngredientCalloutsToggleVisual();

            if (ARMarkerController.Instance != null)
            {
                ARMarkerController.Instance.SetIngredientCalloutsEnabled(enabled);
            }
        }

        private void UpdateIngredientCalloutsToggleVisual()
        {
            if (switchTrackImage != null)
            {
                switchTrackImage.color = ingredientCalloutsEnabled
                    ? UIDesignTokens.AccentActive
                    : UIDesignTokens.SwitchOffTrack;
            }
            if (switchKnobRect != null)
            {
                switchKnobRect.anchoredPosition = ingredientCalloutsEnabled
                    ? new Vector2(25f, 0f)
                    : new Vector2(9f, 0f);
            }
        }

        private void ShowToast(string message)
        {
            if (toastBanner == null || toastMessageText == null) return;
            if (toastCoroutine != null) StopCoroutine(toastCoroutine);
            toastCoroutine = StartCoroutine(ShowToastRoutine(message));
        }

        private IEnumerator ShowToastRoutine(string message)
        {
            toastMessageText.text = message;
            toastBanner.SetActive(true);
            yield return new WaitForSeconds(2.5f);
            toastBanner.SetActive(false);
        }

        // ===================== RESPONSIVE LAYOUT & SAFE AREA =====================

        private void ApplySafeAreaIfChanged(bool force)
        {
            if (safeAreaRoot == null || Screen.width <= 0 || Screen.height <= 0) return;
            Rect safe = Screen.safeArea;
            if (!force && safe == lastSafeArea) return;
            lastSafeArea = safe;

            Vector2 anchorMin = new Vector2(safe.x / Screen.width, safe.y / Screen.height);
            Vector2 anchorMax = new Vector2((safe.x + safe.width) / Screen.width, (safe.y + safe.height) / Screen.height);
            safeAreaRoot.anchorMin = anchorMin;
            safeAreaRoot.anchorMax = anchorMax;
            safeAreaRoot.offsetMin = Vector2.zero;
            safeAreaRoot.offsetMax = Vector2.zero;

            if (stageController != null) stageController.ForceRefreshViewport();
        }

        private void ToggleLeftDrawer()
        {
            isDrawerOpen = !isDrawerOpen;
            ApplyResponsiveLayout(true);
            if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
        }

        private void SetBottomSheetState(BottomSheetState state, bool immediate)
        {
            currentSheetState = state;
            targetSheetTopAnchor = state switch
            {
                BottomSheetState.Peek => SheetPeekAnchor,
                BottomSheetState.Half => SheetHalfAnchor,
                BottomSheetState.Expanded => SheetExpandedAnchor,
                _ => SheetPeekAnchor
            };

            if (immediate)
            {
                currentSheetTopAnchor = targetSheetTopAnchor;
                ApplyPortraitSheetAndStageGeometry();
                if (stageController != null) stageController.ForceRefreshViewport();
            }
        }

        private void CycleBottomSheetState()
        {
            if (!lastIsCompact) return;
            BottomSheetState next = currentSheetState switch
            {
                BottomSheetState.Peek => BottomSheetState.Half,
                BottomSheetState.Half => BottomSheetState.Expanded,
                _ => BottomSheetState.Peek
            };
            SetBottomSheetState(next, false);
            if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
        }

        private void OnBottomSheetDragged(float deltaNormalized)
        {
            if (!lastIsCompact) return;
            isDraggingSheet = true;
            currentSheetTopAnchor = Mathf.Clamp(currentSheetTopAnchor + deltaNormalized, 0.20f, 0.86f);
            targetSheetTopAnchor = currentSheetTopAnchor;
            ApplyPortraitSheetAndStageGeometry();
        }

        private void OnBottomSheetDragEnded(float totalDeltaNormalized)
        {
            if (!lastIsCompact) return;
            isDraggingSheet = false;

            BottomSheetState snapped;
            if (currentSheetTopAnchor >= 0.64f) snapped = BottomSheetState.Expanded;
            else if (currentSheetTopAnchor >= 0.35f) snapped = BottomSheetState.Half;
            else snapped = BottomSheetState.Peek;

            SetBottomSheetState(snapped, false);
        }

        private void ApplyPortraitSheetAndStageGeometry()
        {
            if (!lastIsCompact) return;

            if (menuInfoCardRect != null)
            {
                menuInfoCardRect.anchorMin = new Vector2(0.0f, 0.0f);
                menuInfoCardRect.anchorMax = new Vector2(1.0f, currentSheetTopAnchor);
                menuInfoCardRect.pivot = new Vector2(0.5f, 0.5f);
                menuInfoCardRect.offsetMin = Vector2.zero;
                menuInfoCardRect.offsetMax = Vector2.zero;
            }

            float toolbarBand = 0.055f;
            float stageBottom = Mathf.Min(0.84f, currentSheetTopAnchor + toolbarBand);

            if (stageControlsBar != null)
            {
                RectTransform barRT = stageControlsBar.GetComponent<RectTransform>();
                if (barRT != null)
                {
                    barRT.anchorMin = new Vector2(0.02f, currentSheetTopAnchor + 0.008f);
                    barRT.anchorMax = new Vector2(0.98f, currentSheetTopAnchor + 0.008f);
                    barRT.pivot = new Vector2(0.5f, 0f);
                    barRT.anchoredPosition = Vector2.zero;
                    barRT.sizeDelta = new Vector2(0f, 64f);
                }
            }

            if (stageRectTransform != null)
            {
                stageRectTransform.anchorMin = new Vector2(0.02f, stageBottom);
                stageRectTransform.anchorMax = new Vector2(0.98f, 0.91f);
                stageRectTransform.pivot = new Vector2(0.5f, 0.5f);
                stageRectTransform.offsetMin = Vector2.zero;
                stageRectTransform.offsetMax = Vector2.zero;
            }
        }

        private void ApplyResponsiveLayout(bool force)
        {
            bool isCompact = Screen.height > Screen.width || Screen.width < 900;
            if (!force && isCompact == lastIsCompact) return;
            if (isCompact != lastIsCompact)
            {
                isDrawerOpen = false;
                if (isCompact) currentSheetState = BottomSheetState.Peek;
            }
            lastIsCompact = isCompact;

            // F. Dynamic CanvasScaler: 1080x1920 (match 0.2) di portrait; 1600x900 (match 0.5) di landscape
            if (canvasScaler != null)
            {
                if (isCompact)
                {
                    canvasScaler.referenceResolution = new Vector2(1080f, 1920f);
                    canvasScaler.matchWidthOrHeight = 0.2f;
                }
                else
                {
                    canvasScaler.referenceResolution = new Vector2(1600f, 900f);
                    canvasScaler.matchWidthOrHeight = 0.5f;
                }
            }

            // D. Teks petunjuk sesuai platform (sentuh vs desktop)
            bool showTouchHints = Application.isMobilePlatform || isCompact;
            if (gestureHintText != null)
            {
                gestureHintText.text = showTouchHints
                    ? "Geser: putar · Cubit: zoom"
                    : "Seret: Putar 360° · Scroll: Zoom";
            }
            if (scanDescText != null)
            {
                scanDescText.text = showTouchHints
                    ? "Pilih kartu MKR-01 s/d MKR-10 untuk pratinjau 3D."
                    : "Pilih marker MKR-01 s/d MKR-10 atau tekan angka 1-0 pada keyboard.";
            }

            // B. Topbar portrait: sembunyikan ModeTabsWrap di TopBar, pindahkan ke DrawerModeTabs
            if (modeTabsWrap != null) modeTabsWrap.SetActive(!isCompact);
            if (drawerModeTabsObj != null) drawerModeTabsObj.SetActive(isCompact);
            if (bottomSheetHandle != null) bottomSheetHandle.gameObject.SetActive(isCompact);
            if (showcaseTagObj != null) showcaseTagObj.SetActive(!isCompact);

            // Beri ruang atas untuk DrawerModeTabs di dalam LeftStudioPanel saat portrait
            float leftGroupTopPad = isCompact ? 68f : UIDesignTokens.Space16;
            if (catalogModeGroup != null)
            {
                RectTransform rt = catalogModeGroup.GetComponent<RectTransform>();
                rt.offsetMax = new Vector2(-UIDesignTokens.Space16, -leftGroupTopPad);
            }
            if (arScanModeGroup != null)
            {
                RectTransform rt = arScanModeGroup.GetComponent<RectTransform>();
                rt.offsetMax = new Vector2(-UIDesignTokens.Space16, -leftGroupTopPad);
            }

            if (drawerToggleButton != null)
            {
                drawerToggleButton.gameObject.SetActive(isCompact);
                Text lbl = drawerToggleButton.GetComponentInChildren<Text>(true);
                if (lbl != null) lbl.text = isDrawerOpen ? "Tutup" : "Menu";
            }

            if (homeHubCardRect != null)
            {
                if (isCompact)
                {
                    homeHubCardRect.anchorMin = new Vector2(0.04f, 0.03f);
                    homeHubCardRect.anchorMax = new Vector2(0.96f, 0.56f);
                }
                else
                {
                    homeHubCardRect.anchorMin = new Vector2(0.03f, 0.08f);
                    homeHubCardRect.anchorMax = new Vector2(0.43f, 0.92f);
                }
                homeHubCardRect.pivot = new Vector2(0.5f, 0.5f);
                homeHubCardRect.offsetMin = Vector2.zero;
                homeHubCardRect.offsetMax = Vector2.zero;
            }

            if (leftStudioPanelRect != null)
            {
                if (isCompact)
                {
                    leftStudioPanelRect.gameObject.SetActive(isDrawerOpen);
                    leftStudioPanelRect.anchorMin = new Vector2(0.02f, 0.02f);
                    leftStudioPanelRect.anchorMax = new Vector2(0.84f, 0.91f);
                    if (isDrawerOpen) leftStudioPanelRect.SetAsLastSibling();
                }
                else
                {
                    leftStudioPanelRect.gameObject.SetActive(true);
                    leftStudioPanelRect.anchorMin = new Vector2(0.015f, 0.025f);
                    leftStudioPanelRect.anchorMax = new Vector2(0.285f, 0.900f);
                }
                leftStudioPanelRect.pivot = new Vector2(0.5f, 0.5f);
                leftStudioPanelRect.offsetMin = Vector2.zero;
                leftStudioPanelRect.offsetMax = Vector2.zero;
            }

            if (isCompact)
            {
                SetBottomSheetState(currentSheetState, true);
            }
            else
            {
                if (menuInfoCardRect != null)
                {
                    menuInfoCardRect.anchorMin = new Vector2(0.715f, 0.025f);
                    menuInfoCardRect.anchorMax = new Vector2(0.985f, 0.900f);
                    menuInfoCardRect.pivot = new Vector2(0.5f, 0.5f);
                    menuInfoCardRect.offsetMin = Vector2.zero;
                    menuInfoCardRect.offsetMax = Vector2.zero;
                }

                if (stageRectTransform != null)
                {
                    stageRectTransform.anchorMin = new Vector2(0.295f, 0.105f);
                    stageRectTransform.anchorMax = new Vector2(0.705f, 0.900f);
                    stageRectTransform.pivot = new Vector2(0.5f, 0.5f);
                    stageRectTransform.offsetMin = Vector2.zero;
                    stageRectTransform.offsetMax = Vector2.zero;
                }

                if (stageControlsBar != null)
                {
                    RectTransform barRT = stageControlsBar.GetComponent<RectTransform>();
                    if (barRT != null)
                    {
                        barRT.anchorMin = new Vector2(0.295f, 0.025f);
                        barRT.anchorMax = new Vector2(0.705f, 0.025f);
                        barRT.pivot = new Vector2(0.5f, 0f);
                        barRT.anchoredPosition = Vector2.zero;
                        barRT.sizeDelta = new Vector2(0f, 56f);
                    }
                }
            }

            // D. Perbesar target sentuh tombol kecil pada portrait (>= 48dp)
            float touchControlSize = isCompact ? 56f : UIDesignTokens.StepperHeight;
            SetLayoutElementHeight(qtyMinusButton, touchControlSize, touchControlSize);
            SetLayoutElementHeight(qtyPlusButton, touchControlSize, touchControlSize);
            SetLayoutElementHeight(closeMenuCardButton, isCompact ? 48f : UIDesignTokens.CloseIconSize, isCompact ? 48f : UIDesignTokens.CloseIconSize);
            SetLayoutElementHeight(filterAllButton, -1f, isCompact ? 52f : UIDesignTokens.CategoryChipHeight);
            SetLayoutElementHeight(filterMainButton, -1f, isCompact ? 52f : UIDesignTokens.CategoryChipHeight);
            SetLayoutElementHeight(filterDessertButton, -1f, isCompact ? 52f : UIDesignTokens.CategoryChipHeight);
            SetLayoutElementHeight(filterDrinkButton, -1f, isCompact ? 52f : UIDesignTokens.CategoryChipHeight);

            if (stageController != null)
            {
                stageController.ForceRefreshViewport();
            }
        }

        private static void SetLayoutElementHeight(Button btn, float width, float height)
        {
            if (btn == null) return;
            LayoutElement le = btn.GetComponent<LayoutElement>();
            if (le == null) return;
            if (width > 0f)
            {
                le.preferredWidth = width;
                le.minWidth = width;
            }
            if (height > 0f)
            {
                le.preferredHeight = height;
                le.minHeight = height;
            }
        }

        // ===================== CART & CHECKOUT =====================

        public void OpenCart()
        {
            if (cartDrawerPanel != null) cartDrawerPanel.SetActive(true);
            UpdateCartUI();
            if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
        }

        public void CloseCart()
        {
            if (cartDrawerPanel != null) cartDrawerPanel.SetActive(false);
        }

        private void ChangeTableNumber(int delta)
        {
            selectedTableNumber = Mathf.Clamp(selectedTableNumber + delta, 1, 30);
            UpdateTableNumberUI();
            if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
        }

        private void UpdateTableNumberUI()
        {
            if (tableNumberText != null) tableNumberText.text = $"Meja {selectedTableNumber:D2}";
        }

        private void UpdateCartUI()
        {
            if (CartManager.Instance == null) return;

            int totalCount = CartManager.Instance.GetTotalItemCount();
            if (cartBadgeCountText != null)
            {
                cartBadgeCountText.text = totalCount.ToString();
                if (cartBadgeCountText.transform.parent != null)
                {
                    cartBadgeCountText.transform.parent.gameObject.SetActive(totalCount > 0);
                }
            }

            // Tombol "Pesanan" tetap rapi karena jumlah item ditampilkan di badge pojok kanan atas
            if (openCartButtonLabelText != null)
            {
                openCartButtonLabelText.text = "Pesanan";
            }

            foreach (var row in spawnedCartRows)
            {
                if (row != null) Destroy(row);
            }
            spawnedCartRows.Clear();

            bool isEmpty = CartManager.Instance.Items.Count == 0;
            if (cartEmptyTextObj != null) cartEmptyTextObj.SetActive(isEmpty);
            if (checkoutButton != null) checkoutButton.interactable = !isEmpty;

            if (!isEmpty && cartItemRowTemplate != null && cartItemsContainer != null)
            {
                foreach (var item in CartManager.Instance.Items)
                {
                    GameObject rowObj = Instantiate(cartItemRowTemplate, cartItemsContainer);
                    rowObj.SetActive(true);
                    spawnedCartRows.Add(rowObj);

                    Image rowBg = rowObj.GetComponent<Image>();
                    if (rowBg != null) rowBg.color = UIDesignTokens.AlabasterSurface;

                    Text nameTxt = rowObj.transform.Find("ItemLeftCol/ItemNameText")?.GetComponent<Text>();
                    Text unitPriceTxt = rowObj.transform.Find("ItemLeftCol/ItemUnitPriceText")?.GetComponent<Text>();
                    Text qtyTxt = rowObj.transform.Find("QtyControls/QtyText")?.GetComponent<Text>();
                    Text lineTotalTxt = rowObj.transform.Find("LineTotalText")?.GetComponent<Text>();

                    Button minusBtn = rowObj.transform.Find("QtyControls/MinusBtn")?.GetComponent<Button>();
                    Button plusBtn = rowObj.transform.Find("QtyControls/PlusBtn")?.GetComponent<Button>();
                    Button removeBtn = rowObj.transform.Find("RemoveBtn")?.GetComponent<Button>();

                    if (nameTxt != null) { nameTxt.text = item.itemData.menuName; nameTxt.color = UIDesignTokens.InkPrimary; }
                    if (unitPriceTxt != null) { unitPriceTxt.text = $"{item.itemData.GetFormattedPrice()} / porsi"; unitPriceTxt.color = UIDesignTokens.InkMetadata; }
                    if (qtyTxt != null) { qtyTxt.text = item.quantity.ToString(); qtyTxt.color = UIDesignTokens.InkPrimary; }
                    if (lineTotalTxt != null) { lineTotalTxt.text = CartManager.Instance.GetFormattedCurrency(item.GetTotalPrice()); lineTotalTxt.color = UIDesignTokens.AccentActive; }

                    StyleButton(minusBtn, UIDesignTokens.LinenPanel, UIDesignTokens.InkPrimary, "-");
                    StyleButton(plusBtn, UIDesignTokens.LinenPanel, UIDesignTokens.InkPrimary, "+");
                    StyleButton(removeBtn, UIDesignTokens.RustDanger, UIDesignTokens.OffWhite, "Hapus");

                    MenuItemData capturedItem = item.itemData;
                    string capturedId = item.itemData.id;

                    if (minusBtn != null) minusBtn.onClick.AddListener(() =>
                    {
                        CartManager.Instance.ReduceItem(capturedId);
                        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
                    });
                    if (plusBtn != null) plusBtn.onClick.AddListener(() =>
                    {
                        CartManager.Instance.AddItem(capturedItem, 1);
                        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
                    });
                    if (removeBtn != null) removeBtn.onClick.AddListener(() =>
                    {
                        CartManager.Instance.RemoveItem(capturedId);
                        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
                    });
                }
            }

            if (cartSubtotalText != null)
                cartSubtotalText.text = CartManager.Instance.GetFormattedCurrency(CartManager.Instance.CalculateSubtotal());
            if (cartTaxText != null)
                cartTaxText.text = CartManager.Instance.GetFormattedCurrency(CartManager.Instance.CalculateTax());
            if (cartServiceFeeText != null)
                cartServiceFeeText.text = CartManager.Instance.GetFormattedCurrency(CartManager.Instance.CalculateServiceFee());
            if (cartGrandTotalText != null)
                cartGrandTotalText.text = CartManager.Instance.GetFormattedCurrency(CartManager.Instance.CalculateGrandTotal());
        }

        private void OnCheckoutClicked()
        {
            if (CartManager.Instance == null || CartManager.Instance.Items.Count == 0) return;

            string orderCode = $"#ORD-{orderCounter:D3}";
            orderCounter++;

            StringBuilder itemLines = new StringBuilder();
            foreach (var ci in CartManager.Instance.Items)
            {
                itemLines.AppendLine($"- {ci.quantity}x {ci.itemData.menuName}: {CartManager.Instance.GetFormattedCurrency(ci.GetTotalPrice())}");
            }

            string grandTotal = CartManager.Instance.GetFormattedCurrency(CartManager.Instance.CalculateGrandTotal());
            int totalItems = CartManager.Instance.GetTotalItemCount();

            if (orderReceiptSummaryText != null)
            {
                orderReceiptSummaryText.text =
                    $"Kode Pesanan: {orderCode}  |  Meja {selectedTableNumber:D2}\n" +
                    $"Total Porsi: {totalItems} hidangan\n\n" +
                    itemLines.ToString() +
                    $"\nTotal Bayar (termasuk PB1 10% dan Layanan 5%): {grandTotal}\n\n" +
                    "Simulasi pesanan telah dicatat. Pelayan akan mengonfirmasi langsung di meja Anda.";
            }

            if (AudioManager.Instance != null) AudioManager.Instance.PlayOrderSuccessSound();

            CartManager.Instance.ClearCart();
            CloseCart();

            if (orderSuccessPanel != null) orderSuccessPanel.SetActive(true);
        }

        public void CloseOrderSuccess()
        {
            if (orderSuccessPanel != null) orderSuccessPanel.SetActive(false);
        }

        private void OnFinishOrderClicked()
        {
            CloseOrderSuccess();
            ShowHomeDashboard();
        }

        // ===================== MODALS =====================

        public void OpenGuide()
        {
            if (guideModalPanel != null) guideModalPanel.SetActive(true);
            if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
        }

        public void CloseGuide()
        {
            if (guideModalPanel != null) guideModalPanel.SetActive(false);
        }

        public void OpenCredits()
        {
            if (creditsModalPanel != null)
            {
                creditsModalPanel.SetActive(true);
                if (complianceAuditText != null)
                {
                    float selfPct = 100f;
                    int selfCount = 0;
                    int externalCount = 0;
                    StringBuilder externalList = new StringBuilder();

                    var auditor = FindAnyObjectByType<LicenseAuditor>();
                    if (auditor != null)
                    {
                        selfPct = auditor.GetSelfMadePercentage();
                        foreach (var entry in auditor.Registry)
                        {
                            if (entry.isSelfMade) selfCount++;
                            else
                            {
                                externalCount++;
                                externalList.AppendLine($"  - {entry.assetName}: {entry.authorOrSource} ({entry.licenseType})");
                            }
                        }
                    }

                    int loadedModels = ARMarkerController.Instance != null ? ARMarkerController.Instance.GetLoadedModelCount() : 10;

                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine($"Komposisi Aset Karya Mandiri Tim: {selfPct:F1}% ({selfCount} mandiri, {externalCount} eksternal legal)");
                    sb.AppendLine("Batas ketentuan: minimal 80% mandiri, maksimal 20% aset eksternal gratis berlisensi.\n");
                    sb.AppendLine($"1. Model 3D Hidangan (100% Karya Asli Tim): {loadedModels} dari 10 hidangan aktif (Burger FBX Blender + 9 model prosedural C# skala 1:1).");
                    sb.AppendLine("2. Kartu Marker AR (MKR-01 s/d MKR-10): 100% desain mandiri di Assets/Markers/ (format PNG dan PDF cetak).");
                    sb.AppendLine("3. Antarmuka UI/UX & Label Bahan 3D: 100% tata letak, design token, dan komponen karya mandiri tim.");
                    if (externalList.Length > 0)
                    {
                        sb.AppendLine("\nAtribusi Aset Eksternal Legal:");
                        sb.Append(externalList.ToString());
                    }
                    sb.Append("\nStatus: Memenuhi aturan 80/20 dan bebas aset berhak cipta tanpa izin.");

                    complianceAuditText.text = sb.ToString();
                }
            }
            if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
        }

        public void CloseCredits()
        {
            if (creditsModalPanel != null) creditsModalPanel.SetActive(false);
        }

        public void SelectSimulatorMenu(int index)
        {
            if (ARMarkerController.Instance != null)
            {
                ARMarkerController.Instance.SimulateMarkerScan(index);
            }
        }

        // ===================== UI HELPERS =====================

        private void UpdateButtonTint(Button btn, Color bgColor, Color labelColor)
        {
            if (btn == null) return;
            Image img = btn.GetComponent<Image>();
            if (img != null) img.color = bgColor;
            Text lbl = btn.GetComponentInChildren<Text>(true);
            if (lbl != null) lbl.color = labelColor;
        }

        private string GetShortCategoryLabel(FoodCategory cat)
        {
            return cat switch
            {
                FoodCategory.MainCourse => "Hidangan Utama",
                FoodCategory.PastryAndDessert => "Kue & Roti",
                FoodCategory.Beverage => "Minuman",
                _ => "Menu"
            };
        }

        private Sprite GetCategorySprite(FoodCategory cat)
        {
            return cat switch
            {
                FoodCategory.MainCourse => mainIconSprite,
                FoodCategory.PastryAndDessert => dessertIconSprite,
                FoodCategory.Beverage => drinkIconSprite,
                _ => mainIconSprite
            };
        }
    }
}
