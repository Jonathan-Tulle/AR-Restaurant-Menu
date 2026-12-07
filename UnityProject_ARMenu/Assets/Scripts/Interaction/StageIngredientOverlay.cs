using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ARMenu.Core;
using ARMenu.Data;
using ARMenu.UI;

namespace ARMenu.Interaction
{
    /// <summary>
    /// Overlay label bahan berbasis uGUI di dalam batas aman RectTransform Stage.
    /// Menampilkan penanda kecil bernomor (1, 2, 3) di atas model, leader line UI (Image),
    /// clamp padding 12px, anti-tabrakan vertikal, redupkan pin di belakang model,
    /// dan sinkronisasi highlight dua arah dengan daftar "Bahan" di panel kanan.
    /// Zero GC alloc di LateUpdate.
    /// </summary>
    public class StageIngredientOverlay : MonoBehaviour
    {
        private const float StagePadding = 12f;
        private const float PinSize = 28f;
        private const float PinCollisionGap = 8f;
        private const float LeaderLineThickness = 2f;

        private sealed class PinVisual
        {
            public int index;
            public Transform anchor;
            public GameObject root;
            public RectTransform rect;
            public CanvasGroup canvasGroup;
            public Image bgImage;
            public Text numberText;
            public Vector2 rawStagePos;
            public Vector2 resolvedPos;
            public bool isVisible;
            public bool isBackFacing;
        }

        [SerializeField] private RectTransform overlayContainer;
        [SerializeField] private Sprite circlePinSprite;
        [SerializeField] private Sprite calloutBgSprite;

        public event Action<int> OnIngredientHoverChanged;
        public event Action<int> OnIngredientClicked;

        private readonly List<PinVisual> pins = new List<PinVisual>();
        private readonly List<PinVisual> sortedVisiblePins = new List<PinVisual>();

        private MenuPreviewStageController stageController;
        private MenuItemData activeMenu;
        private bool overlayEnabled;
        private int highlightedIndex = -1;
        private int selectedIndex = -1;

        // Cached active callout + UI leader line (zero alloc in LateUpdate)
        private GameObject leaderLineObj;
        private RectTransform leaderLineRect;
        private Image leaderLineImage;
        private GameObject activeCalloutObj;
        private RectTransform activeCalloutRect;
        private Text activeCalloutTitleText;
        private Text activeCalloutMetaText;

        private Font cachedFont;

        private void Awake()
        {
            cachedFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            EnsureLeaderAndCalloutCreated();
        }

        public void Configure(
            MenuItemData menu,
            MenuPreviewStageController controller,
            bool enabled)
        {
            ClearPins();
            activeMenu = menu;
            stageController = controller;
            overlayEnabled = enabled;
            highlightedIndex = -1;
            selectedIndex = -1;

            if (overlayContainer == null)
            {
                overlayContainer = GetComponent<RectTransform>();
            }

            if (menu == null || controller == null || menu.ingredientCallouts == null)
            {
                SetLeaderAndCalloutVisible(false);
                return;
            }

            EnsureLeaderAndCalloutCreated();

            IReadOnlyList<Transform> anchors = controller.ActiveIngredientAnchors;
            int count = Mathf.Min(menu.ingredientCallouts.Count, anchors.Count);
            for (int i = 0; i < count; i++)
            {
                CreatePinVisual(i, anchors[i]);
            }

            if (overlayEnabled && pins.Count > 0)
            {
                selectedIndex = 0;
                highlightedIndex = 0;
            }

            ApplyEnabledVisibility();
        }

        public void SetOverlayEnabled(bool enabled)
        {
            overlayEnabled = enabled;
            if (!enabled)
            {
                highlightedIndex = -1;
                selectedIndex = -1;
            }
            else if (selectedIndex < 0 && pins.Count > 0)
            {
                selectedIndex = 0;
                highlightedIndex = 0;
            }
            ApplyEnabledVisibility();
        }

