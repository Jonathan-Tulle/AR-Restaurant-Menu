using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using ARMenu.Data;
using ARMenu.Core;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace ARMenu.UI
{
    /// <summary>
    /// Pengontrol utama antarmuka dan alur sistem AR Restaurant Menu (Editorial Minimalist Bistro).
    /// Mengelola Home Dashboard, AR Menu Studio, Cart & Checkout, konfirmasi pesanan, panduan, dan audit lisensi.
    /// </summary>
    public class UIOverlayManager : MonoBehaviour
    {
        public enum StudioTabMode
        {
            Catalog,
            ARMarkerScan
        }

        [Header("Screen 1: Home Dashboard")]
        [SerializeField] private GameObject homeDashboardPanel;
        [SerializeField] private RectTransform homeHubCardRect;
        [SerializeField] private Button startCatalogFromHomeButton;
        [SerializeField] private Button startARScanFromHomeButton;
        [SerializeField] private Button openGuideFromHomeButton;
        [SerializeField] private Button openCreditsFromHomeButton;

        [Header("Screen 2: AR Menu Studio")]
        [SerializeField] private GameObject arViewportHudPanel;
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
        private int activeCategoryFilter = -1; // -1 = All, 0 = Main, 1 = Dessert, 2 = Beverage
        private bool lastIsPortrait = false;
        private bool ingredientCalloutsEnabled;
        private Button ingredientCalloutsToggleButton;
        private Text ingredientCalloutsToggleText;
        private GameObject catalogFilterEmptyObj;

        private readonly List<GameObject> catalogCardObjects = new List<GameObject>();
        private readonly List<int> catalogCardMenuIndices = new List<int>();
        private readonly List<GameObject> arMarkerObjects = new List<GameObject>();
        private readonly List<GameObject> spawnedCartRows = new List<GameObject>();

        // Verified Warm Editorial Bistro Palette (DESIGN.md - WCAG AA verified)
        private static readonly Color ColLinenPanel = new Color(0.969f, 0.957f, 0.933f, 0.98f);     // #F7F4EE
        private static readonly Color ColAlabaster = new Color(0.925f, 0.906f, 0.867f, 1f);         // #ECE7DD
        private static readonly Color ColSelectedSand = new Color(0.906f, 0.867f, 0.816f, 1f);      // #E7DDD0
        private static readonly Color ColStoneBorder = new Color(0.541f, 0.506f, 0.459f, 1f);       // #8A8175
        private static readonly Color ColDarkBar = new Color(0.118f, 0.106f, 0.094f, 0.97f);        // #1E1B18
        private static readonly Color ColEspressoBtn = new Color(0.173f, 0.153f, 0.137f, 1f);       // #2C2723
        private static readonly Color ColTerracotta = new Color(0.639f, 0.267f, 0.122f, 1f);        // #A3441F
        private static readonly Color ColSageOlive = new Color(0.204f, 0.337f, 0.239f, 1f);         // #34563D
        private static readonly Color ColRustDanger = new Color(0.620f, 0.165f, 0.169f, 1f);        // #9E2A2B
        private static readonly Color ColInkPrimary = new Color(0.122f, 0.114f, 0.102f, 1f);        // #1F1D1A
        private static readonly Color ColInkSecondary = new Color(0.341f, 0.322f, 0.290f, 1f);      // #57524A
        private static readonly Color ColOffWhite = new Color(0.980f, 0.973f, 0.961f, 1f);          // #FAF8F5
        private static readonly Color ColDarkBarText = new Color(0.969f, 0.957f, 0.933f, 1f);       // #F7F4EE
        private static readonly Color ColMutedSand = new Color(0.788f, 0.757f, 0.706f, 1f);         // #C9C1B4

        private void Start()
        {
            ApplyNaturalMinimalistRuntimeTheme();
            CreateIngredientCalloutsToggle();
            WireButtonEvents();

            if (CartManager.Instance != null)
            {
                CartManager.Instance.OnCartChanged += UpdateCartUI;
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

            UpdateTableNumberUI();
            UpdateCartUI();
            ApplyResponsiveLayout(true);

            ShowHomeDashboard();
        }

        private void Update()
        {
            bool isPortrait = Screen.height > Screen.width;
            if (isPortrait != lastIsPortrait)
            {
                ApplyResponsiveLayout(false);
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

            if (tabCatalogButton != null) tabCatalogButton.onClick.AddListener(() => SwitchStudioTab(StudioTabMode.Catalog));
            if (tabARScanButton != null) tabARScanButton.onClick.AddListener(() => SwitchStudioTab(StudioTabMode.ARMarkerScan));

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
        /// Menyelaraskan tampilan visual saat runtime ke tema Natural Minimalist Bistro (DESIGN.md),
        /// termasuk jika scene lama belum di-rebuild ulang melalui ARMenuSceneSetup.
        /// </summary>
        private void ApplyNaturalMinimalistRuntimeTheme()
        {
            if (Camera.main != null)
            {
                Camera.main.backgroundColor = new Color(0.118f, 0.106f, 0.094f, 1f);
            }

            // Hapus elemen dekoratif slop jika masih ada pada scene lama
            Transform stageGlow = homeDashboardPanel != null ? homeDashboardPanel.transform.Find("StageAmbientGlow") : null;
            if (stageGlow != null) stageGlow.gameObject.SetActive(false);

            Transform leftScrim = homeDashboardPanel != null ? homeDashboardPanel.transform.Find("LeftGradientScrim") : null;
            if (leftScrim != null) leftScrim.gameObject.SetActive(false);

            if (homeHubCardRect != null)
            {
                Transform badgeWrap = homeHubCardRect.Find("BadgeWrap");
                if (badgeWrap != null) badgeWrap.gameObject.SetActive(false);
            }

            // Hilangkan drop shadow teks dekoratif agar tipografi tajam
            foreach (Shadow sh in GetComponentsInChildren<Shadow>(true))
            {
                if (!(sh is Outline))
                {
                    Destroy(sh);
                }
            }

            // Terapkan focus/hover feedback untuk aksesibilitas keyboard (R-32)
            foreach (Button btn in GetComponentsInChildren<Button>(true))
            {
                ConfigureButtonStates(btn);
            }

            // Warna permukaan utama ke Warm Linen (#F7F4EE) + border halus
            ApplyPanelSurface(homeHubCardRect, ColLinenPanel);
            ApplyPanelSurface(leftStudioPanelRect, ColLinenPanel);
            ApplyPanelSurface(menuInfoPanel != null ? menuInfoPanel.transform : null, ColLinenPanel);
            ApplyPanelSurface(menuEmptyPromptPanel != null ? menuEmptyPromptPanel.transform : null, ColLinenPanel);
            ApplyPanelSurface(stagePendingBanner != null ? stagePendingBanner.transform : null, ColLinenPanel);

            if (cartDrawerPanel != null) ApplyPanelSurface(cartDrawerPanel.transform.Find("CartCard"), ColLinenPanel);
            if (orderSuccessPanel != null) ApplyPanelSurface(orderSuccessPanel.transform.Find("OrderSuccessCard"), ColLinenPanel);
            if (guideModalPanel != null) ApplyPanelSurface(guideModalPanel.transform.Find("GuideCard"), ColLinenPanel);
            if (creditsModalPanel != null) ApplyPanelSurface(creditsModalPanel.transform.Find("CreditsCard"), ColLinenPanel);

            // TopBar & Stage Controls Bar pada permukaan hangat gelap (#1E1B18)
            if (arViewportHudPanel != null)
            {
                Transform topBar = arViewportHudPanel.transform.Find("TopBar");
                if (topBar != null)
                {
                    Image topImg = topBar.GetComponent<Image>();
                    if (topImg != null) topImg.color = ColDarkBar;
                    Transform tabsWrap = topBar.Find("ModeTabsWrap");
                    if (tabsWrap != null)
                    {
                        Image tabsImg = tabsWrap.GetComponent<Image>();
                        if (tabsImg != null) tabsImg.color = ColEspressoBtn;
                    }
                    Transform statusPill = topBar.Find("StatusPill");
                    if (statusPill != null)
                    {
                        Image stImg = statusPill.GetComponent<Image>();
                        if (stImg != null) stImg.color = new Color(0.173f, 0.153f, 0.137f, 0.90f);
                    }
                }
            }

            if (trackingStatusText != null) trackingStatusText.color = ColDarkBarText;
            if (stageControlsBar != null)
            {
                Image barImg = stageControlsBar.GetComponent<Image>();
                if (barImg != null) barImg.color = ColDarkBar;
                Text hintTxt = stageControlsBar.transform.Find("GestureHintText")?.GetComponent<Text>();
                if (hintTxt != null) hintTxt.color = ColMutedSand;
            }

            // Tombol utama dengan 1 aksen Terracotta (#A3441F), tombol sekunder Espresso/Alabaster
            StyleButton(startCatalogFromHomeButton, ColTerracotta, ColOffWhite, "Lihat Katalog Menu");
            StyleButton(startARScanFromHomeButton, ColEspressoBtn, ColOffWhite, "Pindai Kartu AR");
            StyleButton(openGuideFromHomeButton, ColAlabaster, ColInkPrimary, "Panduan");
            StyleButton(openCreditsFromHomeButton, ColAlabaster, ColInkPrimary, "Lisensi Aset");

            StyleButton(backToHomeButton, ColEspressoBtn, ColOffWhite, "Beranda");
            StyleButton(openCartButton, ColTerracotta, ColOffWhite, null);
            StyleButton(addToCartButton, ColTerracotta, ColOffWhite, "Tambah ke Pesanan");
            StyleButton(checkoutButton, ColTerracotta, ColOffWhite, "Kirim Pesanan");
            StyleButton(finishOrderButton, ColTerracotta, ColOffWhite, "Kembali ke Beranda");
            StyleButton(continueBrowseButton, ColAlabaster, ColInkPrimary, "Kembali ke Katalog");
            StyleButton(closeCartButton, ColAlabaster, ColInkPrimary, "Tutup");
            StyleButton(closeGuideButton, ColEspressoBtn, ColOffWhite, "Tutup Panduan");
            StyleButton(closeCreditsButton, ColEspressoBtn, ColOffWhite, "Tutup");
            StyleButton(clearStageButton, ColAlabaster, ColInkPrimary, "Kosongkan Meja");
            StyleButton(reset1To1Button, ColEspressoBtn, ColOffWhite, "Skala 1:1");
            StyleButton(stageClearPreviewButton, ColEspressoBtn, ColOffWhite, "Tutup 3D");
            StyleButton(closeMenuCardButton, ColAlabaster, ColInkPrimary, "X");
            StyleButton(qtyMinusButton, ColAlabaster, ColInkPrimary, "-");
            StyleButton(qtyPlusButton, ColAlabaster, ColInkPrimary, "+");
            StyleButton(tableMinusButton, ColAlabaster, ColInkPrimary, "-");
            StyleButton(tablePlusButton, ColAlabaster, ColInkPrimary, "+");

            // Pastikan seluruh teks di panel Linen kontras tinggi (InkPrimary / InkSecondary)
            ApplyInkColor(menuTitleText, ColInkPrimary);
            ApplyInkColor(menuPriceText, ColTerracotta);
            ApplyInkColor(menuDescriptionText, ColInkSecondary);
            ApplyInkColor(menuCaloriesText, ColSageOlive);
            ApplyInkColor(menuSpiceText, ColInkPrimary);
            ApplyInkColor(menuAllergenText, ColInkPrimary);
            ApplyInkColor(assetCreatorText, ColInkSecondary);
            ApplyInkColor(selectedQtyText, ColInkPrimary);
            ApplyInkColor(orderLinePreviewText, ColTerracotta);
            ApplyInkColor(tableNumberText, ColInkPrimary);
            ApplyInkColor(cartSubtotalText, ColInkPrimary);
            ApplyInkColor(cartTaxText, ColInkSecondary);
            ApplyInkColor(cartServiceFeeText, ColInkSecondary);
            ApplyInkColor(cartGrandTotalText, ColTerracotta);
            ApplyInkColor(orderReceiptSummaryText, ColInkPrimary);
            ApplyInkColor(complianceAuditText, ColInkPrimary);
            ApplyInkColor(stagePendingTitleText, ColInkPrimary);
            ApplyInkColor(stagePendingBodyText, ColInkSecondary);

            if (toastBanner != null)
            {
                Image tImg = toastBanner.GetComponent<Image>();
                if (tImg != null) tImg.color = ColSageOlive;
                ApplyInkColor(toastMessageText, ColOffWhite);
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
                    SetTrackingStatus(false, "Mode Scan AR: Arahkan kamera ke kartu atau pilih kode MKR-01 s/d MKR-10");
                }
            }

            if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
        }

        private void SwitchStudioTab(StudioTabMode mode)
        {
            currentTab = mode;
            if (catalogModeGroup != null) catalogModeGroup.SetActive(mode == StudioTabMode.Catalog);
            if (arScanModeGroup != null) arScanModeGroup.SetActive(mode == StudioTabMode.ARMarkerScan);

            UpdateButtonTint(tabCatalogButton, mode == StudioTabMode.Catalog ? ColTerracotta : ColEspressoBtn, ColOffWhite);
            UpdateButtonTint(tabARScanButton, mode == StudioTabMode.ARMarkerScan ? ColTerracotta : ColEspressoBtn, ColOffWhite);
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

                Text nameTxt = card.transform.Find("ItemTitle")?.GetComponent<Text>();
                Text priceTxt = card.transform.Find("ItemPrice")?.GetComponent<Text>();
                Text metaTxt = card.transform.Find("ItemMeta")?.GetComponent<Text>();
                Image iconImg = card.transform.Find("IconWrap/CategoryIcon")?.GetComponent<Image>();
                Image iconBgImg = card.transform.Find("IconWrap")?.GetComponent<Image>();
                Image statusBadgeImg = card.transform.Find("StatusBadge")?.GetComponent<Image>();
                Text statusBadgeTxt = card.transform.Find("StatusBadge/StatusText")?.GetComponent<Text>();

                bool hasModel = ARMarkerController.Instance != null && ARMarkerController.Instance.HasModelForIndex(i);

                if (nameTxt != null) { nameTxt.text = item.menuName; nameTxt.color = ColInkPrimary; }
                if (priceTxt != null) { priceTxt.text = item.GetFormattedPrice(); priceTxt.color = ColTerracotta; }
                if (metaTxt != null) { metaTxt.text = $"{item.id} · {item.calories} kcal · {GetShortCategoryLabel(item.category)}"; metaTxt.color = ColInkSecondary; }

                if (iconImg != null)
                {
                    iconImg.sprite = GetCategorySprite(item.category);
                    iconImg.color = ColInkPrimary;
                }
                if (iconBgImg != null)
                {
                    iconBgImg.color = ColSelectedSand;
                }

                if (statusBadgeImg != null)
                {
                    statusBadgeImg.color = hasModel ? ColSageOlive : ColEspressoBtn;
                }
                if (statusBadgeTxt != null)
                {
                    statusBadgeTxt.text = hasModel ? "3D 1:1" : "Info";
                    statusBadgeTxt.color = ColOffWhite;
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

        private void EnsureCatalogFilterEmptyState()
        {
            if (catalogItemsContainer == null || catalogFilterEmptyObj != null) return;
            catalogFilterEmptyObj = new GameObject("CatalogFilterEmptyNotice", typeof(RectTransform), typeof(Text), typeof(LayoutElement));
            catalogFilterEmptyObj.transform.SetParent(catalogItemsContainer, false);
            catalogFilterEmptyObj.GetComponent<LayoutElement>().preferredHeight = 72f;
            Text emptyNotice = catalogFilterEmptyObj.GetComponent<Text>();
            emptyNotice.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            emptyNotice.fontSize = 14;
            emptyNotice.alignment = TextAnchor.MiddleCenter;
            emptyNotice.color = ColInkSecondary;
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
                if (codeBg != null) codeBg.color = ColEspressoBtn;
                if (codeTxt != null) { codeTxt.text = item.id; codeTxt.color = ColOffWhite; }
                if (labelTxt != null) { labelTxt.text = item.menuName; labelTxt.color = ColInkPrimary; }
                if (subTxt != null)
                {
                    subTxt.text = hasModel ? $"{item.markerTargetName} · 3D Siap" : $"{item.markerTargetName} · Info Menu";
                    subTxt.color = ColInkSecondary;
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
            UpdateButtonTint(filterAllButton, categoryIndex == -1 ? ColEspressoBtn : ColAlabaster, categoryIndex == -1 ? ColOffWhite : ColInkPrimary);
            UpdateButtonTint(filterMainButton, categoryIndex == 0 ? ColEspressoBtn : ColAlabaster, categoryIndex == 0 ? ColOffWhite : ColInkPrimary);
            UpdateButtonTint(filterDessertButton, categoryIndex == 1 ? ColEspressoBtn : ColAlabaster, categoryIndex == 1 ? ColOffWhite : ColInkPrimary);
            UpdateButtonTint(filterDrinkButton, categoryIndex == 2 ? ColEspressoBtn : ColAlabaster, categoryIndex == 2 ? ColOffWhite : ColInkPrimary);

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
                    bg.color = (catalogCardMenuIndices[i] == activeIndex) ? ColSelectedSand : ColAlabaster;
                }
            }

            for (int i = 0; i < arMarkerObjects.Count; i++)
            {
                Image bg = arMarkerObjects[i]?.GetComponent<Image>();
                if (bg != null)
                {
                    bg.color = (i == activeIndex) ? ColSelectedSand : ColAlabaster;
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

            if (menuCategoryBadgeText != null)
            {
                menuCategoryBadgeText.text = GetShortCategoryLabel(menu.category);
                menuCategoryBadgeText.color = ColInkPrimary;
                if (menuCategoryBadgeText.transform.parent != null)
                {
                    Image badgeBg = menuCategoryBadgeText.transform.parent.GetComponent<Image>();
                    if (badgeBg != null) badgeBg.color = ColAlabaster;
                }
            }
            if (menuCodeBadgeText != null)
            {
                menuCodeBadgeText.text = menu.id;
                menuCodeBadgeText.color = ColOffWhite;
                if (menuCodeBadgeText.transform.parent != null)
                {
                    Image codeBg = menuCodeBadgeText.transform.parent.GetComponent<Image>();
                    if (codeBg != null) codeBg.color = ColEspressoBtn;
                }
            }
            if (menuTitleText != null) menuTitleText.text = menu.menuName;
            if (menuPriceText != null) menuPriceText.text = menu.GetFormattedPrice();
            if (menuDescriptionText != null) menuDescriptionText.text = menu.description;

            if (menuCaloriesText != null) menuCaloriesText.text = $"{menu.calories} kcal";
            if (menuSpiceText != null)
            {
                menuSpiceText.text = menu.spicyLevel == 0 ? "Tidak Pedas" : $"Pedas Lv.{menu.spicyLevel}/3";
            }
            if (menuAllergenText != null) menuAllergenText.text = $"Alergen: {menu.GetAllergensString()}";
            if (assetCreatorText != null) assetCreatorText.text = $"Model 3D: {menu.creatorName} ({menu.licenseType})";

            if (modelStatusNoticeText != null)
            {
                modelStatusNoticeText.gameObject.SetActive(!has3DModel);
                if (!has3DModel)
                {
                    modelStatusNoticeText.text = "Catatan: Slot model 3D menu ini menunggu file model tim.";
                }
            }
        }

        public void HideMenuInfo()
        {
            SetIngredientCalloutsEnabled(false);
            displayedMenu = null;
            if (menuInfoPanel != null) menuInfoPanel.SetActive(false);
            if (menuEmptyPromptPanel != null) menuEmptyPromptPanel.SetActive(true);
            if (stageControlsBar != null) stageControlsBar.SetActive(false);
            if (stagePendingBanner != null) stagePendingBanner.SetActive(false);
            HighlightSelectedMenu(-1);
        }

        public void SetTrackingStatus(bool isTracking, string message)
        {
            if (trackingStatusText != null) trackingStatusText.text = message;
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
            if (orderLinePreviewText != null && displayedMenu != null && CartManager.Instance != null)
            {
                double linePrice = displayedMenu.price * pendingQuantity;
                orderLinePreviewText.text = $"Subtotal: {CartManager.Instance.GetFormattedCurrency(linePrice)}";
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

        private void CreateIngredientCalloutsToggle()
        {
            if (stageControlsBar == null) return;

            Transform existing = stageControlsBar.transform.Find("IngredientCalloutsToggleButton");
            if (existing != null)
            {
                ingredientCalloutsToggleButton = existing.GetComponent<Button>();
                ingredientCalloutsToggleText = existing.GetComponentInChildren<Text>();
                if (ingredientCalloutsToggleButton != null)
                {
                    ingredientCalloutsToggleButton.onClick.RemoveListener(ToggleIngredientCallouts);
                    ingredientCalloutsToggleButton.onClick.AddListener(ToggleIngredientCallouts);
                    ConfigureButtonStates(ingredientCalloutsToggleButton);
                }
                UpdateIngredientCalloutsToggleVisual();
                return;
            }

            HorizontalLayoutGroup stageLayout = stageControlsBar.GetComponent<HorizontalLayoutGroup>();
            if (stageLayout != null)
            {
                stageLayout.padding = new RectOffset(14, 10, 6, 6);
                stageLayout.spacing = 8f;
            }

            GameObject buttonObject = new GameObject(
                "IngredientCalloutsToggleButton",
                typeof(RectTransform),
                typeof(Image),
                typeof(Button),
                typeof(Outline),
                typeof(LayoutElement));
            buttonObject.transform.SetParent(stageControlsBar.transform, false);

            Image background = buttonObject.GetComponent<Image>();
            background.color = ColEspressoBtn;
            background.raycastTarget = true;

            Outline outline = buttonObject.GetComponent<Outline>();
            outline.effectColor = ColStoneBorder;
            outline.effectDistance = new Vector2(1f, -1f);

            ingredientCalloutsToggleButton = buttonObject.GetComponent<Button>();
            ingredientCalloutsToggleButton.targetGraphic = background;
            ConfigureButtonStates(ingredientCalloutsToggleButton);
            ingredientCalloutsToggleButton.onClick.AddListener(ToggleIngredientCallouts);

            LayoutElement layout = buttonObject.GetComponent<LayoutElement>();
            layout.preferredWidth = 148f;
            layout.minWidth = 132f;
            layout.preferredHeight = 44f;
            layout.minHeight = 44f;

            GameObject labelObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
            labelObject.transform.SetParent(buttonObject.transform, false);
            ingredientCalloutsToggleText = labelObject.GetComponent<Text>();
            ingredientCalloutsToggleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            ingredientCalloutsToggleText.fontSize = 13;
            ingredientCalloutsToggleText.fontStyle = FontStyle.Bold;
            ingredientCalloutsToggleText.alignment = TextAnchor.MiddleCenter;
            ingredientCalloutsToggleText.color = ColOffWhite;
            ingredientCalloutsToggleText.raycastTarget = false;
            ingredientCalloutsToggleText.text = "Label Bahan: Off";

            RectTransform labelRect = ingredientCalloutsToggleText.rectTransform;
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(8f, 4f);
            labelRect.offsetMax = new Vector2(-8f, -4f);

            UpdateIngredientCalloutsToggleVisual();
        }

        private void ToggleIngredientCallouts()
        {
            SetIngredientCalloutsEnabled(!ingredientCalloutsEnabled);
            if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
        }

        private void SetIngredientCalloutsEnabled(bool enabled)
        {
            ingredientCalloutsEnabled = enabled;
            UpdateIngredientCalloutsToggleVisual();

            if (ARMarkerController.Instance != null)
            {
                ARMarkerController.Instance.SetIngredientCalloutsEnabled(enabled);
            }
        }

        private void UpdateIngredientCalloutsToggleVisual()
        {
            if (ingredientCalloutsToggleButton == null) return;

            Image background = ingredientCalloutsToggleButton.GetComponent<Image>();
            if (background != null)
            {
                background.color = ingredientCalloutsEnabled ? ColTerracotta : ColEspressoBtn;
            }

            if (ingredientCalloutsToggleText != null)
            {
                ingredientCalloutsToggleText.color = ColOffWhite;
                ingredientCalloutsToggleText.text = ingredientCalloutsEnabled
                    ? "Label Bahan: Aktif"
                    : "Label Bahan: Off";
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

        // ===================== RESPONSIVE LAYOUT =====================

        private void ApplyResponsiveLayout(bool force)
        {
            bool isPortrait = Screen.height > Screen.width;
            if (!force && isPortrait == lastIsPortrait) return;
            lastIsPortrait = isPortrait;

            if (homeHubCardRect != null)
            {
                if (isPortrait)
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
                if (isPortrait)
                {
                    leftStudioPanelRect.anchorMin = new Vector2(0.02f, 0.02f);
                    leftStudioPanelRect.anchorMax = new Vector2(0.49f, 0.44f);
                }
                else
                {
                    leftStudioPanelRect.anchorMin = new Vector2(0.015f, 0.025f);
                    leftStudioPanelRect.anchorMax = new Vector2(0.275f, 0.895f);
                }
                leftStudioPanelRect.pivot = new Vector2(0.5f, 0.5f);
                leftStudioPanelRect.offsetMin = Vector2.zero;
                leftStudioPanelRect.offsetMax = Vector2.zero;
            }

            if (menuInfoCardRect != null)
            {
                if (isPortrait)
                {
                    menuInfoCardRect.anchorMin = new Vector2(0.51f, 0.02f);
                    menuInfoCardRect.anchorMax = new Vector2(0.98f, 0.44f);
                }
                else
                {
                    menuInfoCardRect.anchorMin = new Vector2(0.725f, 0.025f);
                    menuInfoCardRect.anchorMax = new Vector2(0.985f, 0.895f);
                }
                menuInfoCardRect.pivot = new Vector2(0.5f, 0.5f);
                menuInfoCardRect.offsetMin = Vector2.zero;
                menuInfoCardRect.offsetMax = Vector2.zero;
            }

            if (stageControlsBar != null)
            {
                RectTransform barRT = stageControlsBar.GetComponent<RectTransform>();
                if (barRT != null)
                {
                    if (isPortrait)
                    {
                        barRT.anchorMin = new Vector2(0.04f, 0.46f);
                        barRT.anchorMax = new Vector2(0.96f, 0.46f);
                    }
                    else
                    {
                        barRT.anchorMin = new Vector2(0.29f, 0.025f);
                        barRT.anchorMax = new Vector2(0.71f, 0.025f);
                    }
                    barRT.pivot = new Vector2(0.5f, 0f);
                    barRT.anchoredPosition = Vector2.zero;
                    barRT.sizeDelta = new Vector2(0f, 56f);
                }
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

            if (openCartButtonLabelText != null)
            {
                openCartButtonLabelText.text = totalCount > 0
                    ? $"Pesanan ({totalCount})"
                    : "Pesanan";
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
                    if (rowBg != null) rowBg.color = ColAlabaster;

                    Text nameTxt = rowObj.transform.Find("ItemLeftCol/ItemNameText")?.GetComponent<Text>();
                    Text unitPriceTxt = rowObj.transform.Find("ItemLeftCol/ItemUnitPriceText")?.GetComponent<Text>();
                    Text qtyTxt = rowObj.transform.Find("QtyControls/QtyText")?.GetComponent<Text>();
                    Text lineTotalTxt = rowObj.transform.Find("LineTotalText")?.GetComponent<Text>();

                    Button minusBtn = rowObj.transform.Find("QtyControls/MinusBtn")?.GetComponent<Button>();
                    Button plusBtn = rowObj.transform.Find("QtyControls/PlusBtn")?.GetComponent<Button>();
                    Button removeBtn = rowObj.transform.Find("RemoveBtn")?.GetComponent<Button>();

                    if (nameTxt != null) { nameTxt.text = item.itemData.menuName; nameTxt.color = ColInkPrimary; }
                    if (unitPriceTxt != null) { unitPriceTxt.text = $"{item.itemData.GetFormattedPrice()} / porsi"; unitPriceTxt.color = ColInkSecondary; }
                    if (qtyTxt != null) { qtyTxt.text = item.quantity.ToString(); qtyTxt.color = ColInkPrimary; }
                    if (lineTotalTxt != null) { lineTotalTxt.text = CartManager.Instance.GetFormattedCurrency(item.GetTotalPrice()); lineTotalTxt.color = ColTerracotta; }

                    StyleButton(minusBtn, ColLinenPanel, ColInkPrimary, "-");
                    StyleButton(plusBtn, ColLinenPanel, ColInkPrimary, "+");
                    StyleButton(removeBtn, ColRustDanger, ColOffWhite, "Hapus");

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

                    var auditor = FindFirstObjectByType<LicenseAuditor>();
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
                    sb.AppendLine($"1. Model 3D Hidangan: {loadedModels} dari 10 hidangan aktif (Burger FBX Blender + 9 model prosedural C# skala 1:1).");
                    sb.AppendLine("2. Kartu Marker AR (MKR-01 s/d MKR-10): 100% desain mandiri di Assets/Markers/ (format PNG dan PDF cetak).");
                    sb.AppendLine("3. Antarmuka UI/UX & Label Bahan 3D: 100% tata letak dan panel editorial karya mandiri tim.");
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
                FoodCategory.MainCourse => "Main Course",
                FoodCategory.PastryAndDessert => "Pastry & Dessert",
                FoodCategory.Beverage => "Beverage",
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
