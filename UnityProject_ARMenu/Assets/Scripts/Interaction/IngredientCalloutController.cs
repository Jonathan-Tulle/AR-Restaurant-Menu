using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using ARMenu.Data;
using ARMenu.UI;

namespace ARMenu.Interaction
{
    public class IngredientCalloutController : MonoBehaviour
    {
        private const float LabelWidth = 560f;
        private const float LabelHeight = 164f;
        private const float LabelScale = 0.00013f;

        private sealed class CalloutVisual
        {
            public Transform hotspot;
            public Transform label;
            public Canvas labelCanvas;
            public LineRenderer line;
            public Vector2 labelOffset;
        }

        private readonly List<CalloutVisual> callouts = new List<CalloutVisual>();
        private GameObject visualRoot;
        private Material pinMaterial;
        private Material lineMaterial;
        private Camera targetCamera;
        private MenuItemData configuredMenu;
        private Bounds modelBounds;

        public void Configure(MenuItemData menu, Camera sceneCamera, bool visible)
        {
            targetCamera = sceneCamera != null ? sceneCamera : Camera.main;
            if (menu == null)
            {
                SetVisible(false);
                return;
            }

            if (visualRoot == null || configuredMenu != menu)
            {
                Bounds computedBounds = CalculateModelBounds();
                ClearCallouts();
                BuildCallouts(menu, computedBounds);
                configuredMenu = menu;
            }

            SetVisible(visible);
            if (visible)
            {
                UpdateCalloutPositions();
            }
        }

        public void SetVisible(bool visible)
        {
            if (visualRoot != null)
            {
                visualRoot.SetActive(visible);
            }
        }

        private void BuildCallouts(MenuItemData menu, Bounds bounds)
        {
            if (menu.ingredientCallouts == null || menu.ingredientCallouts.Count == 0)
            {
                Debug.LogWarning($"[IngredientCalloutController] No ingredient callout data for {menu.id}.");
                return;
            }

            Shader resolvedShader = ResolveSafeCalloutShader();
            pinMaterial = CreateMaterial(resolvedShader, UIDesignTokens.AccentActive);
            lineMaterial = CreateMaterial(resolvedShader, new Color(0.878f, 0.545f, 0.388f, 1f));
            visualRoot = new GameObject("ProceduralIngredientCallouts");
            visualRoot.transform.SetParent(transform, false);

            Vector3 center = bounds.center;
            Vector3 extents = bounds.extents;
            modelBounds = bounds;
            extents.x = Mathf.Max(extents.x, 0.045f);
            extents.y = Mathf.Max(extents.y, 0.035f);
            extents.z = Mathf.Max(extents.z, 0.045f);

            for (int i = 0; i < menu.ingredientCallouts.Count; i++)
            {
                IngredientCalloutData data = menu.ingredientCallouts[i];
                if (data == null) continue;

                Vector3 hotspotPosition = data.localPosition;
                if (hotspotPosition == Vector3.zero)
                {
                    GetHotspotPosition(i, center, extents, out hotspotPosition);
                }

                GameObject hotspotObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                hotspotObject.name = $"IngredientHotspot_{i + 1}";
                hotspotObject.transform.SetParent(visualRoot.transform, false);
                hotspotObject.transform.localPosition = hotspotPosition;
                hotspotObject.transform.localScale = Vector3.one * 0.014f;
                Collider hotspotCollider = hotspotObject.GetComponent<Collider>();
                if (hotspotCollider != null) Destroy(hotspotCollider);
                Renderer hotspotRenderer = hotspotObject.GetComponent<Renderer>();
                if (hotspotRenderer != null && pinMaterial != null) hotspotRenderer.sharedMaterial = pinMaterial;

                Canvas labelCanvas;
                Transform label = CreateLabel(i, data, out labelCanvas);
                LineRenderer line = CreateLine(i);
                callouts.Add(new CalloutVisual
                {
                    hotspot = hotspotObject.transform,
                    label = label,
                    labelCanvas = labelCanvas,
                    line = line,
                    labelOffset = GetLabelOffset(i)
                });
            }
        }