        public void SetExternalHighlight(int index)
        {
            highlightedIndex = index;
            RefreshPinHighlightVisuals();
        }

        public void SetExternalSelection(int index)
        {
            selectedIndex = (selectedIndex == index) ? -1 : index;
            highlightedIndex = selectedIndex;
            RefreshPinHighlightVisuals();
        }

        public void Clear()
        {
            ClearPins();
            activeMenu = null;
            highlightedIndex = -1;
            selectedIndex = -1;
            SetLeaderAndCalloutVisible(false);
        }

        private void LateUpdate()
        {
            if (!overlayEnabled || stageController == null || overlayContainer == null || pins.Count == 0)
            {
                SetLeaderAndCalloutVisible(false);
                return;
            }

            Camera cam = stageController.PreviewCamera;
            if (cam == null || !cam.enabled)
            {
                SetLeaderAndCalloutVisible(false);
                return;
            }

            Rect stageRect = overlayContainer.rect;
            float halfW = stageRect.width * 0.5f;
            float halfH = stageRect.height * 0.5f;
            if (halfW <= StagePadding || halfH <= StagePadding) return;

            Bounds modelBounds = stageController.NormalizedBounds;
            Vector3 modelCenter = modelBounds.center;
            Vector3 camPos = cam.transform.position;
            Vector3 toCamDir = (camPos - modelCenter).normalized;

            sortedVisiblePins.Clear();

            for (int i = 0; i < pins.Count; i++)
            {
                PinVisual pin = pins[i];
                if (pin.anchor == null)
                {
                    pin.isVisible = false;
                    pin.root.SetActive(false);
                    continue;
                }

                Vector3 worldPos = pin.anchor.position;
                Vector3 vp = cam.WorldToViewportPoint(worldPos);

                // Sembunyikan jika di luar frustum kamera Stage
                if (vp.z <= cam.nearClipPlane || vp.x < 0f || vp.x > 1f || vp.y < 0f || vp.y > 1f)
                {
                    pin.isVisible = false;
                    pin.root.SetActive(false);
                    continue;
                }

                pin.isVisible = true;
                pin.root.SetActive(true);

                // Cek apakah anchor berada di sisi belakang model (dot product arah kamera)
                Vector3 fromCenter = worldPos - modelCenter;
                float dot = fromCenter.sqrMagnitude > 0.0001f ? Vector3.Dot(fromCenter.normalized, toCamDir) : 1f;
                pin.isBackFacing = dot < -0.12f;

                float localX = (vp.x - 0.5f) * stageRect.width;
                float localY = (vp.y - 0.5f) * stageRect.height;

                float basePin = GetBasePinSize();
                float minX = -halfW + StagePadding + basePin * 0.5f;
                float maxX = halfW - StagePadding - basePin * 0.5f;
                float minY = -halfH + StagePadding + basePin * 0.5f;
                float maxY = halfH - StagePadding - basePin * 0.5f;

                pin.rawStagePos = new Vector2(
                    Mathf.Clamp(localX, minX, maxX),
                    Mathf.Clamp(localY, minY, maxY));
                pin.resolvedPos = pin.rawStagePos;
                sortedVisiblePins.Add(pin);
            }

            // Anti-tabrakan: urutkan berdasarkan Y (atas ke bawah), dorong ke bawah jika terlalu dekat
            SortVisiblePinsByYDescending();
            float activePinSize = GetBasePinSize();
            float minGap = activePinSize + PinCollisionGap;
            float clampMinY = -halfH + StagePadding + activePinSize * 0.5f;
            float clampMaxY = halfH - StagePadding - activePinSize * 0.5f;

            for (int i = 1; i < sortedVisiblePins.Count; i++)
            {
                PinVisual prev = sortedVisiblePins[i - 1];
                PinVisual curr = sortedVisiblePins[i];
                if (Mathf.Abs(prev.resolvedPos.x - curr.resolvedPos.x) < minGap)
                {
                    float deltaY = prev.resolvedPos.y - curr.resolvedPos.y;
                    if (deltaY < minGap)
                    {
                        curr.resolvedPos.y = Mathf.Clamp(prev.resolvedPos.y - minGap, clampMinY, clampMaxY);
                    }
                }
            }

            int activeIdx = highlightedIndex >= 0 ? highlightedIndex : selectedIndex;
            PinVisual activePin = null;

            for (int i = 0; i < sortedVisiblePins.Count; i++)
            {
                PinVisual pin = sortedVisiblePins[i];
                pin.rect.anchoredPosition = pin.resolvedPos;
                bool isFocused = pin.index == activeIdx;
                pin.canvasGroup.alpha = isFocused ? 1f : (pin.isBackFacing ? 0.35f : 0.96f);
                if (isFocused) activePin = pin;
            }

            // Tampilkan kartu detail bahan + leader line di dalam batas aman Stage (desktop & mobile)
            if (activePin != null && activeMenu != null && activePin.index < activeMenu.ingredientCallouts.Count)
            {
                UpdateActiveCalloutAndLeaderLine(activePin, activeMenu.ingredientCallouts[activePin.index], stageRect.width, halfW, halfH);
            }
            else
            {
                SetLeaderAndCalloutVisible(false);
            }
        }

