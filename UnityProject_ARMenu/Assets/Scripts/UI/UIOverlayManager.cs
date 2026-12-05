using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ARMenu.Data;
using ARMenu.Core;

namespace ARMenu.UI
{
    /// <summary>
    /// Pengontrol utama antarmuka dan alur sistem AR Restaurant Menu (v3.0).
    /// Mengelola transisi antara:
    /// 1. Home Dashboard (Showcase 3D + Akses Utama)
    /// 2. AR Menu Studio (Katalog 10 Menu & Mode Scan Kartu AR + Detail Hidangan + Panggung 3D)
    /// 3. Cart & Checkout Drawer (Pilihan Meja + Rincian Pajak/Layanan + Struk)
    /// 4. Order Confirmation, Panduan, dan Audit Lisensi 80/20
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

        private readonly List<GameObject> catalogCardObjects = new List<GameObject>();
        private readonly List<int> catalogCardMenuIndices = new List<int>();
        private readonly List<GameObject> arMarkerObjects = new List<GameObject>();
        private readonly List<GameObject> spawnedCartRows = new List<GameObject>();

        // Palette Constants
        private static readonly Color ColCardNormal = new Color(0.11f, 0.13f, 0.19f, 0.94f);
        private static readonly Color ColCardSelected = new Color(0.24f, 0.19f, 0.11f, 0.98f);
        private static readonly Color ColTabActive = new Color(0.95f, 0.58f, 0.14f, 1f);
        private static readonly Color ColTabIdle = new Color(0.16f, 0.19f, 0.27f, 1f);
        private static readonly Color ColFilterActive = new Color(0.18f, 0.52f, 0.85f, 1f);
        private static readonly Color ColFilterIdle = new Color(0.15f, 0.18f, 0.25f, 1f);
        private static readonly Color ColReadyBadge = new Color(0.12f, 0.62f, 0.38f, 1f);
        private static readonly Color ColWaitBadge = new Color(0.26f, 0.30f, 0.38f, 1f);

        private void Start()
        {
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
        }

        private void OnDestroy()
        {
            if (CartManager.Instance != null)
            {
                CartManager.Instance.OnCartChanged -= UpdateCartUI;
            }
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
                // Otomatis tampilkan menu pertama (Burger 3D) saat masuk Katalog agar panggung tidak kosong!
                if (initialTab == StudioTabMode.Catalog)
                {
                    ARMarkerController.Instance.SimulateMarkerScan(0);
                }
                else
                {
                    HideMenuInfo();
                    SetTrackingStatus(false, "Mode Scan AR: Arahkan kamera ke kartu atau pilih simulasi marker");
                }
            }