        private Transform CreateLabel(int index, IngredientCalloutData data, out Canvas outCanvas)
        {
            GameObject labelObject = new GameObject(
                $"IngredientLabel_{index + 1}",
                typeof(RectTransform),
                typeof(Canvas),
                typeof(CanvasGroup));
            labelObject.transform.SetParent(visualRoot.transform, false);
            labelObject.transform.localScale = Vector3.one * LabelScale;

            Canvas canvas = labelObject.GetComponent<Canvas>();
            outCanvas = canvas;
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = targetCamera;
            canvas.overrideSorting = true;
            canvas.sortingOrder = 20;

            CanvasGroup canvasGroup = labelObject.GetComponent<CanvasGroup>();
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;

            RectTransform canvasRect = labelObject.GetComponent<RectTransform>();
            canvasRect.sizeDelta = new Vector2(LabelWidth, LabelHeight);

            GameObject panel = new GameObject("Panel", typeof(RectTransform), typeof(Image), typeof(Outline));
            panel.transform.SetParent(labelObject.transform, false);
            RectTransform panelRect = panel.GetComponent<RectTransform>();
            Stretch(panelRect);
            Image panelImage = panel.GetComponent<Image>();
            panelImage.color = UIDesignTokens.LinenPanel;
            panelImage.raycastTarget = false;
            Outline outline = panel.GetComponent<Outline>();
            outline.effectColor = UIDesignTokens.AccentActive;
            outline.effectDistance = new Vector2(3f, -3f);

            Text title = CreateLabelText("IngredientName", panel.transform, data.ingredientName, 32, FontStyle.Bold);
            title.color = UIDesignTokens.AccentActive;
            title.alignment = TextAnchor.MiddleLeft;
            RectTransform titleRect = title.rectTransform;
            titleRect.anchorMin = new Vector2(0f, 0.56f);
            titleRect.anchorMax = Vector2.one;
            titleRect.offsetMin = new Vector2(20f, 0f);
            titleRect.offsetMax = new Vector2(-18f, -10f);

            string allergens = FormatAllergensIndonesian(data.allergens);
            Text details = CreateLabelText(
                "IngredientDetails",
                panel.transform,
                $"Estimasi {data.estimatedCalories} kkal\nAlergen: {allergens}",
                24,
                FontStyle.Normal);
            details.color = UIDesignTokens.InkPrimary;
            details.alignment = TextAnchor.MiddleLeft;
            RectTransform detailsRect = details.rectTransform;
            detailsRect.anchorMin = Vector2.zero;
            detailsRect.anchorMax = new Vector2(1f, 0.62f);
            detailsRect.offsetMin = new Vector2(20f, 10f);
            detailsRect.offsetMax = new Vector2(-18f, 0f);

            return labelObject.transform;
        }

        private LineRenderer CreateLine(int index)
        {
            GameObject lineObject = new GameObject($"IngredientLeaderLine_{index + 1}");
            lineObject.transform.SetParent(visualRoot.transform, false);
            LineRenderer line = lineObject.AddComponent<LineRenderer>();
            line.useWorldSpace = true;
            line.positionCount = 2;
            line.startWidth = 0.0018f;
            line.endWidth = 0.0014f;
            line.numCapVertices = 3;
            line.alignment = LineAlignment.View;
            line.sharedMaterial = lineMaterial != null ? lineMaterial : Canvas.GetDefaultCanvasMaterial();
            line.startColor = UIDesignTokens.AccentActive;
            line.endColor = UIDesignTokens.LinenPanel;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            return line;
        }

        private static Shader ResolveSafeCalloutShader()
        {
            string[] candidates =
            {
                "Sprites/Default",
                "Universal Render Pipeline/Unlit",
                "UI/Default",
                "Unlit/Color",
                "Universal Render Pipeline/Lit",
                "Standard"
            };
            foreach (string shaderName in candidates)
            {
                Shader s = Shader.Find(shaderName);
                if (s != null) return s;
            }
            return null;
        }