        private void SortVisiblePinsByYDescending()
        {
            // Insertion sort in-place (zero GC alloc, jumlah pin kecil ~3-6)
            for (int i = 1; i < sortedVisiblePins.Count; i++)
            {
                PinVisual key = sortedVisiblePins[i];
                int j = i - 1;
                while (j >= 0 && sortedVisiblePins[j].resolvedPos.y < key.resolvedPos.y)
                {
                    sortedVisiblePins[j + 1] = sortedVisiblePins[j];
                    j--;
                }
                sortedVisiblePins[j + 1] = key;
            }
        }

        private float GetBasePinSize()
        {
            return (Application.isMobilePlatform || Screen.height > Screen.width) ? 36f : PinSize;
        }

        private void UpdateActiveCalloutAndLeaderLine(PinVisual pin, IngredientCalloutData data, float stageW, float halfW, float halfH)
        {
            if (activeCalloutObj == null || leaderLineObj == null) return;

            bool isCompact = Application.isMobilePlatform || Screen.height > Screen.width || stageW < 620f;

            activeCalloutTitleText.fontSize = isCompact ? UIDesignTokens.Font14 : UIDesignTokens.Font12;
            activeCalloutMetaText.fontSize = isCompact ? UIDesignTokens.Font12 : UIDesignTokens.Font11;
            activeCalloutTitleText.text = $"{pin.index + 1}. {data.ingredientName}";
            string allergenTxt = FormatAllergens(data.allergens);
            activeCalloutMetaText.text = $"{data.estimatedCalories} kkal · {allergenTxt}";

            float cardW = isCompact ? Mathf.Min(290f, Mathf.Max(180f, stageW - StagePadding * 2f)) : 216f;
            float cardH = isCompact ? 68f : 56f;
            activeCalloutRect.sizeDelta = new Vector2(cardW, cardH);

            float minX = -halfW + StagePadding + cardW * 0.5f;
            float maxX = halfW - StagePadding - cardW * 0.5f;
            float minY = -halfH + StagePadding + cardH * 0.5f;
            float maxY = halfH - StagePadding - cardH * 0.5f;

            Vector2 cardPos;
            Vector2 edgePoint;

            if (isCompact)
            {
                // Portrait / mobile: tempatkan kartu di atas pin (atau di bawah jika pin terlalu dekat tepi atas)
                bool placeAbove = pin.resolvedPos.y <= (halfH - StagePadding - cardH - 54f);
                float desiredX = pin.resolvedPos.x;
                float desiredY = pin.resolvedPos.y + (placeAbove ? (cardH * 0.5f + 46f) : -(cardH * 0.5f + 46f));
                cardPos = new Vector2(
                    Mathf.Clamp(desiredX, minX, maxX),
                    Mathf.Clamp(desiredY, minY, maxY));
                edgePoint = new Vector2(
                    Mathf.Clamp(pin.resolvedPos.x, cardPos.x - cardW * 0.4f, cardPos.x + cardW * 0.4f),
                    cardPos.y + (cardPos.y >= pin.resolvedPos.y ? -cardH * 0.5f : cardH * 0.5f));
            }
            else
            {
                // Desktop / landscape: tempatkan di sisi kiri atau kanan pin yang lebih lega
                bool placeRight = pin.resolvedPos.x <= 0f;
                float desiredX = pin.resolvedPos.x + (placeRight ? (cardW * 0.5f + 36f) : -(cardW * 0.5f + 36f));
                float desiredY = pin.resolvedPos.y + 16f;
                cardPos = new Vector2(
                    Mathf.Clamp(desiredX, minX, maxX),
                    Mathf.Clamp(desiredY, minY, maxY));
                edgePoint = new Vector2(
                    cardPos.x + (cardPos.x >= pin.resolvedPos.x ? -cardW * 0.5f : cardW * 0.5f),
                    cardPos.y);
            }

            activeCalloutRect.anchoredPosition = cardPos;

            // Leader line UI (Image tipis) dari pin ke tepi callout
            Vector2 diff = edgePoint - pin.resolvedPos;
            float dist = diff.magnitude;
            if (dist > 4f)
            {
                leaderLineRect.anchoredPosition = (pin.resolvedPos + edgePoint) * 0.5f;
                leaderLineRect.sizeDelta = new Vector2(dist, LeaderLineThickness);
                float angle = Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg;
                leaderLineRect.localRotation = Quaternion.Euler(0f, 0f, angle);
                leaderLineObj.SetActive(true);
            }
            else
            {
                leaderLineObj.SetActive(false);
            }

            activeCalloutObj.SetActive(true);
            leaderLineObj.transform.SetAsLastSibling();
            activeCalloutObj.transform.SetAsLastSibling();
        }