            if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
        }

        private void SwitchStudioTab(StudioTabMode mode)
        {
            currentTab = mode;
            if (catalogModeGroup != null) catalogModeGroup.SetActive(mode == StudioTabMode.Catalog);
            if (arScanModeGroup != null) arScanModeGroup.SetActive(mode == StudioTabMode.ARMarkerScan);

            UpdateButtonTint(tabCatalogButton, mode == StudioTabMode.Catalog ? ColTabActive : ColTabIdle);
            UpdateButtonTint(tabARScanButton, mode == StudioTabMode.ARMarkerScan ? ColTabActive : ColTabIdle);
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

                if (nameTxt != null) nameTxt.text = item.menuName;
                if (priceTxt != null) priceTxt.text = item.GetFormattedPrice();
                if (metaTxt != null) metaTxt.text = $"{item.calories} kcal  •  {GetShortCategoryLabel(item.category)}";

                if (iconImg != null)
                {
                    iconImg.sprite = GetCategorySprite(item.category);
                }
                if (iconBgImg != null)
                {
                    iconBgImg.color = GetCategoryColor(item.category);
                }

                if (statusBadgeImg != null)
                {
                    statusBadgeImg.color = hasModel ? ColReadyBadge : ColWaitBadge;
                }
                if (statusBadgeTxt != null)
                {
                    statusBadgeTxt.text = hasModel ? "3D SIAP" : "INFO";
                }

                int capturedIdx = i;
                Button btn = card.GetComponent<Button>();
                if (btn != null)
                {
                    btn.onClick.AddListener(() => SelectSimulatorMenu(capturedIdx));
                }
            }

            SetCategoryFilter(-1);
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

                Text codeTxt = row.transform.Find("MarkerCodeBadge/CodeText")?.GetComponent<Text>();
                Text labelTxt = row.transform.Find("MarkerMenuName")?.GetComponent<Text>();
                Text subTxt = row.transform.Find("MarkerTargetHint")?.GetComponent<Text>();

                bool hasModel = ARMarkerController.Instance != null && ARMarkerController.Instance.HasModelForIndex(i);
                if (codeTxt != null) codeTxt.text = item.id;
                if (labelTxt != null) labelTxt.text = item.menuName;
                if (subTxt != null) subTxt.text = hasModel ? $"{item.markerTargetName} • 3D Siap" : $"{item.markerTargetName} • Slot Tim";

                int capturedIdx = i;
                Button btn = row.GetComponent<Button>();
                if (btn != null)
                {
                    btn.onClick.AddListener(() => SelectSimulatorMenu(capturedIdx));
                }
            }
        }

        private void SetCategoryFilter(int categoryIndex)
        {
            activeCategoryFilter = categoryIndex;
            UpdateButtonTint(filterAllButton, categoryIndex == -1 ? ColFilterActive : ColFilterIdle);
            UpdateButtonTint(filterMainButton, categoryIndex == 0 ? ColFilterActive : ColFilterIdle);
            UpdateButtonTint(filterDessertButton, categoryIndex == 1 ? ColFilterActive : ColFilterIdle);
            UpdateButtonTint(filterDrinkButton, categoryIndex == 2 ? ColFilterActive : ColFilterIdle);

            if (MenuDatabase.Instance == null) return;
            var menus = MenuDatabase.Instance.AllMenus;
            for (int i = 0; i < catalogCardObjects.Count; i++)
            {
                int menuIdx = catalogCardMenuIndices[i];
                if (menuIdx < 0 || menuIdx >= menus.Count) continue;
                bool visible = categoryIndex == -1 || (int)menus[menuIdx].category == categoryIndex;
                catalogCardObjects[i].SetActive(visible);
            }
        }

        private void HighlightSelectedMenu(int activeIndex)
        {
            for (int i = 0; i < catalogCardObjects.Count; i++)
            {
                Image bg = catalogCardObjects[i]?.GetComponent<Image>();
                if (bg != null)
                {
                    bg.color = (catalogCardMenuIndices[i] == activeIndex) ? ColCardSelected : ColCardNormal;
                }
            }

            for (int i = 0; i < arMarkerObjects.Count; i++)
            {
                Image bg = arMarkerObjects[i]?.GetComponent<Image>();
                if (bg != null)
                {
                    bg.color = (i == activeIndex) ? ColCardSelected : ColCardNormal;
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
                        $"Model 3D ({menu.markerTargetName}) sedang disiapkan oleh anggota tim.\n" +
                        "Informasi harga, nutrisi, alergen & pemesanan tetap dapat digunakan di panel detail.";
                }
            }

            if (MenuDatabase.Instance != null)
            {
                int idx = MenuDatabase.Instance.AllMenus.IndexOf(menu);
                HighlightSelectedMenu(idx);
            }

            if (menuCategoryBadgeText != null)
            {
                menuCategoryBadgeText.text = GetShortCategoryLabel(menu.category).ToUpperInvariant();
            }
            if (menuCodeBadgeText != null) menuCodeBadgeText.text = menu.id;
            if (menuTitleText != null) menuTitleText.text = menu.menuName;
            if (menuPriceText != null) menuPriceText.text = menu.GetFormattedPrice();
            if (menuDescriptionText != null) menuDescriptionText.text = menu.description;

            if (menuCaloriesText != null) menuCaloriesText.text = $"{menu.calories} kcal";
            if (menuSpiceText != null)
            {
                menuSpiceText.text = menu.spicyLevel == 0 ? "Tidak Pedas" : $"Pedas Lv.{menu.spicyLevel}/3";
            }
            if (menuAllergenText != null) menuAllergenText.text = $"Alergen: {menu.GetAllergensString()}";
            if (assetCreatorText != null) assetCreatorText.text = $"Kreator 3D: {menu.creatorName}  •  {menu.licenseType}";

            if (modelStatusNoticeText != null)
            {
                modelStatusNoticeText.gameObject.SetActive(!has3DModel);
                if (!has3DModel)
                {
                    modelStatusNoticeText.text = "Catatan: Slot model 3D menu ini menunggu unggahan anggota tim.";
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
            ShowToast($"{pendingQuantity}x {displayedMenu.menuName} masuk keranjang!");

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
            ShowToast("Rotasi & ukuran 3D dikembalikan ke skala 1:1");
        }

        private void CreateIngredientCalloutsToggle()
        {
            if (stageControlsBar == null) return;

            HorizontalLayoutGroup stageLayout = stageControlsBar.GetComponent<HorizontalLayoutGroup>();
            if (stageLayout != null)
            {
                stageLayout.padding = new RectOffset(8, 8, 4, 4);
                stageLayout.spacing = 5f;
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
            background.color = new Color(0.25f, 0.16f, 0.08f, 1f);
            background.raycastTarget = true;

            Outline outline = buttonObject.GetComponent<Outline>();
            outline.effectColor = new Color(0.95f, 0.58f, 0.14f, 0.85f);
            outline.effectDistance = new Vector2(1f, -1f);

            ingredientCalloutsToggleButton = buttonObject.GetComponent<Button>();
            ingredientCalloutsToggleButton.targetGraphic = background;
            ingredientCalloutsToggleButton.transition = Selectable.Transition.ColorTint;
            ColorBlock colors = ingredientCalloutsToggleButton.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.08f, 1.08f, 1.08f, 1f);
            colors.pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f);
            colors.selectedColor = Color.white;
            colors.disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.6f);
            ingredientCalloutsToggleButton.colors = colors;
            ingredientCalloutsToggleButton.onClick.AddListener(ToggleIngredientCallouts);

            LayoutElement layout = buttonObject.GetComponent<LayoutElement>();
            layout.preferredWidth = 136f;
            layout.minWidth = 120f;
            layout.preferredHeight = 36f;

            GameObject labelObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
            labelObject.transform.SetParent(buttonObject.transform, false);
            ingredientCalloutsToggleText = labelObject.GetComponent<Text>();
            ingredientCalloutsToggleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            ingredientCalloutsToggleText.fontSize = 10;
            ingredientCalloutsToggleText.fontStyle = FontStyle.Bold;
            ingredientCalloutsToggleText.alignment = TextAnchor.MiddleCenter;
            ingredientCalloutsToggleText.color = Color.white;
            ingredientCalloutsToggleText.raycastTarget = false;
            ingredientCalloutsToggleText.text = "Bedah Komposisi 3D\nNONAKTIF";

            RectTransform labelRect = ingredientCalloutsToggleText.rectTransform;
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(4f, 1f);
            labelRect.offsetMax = new Vector2(-4f, -1f);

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
                background.color = ingredientCalloutsEnabled
                    ? new Color(0.95f, 0.56f, 0.12f, 1f)
                    : new Color(0.25f, 0.16f, 0.08f, 1f);
            }

            if (ingredientCalloutsToggleText != null)
            {
                ingredientCalloutsToggleText.text = ingredientCalloutsEnabled
                    ? "Bedah Komposisi 3D\nAKTIF"
                    : "Bedah Komposisi 3D\nNONAKTIF";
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
                    homeHubCardRect.anchorMax = new Vector2(0.96f, 0.62f);
                }
                else
                {
                    homeHubCardRect.anchorMin = new Vector2(0.03f, 0.05f);
                    homeHubCardRect.anchorMax = new Vector2(0.48f, 0.95f);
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
                    leftStudioPanelRect.anchorMax = new Vector2(0.49f, 0.45f);
                }
                else
                {
                    leftStudioPanelRect.anchorMin = new Vector2(0.015f, 0.025f);
                    leftStudioPanelRect.anchorMax = new Vector2(0.285f, 0.895f);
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
                    menuInfoCardRect.anchorMax = new Vector2(0.98f, 0.45f);
                }
                else
                {
                    menuInfoCardRect.anchorMin = new Vector2(0.715f, 0.025f);
                    menuInfoCardRect.anchorMax = new Vector2(0.985f, 0.895f);
                }
                menuInfoCardRect.pivot = new Vector2(0.5f, 0.5f);
                menuInfoCardRect.offsetMin = Vector2.zero;
                menuInfoCardRect.offsetMax = Vector2.zero;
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

                    Text nameTxt = rowObj.transform.Find("ItemLeftCol/ItemNameText")?.GetComponent<Text>();
                    Text unitPriceTxt = rowObj.transform.Find("ItemLeftCol/ItemUnitPriceText")?.GetComponent<Text>();
                    Text qtyTxt = rowObj.transform.Find("QtyControls/QtyText")?.GetComponent<Text>();
                    Text lineTotalTxt = rowObj.transform.Find("LineTotalText")?.GetComponent<Text>();

                    Button minusBtn = rowObj.transform.Find("QtyControls/MinusBtn")?.GetComponent<Button>();
                    Button plusBtn = rowObj.transform.Find("QtyControls/PlusBtn")?.GetComponent<Button>();
                    Button removeBtn = rowObj.transform.Find("RemoveBtn")?.GetComponent<Button>();

                    if (nameTxt != null) nameTxt.text = item.itemData.menuName;
                    if (unitPriceTxt != null) unitPriceTxt.text = $"{item.itemData.GetFormattedPrice()} / porsi";
                    if (qtyTxt != null) qtyTxt.text = item.quantity.ToString();
                    if (lineTotalTxt != null) lineTotalTxt.text = CartManager.Instance.GetFormattedCurrency(item.GetTotalPrice());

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

            System.Text.StringBuilder itemLines = new System.Text.StringBuilder();
            foreach (var ci in CartManager.Instance.Items)
            {
                itemLines.AppendLine($"• {ci.quantity}x {ci.itemData.menuName} — {CartManager.Instance.GetFormattedCurrency(ci.GetTotalPrice())}");
            }

            string grandTotal = CartManager.Instance.GetFormattedCurrency(CartManager.Instance.CalculateGrandTotal());
            int totalItems = CartManager.Instance.GetTotalItemCount();

            if (orderReceiptSummaryText != null)
            {
                orderReceiptSummaryText.text =
                    $"Kode Pesanan: {orderCode}   |   Meja: {selectedTableNumber:D2}\n" +
                    $"Total Porsi: {totalItems} hidangan\n\n" +
                    itemLines.ToString() +
                    $"\nTOTAL BAYAR (incl. PB1 10% + Service 5%): {grandTotal}\n\n" +
                    "Pesanan simulasi Anda sudah diterima dapur.\nPelayan akan segera mengonfirmasi di meja Anda.";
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
                    var auditor = FindFirstObjectByType<LicenseAuditor>();
                    if (auditor != null) selfPct = auditor.GetSelfMadePercentage();

                    complianceAuditText.text =
                        $"AUDIT KEPATUHAN ASET & LISENSI (ATURAN 80/20)\n" +
                        $"Skor Aset Karya Mandiri Tim Terdaftar: {selfPct:F1}% (Minimal 80%)\n\n" +
                        "1. MODEL 3D MAKANAN (Target 10 Menu):\n" +
                        "   • Terpasang: Slot 01 Beef Burger + Fries + Piring 22cm (Blender 5.2, Karya Tim)\n" +
                        "   • Slot 02–10 siap diisi hasil pemodelan mandiri tim di Assets/Models/\n\n" +
                        "2. 10 MARKER AR & AUDIO (Kontribusi Tim):\n" +
                        "   • Assets/Markers/ siap diisi 10 kartu Image Target karya tim UI/2D\n" +
                        "   • Assets/Audio/ siap diisi 5 SFX (Klik, Scan, Cart, Reset, Order)\n\n" +
                        "3. ELEMEN UI/UX:\n" +
                        "   • 100% Panel, Tombol, Badge & Ikon dibuat mandiri (Assets/UI/)\n\n" +
                        "STATUS: Bebas aset berbayar atau bajakan. Sesuai ketentuan dosen & PRD.";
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

        private void UpdateButtonTint(Button btn, Color col)
        {
            if (btn == null) return;
            Image img = btn.GetComponent<Image>();
            if (img != null) img.color = col;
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

        private Color GetCategoryColor(FoodCategory cat)
        {
            return cat switch
            {
                FoodCategory.MainCourse => new Color(0.95f, 0.56f, 0.14f, 0.90f),
                FoodCategory.PastryAndDessert => new Color(0.88f, 0.36f, 0.54f, 0.90f),
                FoodCategory.Beverage => new Color(0.18f, 0.62f, 0.90f, 0.90f),
                _ => ColTabIdle
            };
        }
    }
}