        private static string FormatAllergensIndonesian(AllergenType allergens)
        {
            if (allergens == AllergenType.None) return "Bebas alergen utama";
            var items = new List<string>();
            if ((allergens & AllergenType.Gluten) != 0) items.Add("Gluten");
            if ((allergens & AllergenType.Dairy) != 0) items.Add("Susu");
            if ((allergens & AllergenType.Nuts) != 0) items.Add("Kacang");
            if ((allergens & AllergenType.Seafood) != 0) items.Add("Seafood");
            if ((allergens & AllergenType.Eggs) != 0) items.Add("Telur");
            return items.Count == 0 ? "Bebas alergen utama" : string.Join(", ", items);
        }

        private Text CreateLabelText(string objectName, Transform parent, string value, int fontSize, FontStyle style)
        {
            GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(parent, false);

            Text text = textObject.GetComponent<Text>();
            text.text = value;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.fontStyle = style;
            text.supportRichText = false;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            return text;
        }

        private void GetHotspotPosition(int index, Vector3 center, Vector3 extents, out Vector3 hotspot)
        {
            switch (index % 3)
            {
                case 0:
                    hotspot = center + new Vector3(-extents.x * 0.5f, extents.y * 0.1f, -extents.z * 0.65f);
                    break;
                case 1:
                    hotspot = center + new Vector3(extents.x * 0.5f, extents.y * 0.05f, -extents.z * 0.65f);
                    break;
                default:
                    hotspot = center + new Vector3(0f, extents.y * 0.55f, -extents.z * 0.5f);
                    break;
            }
        }

        private Vector2 GetLabelOffset(int index)
        {
            Vector2 offset;
            switch (index % 3)
            {
                case 0:
                    offset = new Vector2(-1f, 0f);
                    break;
                case 1:
                    offset = new Vector2(1f, 0f);
                    break;
                default:
                    offset = new Vector2(0f, 1f);
                    break;
            }

            if (index >= 3) offset.y -= index / 3;
            return offset;
        }

        private Bounds CalculateModelBounds()
        {
            Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
            Bounds localBounds = new Bounds(Vector3.zero, new Vector3(0.2f, 0.1f, 0.2f));
            bool hasBounds = false;

            foreach (Renderer modelRenderer in renderers)
            {
                if (visualRoot != null && modelRenderer.transform.IsChildOf(visualRoot.transform)) continue;

                Bounds worldBounds = modelRenderer.bounds;
                for (int x = -1; x <= 1; x += 2)
                {
                    for (int y = -1; y <= 1; y += 2)
                    {
                        for (int z = -1; z <= 1; z += 2)
                        {
                            Vector3 worldCorner = worldBounds.center + Vector3.Scale(worldBounds.extents, new Vector3(x, y, z));
                            Vector3 localCorner = transform.InverseTransformPoint(worldCorner);
                            if (!hasBounds)
                            {
                                localBounds = new Bounds(localCorner, Vector3.zero);
                                hasBounds = true;
                            }
                            else
                            {
                                localBounds.Encapsulate(localCorner);
                            }
                        }
                    }
                }
            }

            return localBounds;
        }

        private Material CreateMaterial(Shader shader, Color color)
        {
            Material material = shader != null
                ? new Material(shader)
                : new Material(Canvas.GetDefaultCanvasMaterial());
            material.color = color;
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            return material;
        }

        private void ClearCallouts()
        {
            if (visualRoot != null)
            {
                Destroy(visualRoot);
                visualRoot = null;
            }

            callouts.Clear();
            if (pinMaterial != null)
            {
                Destroy(pinMaterial);
                pinMaterial = null;
            }
            if (lineMaterial != null)
            {
                Destroy(lineMaterial);
                lineMaterial = null;
            }
        }

        private void LateUpdate()
        {
            UpdateCalloutPositions();
        }