        private void CreatePinVisual(int index, Transform anchor)
        {
            GameObject pinObj = new GameObject(
                $"StagePin_{index + 1}",
                typeof(RectTransform),
                typeof(CanvasGroup),
                typeof(Image),
                typeof(Button));
            pinObj.transform.SetParent(overlayContainer, false);

            float basePinSize = GetBasePinSize();
            RectTransform rt = pinObj.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(basePinSize, basePinSize);

            Image img = pinObj.GetComponent<Image>();
            if (circlePinSprite != null) img.sprite = circlePinSprite;
            img.color = UIDesignTokens.DarkControl;

            GameObject numObj = new GameObject("Number", typeof(RectTransform), typeof(Text));
            numObj.transform.SetParent(pinObj.transform, false);
            Text numTxt = numObj.GetComponent<Text>();
            numTxt.font = cachedFont;
            numTxt.text = (index + 1).ToString();
            numTxt.fontSize = (basePinSize > 30f) ? UIDesignTokens.Font14 : UIDesignTokens.Font12;
            numTxt.fontStyle = FontStyle.Bold;
            numTxt.alignment = TextAnchor.MiddleCenter;
            numTxt.color = UIDesignTokens.OffWhite;
            numTxt.raycastTarget = false;
            RectTransform nRT = numTxt.rectTransform;
            nRT.anchorMin = Vector2.zero;
            nRT.anchorMax = Vector2.one;
            nRT.offsetMin = Vector2.zero;
            nRT.offsetMax = Vector2.zero;

            int captured = index;
            Button btn = pinObj.GetComponent<Button>();
            btn.onClick.AddListener(() =>
            {
                selectedIndex = (selectedIndex == captured) ? -1 : captured;
                highlightedIndex = selectedIndex;
                RefreshPinHighlightVisuals();
                OnIngredientClicked?.Invoke(selectedIndex);
            });

            EventTrigger trigger = pinObj.AddComponent<EventTrigger>();
            var enterEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
            enterEntry.callback.AddListener(_ =>
            {
                highlightedIndex = captured;
                RefreshPinHighlightVisuals();
                OnIngredientHoverChanged?.Invoke(captured);
            });
            trigger.triggers.Add(enterEntry);

            var exitEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
            exitEntry.callback.AddListener(_ =>
            {
                highlightedIndex = selectedIndex;
                RefreshPinHighlightVisuals();
                OnIngredientHoverChanged?.Invoke(selectedIndex);
            });
            trigger.triggers.Add(exitEntry);

            pins.Add(new PinVisual
            {
                index = index,
                anchor = anchor,
                root = pinObj,
                rect = rt,
                canvasGroup = pinObj.GetComponent<CanvasGroup>(),
                bgImage = img,
                numberText = numTxt
            });
        }