        private void UpdateCalloutPositions()
        {
            if (visualRoot == null || !visualRoot.activeInHierarchy) return;
            if (targetCamera == null) targetCamera = Camera.main;
            if (targetCamera == null) return;

            Vector3 centerWorld = transform.TransformPoint(modelBounds.center);
            Vector3 towardCamera = targetCamera.transform.position - centerWorld;
            if (towardCamera.sqrMagnitude < 0.0001f) towardCamera = -targetCamera.transform.forward;
            towardCamera.Normalize();
            Vector3 absoluteScale = new Vector3(
                Mathf.Abs(transform.lossyScale.x),
                Mathf.Abs(transform.lossyScale.y),
                Mathf.Abs(transform.lossyScale.z));
            float modelRadius = Vector3.Scale(modelBounds.extents, absoluteScale).magnitude;
            float frontDistance = modelRadius + 0.018f;

            foreach (CalloutVisual callout in callouts)
            {
                if (callout.labelCanvas != null && callout.labelCanvas.worldCamera == null)
                {
                    callout.labelCanvas.worldCamera = targetCamera;
                }
                float halfWidth = LabelWidth * callout.label.lossyScale.x * 0.5f;
                float halfHeight = LabelHeight * callout.label.lossyScale.y * 0.5f;
                float horizontalOffset = modelRadius * 0.18f + halfWidth + 0.014f;
                float verticalOffset = modelRadius * 0.15f + halfHeight + 0.014f;
                callout.label.position = centerWorld
                    + targetCamera.transform.right * (callout.labelOffset.x * horizontalOffset)
                    + targetCamera.transform.up * (callout.labelOffset.y * verticalOffset)
                    + towardCamera * frontDistance;
                callout.label.rotation = targetCamera.transform.rotation;
                ClampLabelToFrame(callout.label, targetCamera, halfWidth, halfHeight);

                Vector3 towardHotspot = callout.label.InverseTransformDirection(
                    callout.hotspot.position - callout.label.position);
                Vector3 edgeOffset;
                if (Mathf.Abs(towardHotspot.x) / halfWidth > Mathf.Abs(towardHotspot.y) / halfHeight)
                {
                    edgeOffset = callout.label.right * (towardHotspot.x >= 0f ? halfWidth : -halfWidth);
                }
                else
                {
                    edgeOffset = callout.label.up * (towardHotspot.y >= 0f ? halfHeight : -halfHeight);
                }

                callout.line.SetPosition(0, callout.hotspot.position);
                callout.line.SetPosition(1, callout.label.position + edgeOffset);
            }
        }

        private void ClampLabelToFrame(Transform label, Camera camera, float halfWidth, float halfHeight)
        {
            Vector3 viewportPosition = camera.WorldToViewportPoint(label.position);
            if (viewportPosition.z <= camera.nearClipPlane) return;

            Vector3 viewportRight = camera.WorldToViewportPoint(label.position + label.right * halfWidth);
            Vector3 viewportUp = camera.WorldToViewportPoint(label.position + label.up * halfHeight);
            float halfViewportWidth = Mathf.Abs(viewportRight.x - viewportPosition.x);
            float halfViewportHeight = Mathf.Abs(viewportUp.y - viewportPosition.y);
            const float edgeMargin = 0.025f;

            float minX = halfViewportWidth + edgeMargin;
            float maxX = 1f - halfViewportWidth - edgeMargin;
            float minY = halfViewportHeight + edgeMargin;
            float maxY = 1f - halfViewportHeight - edgeMargin;
            viewportPosition.x = minX > maxX ? 0.5f : Mathf.Clamp(viewportPosition.x, minX, maxX);
            viewportPosition.y = minY > maxY ? 0.5f : Mathf.Clamp(viewportPosition.y, minY, maxY);
            label.position = camera.ViewportToWorldPoint(viewportPosition);
        }

        private void Stretch(RectTransform rectTransform)
        {
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
        }

        private void OnDestroy()
        {
            if (pinMaterial != null) Destroy(pinMaterial);
            if (lineMaterial != null) Destroy(lineMaterial);
        }
    }
}