        private void EnsureLeaderAndCalloutCreated()
        {
            if (overlayContainer == null) overlayContainer = GetComponent<RectTransform>();
            if (overlayContainer == null) return;

            if (leaderLineObj == null)
            {
                leaderLineObj = new GameObject("StageUILeaderLine", typeof(RectTransform), typeof(Image));
                leaderLineObj.transform.SetParent(overlayContainer, false);
                leaderLineRect = leaderLineObj.GetComponent<RectTransform>();
                leaderLineRect.anchorMin = new Vector2(0.5f, 0.5f);
                leaderLineRect.anchorMax = new Vector2(0.5f, 0.5f);
                leaderLineRect.pivot = new Vector2(0.5f, 0.5f);
                leaderLineImage = leaderLineObj.GetComponent<Image>();
                leaderLineImage.color = UIDesignTokens.AccentActive;
                leaderLineImage.raycastTarget = false;
                leaderLineObj.SetActive(false);
            }

            if (activeCalloutObj == null)
            {
                activeCalloutObj = new GameObject("StageActiveCallout", typeof(RectTransform), typeof(Image), typeof(Outline));
                activeCalloutObj.transform.SetParent(overlayContainer, false);
                activeCalloutRect = activeCalloutObj.GetComponent<RectTransform>();
                activeCalloutRect.anchorMin = new Vector2(0.5f, 0.5f);
                activeCalloutRect.anchorMax = new Vector2(0.5f, 0.5f);
                activeCalloutRect.pivot = new Vector2(0.5f, 0.5f);
                activeCalloutRect.sizeDelta = new Vector2(204f, 54f);

                Image bg = activeCalloutObj.GetComponent<Image>();
                if (calloutBgSprite != null)
                {
                    bg.sprite = calloutBgSprite;
                    bg.type = Image.Type.Sliced;
                }
                bg.color = UIDesignTokens.LinenPanel;
                bg.raycastTarget = false;

                Outline outline = activeCalloutObj.GetComponent<Outline>();
                outline.effectColor = UIDesignTokens.AccentActive;
                outline.effectDistance = new Vector2(1.5f, -1.5f);

                GameObject titleObj = new GameObject("Title", typeof(RectTransform), typeof(Text));
                titleObj.transform.SetParent(activeCalloutObj.transform, false);
                activeCalloutTitleText = titleObj.GetComponent<Text>();
                activeCalloutTitleText.font = cachedFont;
                activeCalloutTitleText.fontSize = UIDesignTokens.Font12;
                activeCalloutTitleText.fontStyle = FontStyle.Bold;
                activeCalloutTitleText.color = UIDesignTokens.InkPrimary;
                activeCalloutTitleText.alignment = TextAnchor.MiddleLeft;
                activeCalloutTitleText.raycastTarget = false;
                RectTransform tRT = activeCalloutTitleText.rectTransform;
                tRT.anchorMin = new Vector2(0f, 0.5f);
                tRT.anchorMax = new Vector2(1f, 1f);
                tRT.offsetMin = new Vector2(10f, 0f);
                tRT.offsetMax = new Vector2(-10f, -4f);

                GameObject metaObj = new GameObject("Meta", typeof(RectTransform), typeof(Text));
                metaObj.transform.SetParent(activeCalloutObj.transform, false);
                activeCalloutMetaText = metaObj.GetComponent<Text>();
                activeCalloutMetaText.font = cachedFont;
                activeCalloutMetaText.fontSize = UIDesignTokens.Font11;
                activeCalloutMetaText.fontStyle = FontStyle.Normal;
                activeCalloutMetaText.color = UIDesignTokens.InkMetadata;
                activeCalloutMetaText.alignment = TextAnchor.MiddleLeft;
                activeCalloutMetaText.raycastTarget = false;
                RectTransform mRT = activeCalloutMetaText.rectTransform;
                mRT.anchorMin = new Vector2(0f, 0f);
                mRT.anchorMax = new Vector2(1f, 0.52f);
                mRT.offsetMin = new Vector2(10f, 4f);
                mRT.offsetMax = new Vector2(-10f, 0f);

                activeCalloutObj.SetActive(false);
            }
        }

        private void ApplyEnabledVisibility()
        {
            for (int i = 0; i < pins.Count; i++)
            {
                if (pins[i].root != null) pins[i].root.SetActive(overlayEnabled);
            }
            if (!overlayEnabled) SetLeaderAndCalloutVisible(false);
            RefreshPinHighlightVisuals();
        }

        private void RefreshPinHighlightVisuals()
        {
            int activeIdx = highlightedIndex >= 0 ? highlightedIndex : selectedIndex;
            for (int i = 0; i < pins.Count; i++)
            {
                PinVisual pin = pins[i];
                bool isActive = pin.index == activeIdx;
                if (pin.bgImage != null)
                {
                    pin.bgImage.color = isActive ? UIDesignTokens.AccentActive : UIDesignTokens.DarkControl;
                }
                if (pin.rect != null)
                {
                    float baseSize = GetBasePinSize();
                    float s = isActive ? baseSize + 6f : baseSize;
                    pin.rect.sizeDelta = new Vector2(s, s);
                }
            }
        }

        private void SetLeaderAndCalloutVisible(bool visible)
        {
            if (leaderLineObj != null && leaderLineObj.activeSelf != visible) leaderLineObj.SetActive(visible);
            if (activeCalloutObj != null && activeCalloutObj.activeSelf != visible) activeCalloutObj.SetActive(visible);
        }

        private void ClearPins()
        {
            for (int i = 0; i < pins.Count; i++)
            {
                if (pins[i].root != null) Destroy(pins[i].root);
            }
            pins.Clear();
            sortedVisiblePins.Clear();
        }

        private static string FormatAllergens(AllergenType allergens)
        {
            if (allergens == AllergenType.None) return "Bebas Alergen";
            string res = "";
            if ((allergens & AllergenType.Gluten) != 0) res += (res.Length > 0 ? ", " : "") + "Gluten";
            if ((allergens & AllergenType.Dairy) != 0) res += (res.Length > 0 ? ", " : "") + "Susu";
            if ((allergens & AllergenType.Nuts) != 0) res += (res.Length > 0 ? ", " : "") + "Kacang";
            if ((allergens & AllergenType.Seafood) != 0) res += (res.Length > 0 ? ", " : "") + "Seafood";
            if ((allergens & AllergenType.Eggs) != 0) res += (res.Length > 0 ? ", " : "") + "Telur";
            return res.Length == 0 ? "Bebas Alergen" : res;
        }
    }
}
