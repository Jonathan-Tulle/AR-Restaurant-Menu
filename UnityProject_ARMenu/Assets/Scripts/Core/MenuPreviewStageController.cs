using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ARMenu.Data;

namespace ARMenu.Core
{
    /// <summary>
    /// Mengelola viewport 3D Stage menggunakan RenderTexture + RawImage dan kamera khusus layer "MenuPreview".
    /// Menangani normalisasi ukuran model (Bounds -> targetSize), auto-fit kamera dari FOV & aspect Stage,
    /// batas zoom relatif terhadap radius bounds, serta lifecycle/cleanup memori.
    /// </summary>
    public class MenuPreviewStageController : MonoBehaviour
    {
        public const string PreviewLayerName = "MenuPreview";
        public const int FallbackPreviewLayer = 8;

        [Header("Stage Viewport References")]
        [SerializeField] private Camera previewCamera;
        [SerializeField] private RawImage stageRawImage;
        [SerializeField] private RectTransform stageRectTransform;
        [SerializeField] private Transform modelAnchorRoot;
        [SerializeField] private Transform tabletopTransform;

        [Header("Normalization & Camera Auto-Fit")]
        [Tooltip("Dimensi maksimum model setelah dinormalisasi (dalam satuan Unity).")]
        [SerializeField] private float targetSize = 1.0f;
        [Tooltip("Margin jarak kamera standar terhadap radius bounds model.")]
        [SerializeField] private float defaultFitMargin = 1.42f;
        [Tooltip("Margin tambahan untuk model tinggi (minuman) agar topping atas tidak terpotong.")]
        [SerializeField] private float tallModelFitMargin = 1.58f;
        [SerializeField] private float minZoomDistanceFactor = 0.65f;
        [SerializeField] private float maxZoomDistanceFactor = 1.85f;
        [SerializeField] private float cameraElevationDegrees = 24f;

        private RenderTexture stageRenderTexture;
        private int lastRtWidth = -1;
        private int lastRtHeight = -1;
        private int previewLayerIndex = FallbackPreviewLayer;

        private GameObject activeNormalizedRoot;
        private readonly List<Transform> activeIngredientAnchors = new List<Transform>();
        private Bounds normalizedWorldBounds = new Bounds(Vector3.zero, Vector3.one);
        private float currentFitDistance = 2.0f;
        private float currentZoomDistance = 2.0f;
        private float targetZoomDistance = 2.0f;
        private Vector3 currentLookTarget = new Vector3(0f, 0.25f, 0f);
        private bool isStageVisible;

        public Camera PreviewCamera => previewCamera;
        public RectTransform StageRect => stageRectTransform;
        public GameObject ActiveModelRoot => activeNormalizedRoot;
        public IReadOnlyList<Transform> ActiveIngredientAnchors => activeIngredientAnchors;
        public Bounds NormalizedBounds => normalizedWorldBounds;
        public float FitDistance => currentFitDistance;
        public float MinZoomDistance => currentFitDistance * minZoomDistanceFactor;
        public float MaxZoomDistance => currentFitDistance * maxZoomDistanceFactor;
        public int PreviewLayer => previewLayerIndex;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            ResolvePreviewLayer();
            ConfigurePreviewCamera();
        }

        private void OnDestroy()
        {
            ClearCurrentModel(false);
            ReleaseRenderTexture();
        }

        private void LateUpdate()
        {
            if (!isStageVisible || previewCamera == null || stageRectTransform == null) return;

            SyncRenderTextureToStage();

            // Smooth zoom interpolation (zero GC alloc)
            if (Mathf.Abs(currentZoomDistance - targetZoomDistance) > 0.0005f)
            {
                currentZoomDistance = Mathf.Lerp(currentZoomDistance, targetZoomDistance, Time.deltaTime * 12f);
                ApplyCameraTransform(currentZoomDistance);
            }
        }

        public void SetStageActive(bool active)
        {
            isStageVisible = active;
            if (previewCamera != null)
            {
                previewCamera.enabled = active;
            }
            if (stageRawImage != null)
            {
                stageRawImage.gameObject.SetActive(active);
            }
            if (active)
            {
                SyncRenderTextureToStage();
                ApplyCameraTransform(currentZoomDistance);
            }
        }

        public void ForceRefreshViewport()
        {
            if (!isStageVisible) return;
            SyncRenderTextureToStage();
            if (activeNormalizedRoot != null)
            {
                ComputeCameraFit(normalizedWorldBounds, false);
            }
        }

        /// <summary>
        /// Memasang model baru ke Stage, menormalisasi pivot & ukuran ke targetSize,
        /// membuat anchor Transform untuk setiap bahan, dan menghitung jarak kamera optimal.
        /// </summary>
        public GameObject MountAndNormalizeModel(GameObject rawModelInstance, MenuItemData menuData)
        {
            ClearCurrentModel(false);

            if (rawModelInstance == null) return null;

            ResolvePreviewLayer();
            ConfigurePreviewCamera();
            SyncRenderTextureToStage();

            // Buat root wrapper di anchor meja agar rotasi & pivot selalu bersih di pusat model
            GameObject wrapper = new GameObject($"NormalizedPreview_{(menuData != null ? menuData.id : "Dish")}");
            Transform parent = modelAnchorRoot != null ? modelAnchorRoot : transform;
            wrapper.transform.SetParent(parent, false);
            wrapper.transform.localPosition = Vector3.zero;
            wrapper.transform.localRotation = Quaternion.identity;
            wrapper.transform.localScale = Vector3.one;

            rawModelInstance.transform.SetParent(wrapper.transform, false);
            rawModelInstance.transform.localPosition = Vector3.zero;
            rawModelInstance.transform.localRotation = Quaternion.identity;
            rawModelInstance.transform.localScale = Vector3.one;
            rawModelInstance.SetActive(true);

            // Buat anchor Transform sebagai child rawModelInstance SEBELUM normalisasi agar ikut terskala & terpusat
            activeIngredientAnchors.Clear();
            if (menuData != null && menuData.ingredientCallouts != null)
            {
                for (int i = 0; i < menuData.ingredientCallouts.Count; i++)
                {
                    IngredientCalloutData callout = menuData.ingredientCallouts[i];
                    GameObject anchorObj = new GameObject($"IngredientAnchor_{i + 1}");
                    anchorObj.transform.SetParent(rawModelInstance.transform, false);
                    anchorObj.transform.localPosition = callout != null ? callout.localPosition : Vector3.zero;
                    activeIngredientAnchors.Add(anchorObj.transform);
                }
            }

            // 1. Hitung bounds gabungan seluruh Renderer (Encapsulate)
            Bounds rawBounds = ComputeCombinedWorldBounds(rawModelInstance);
            float maxExtent = Mathf.Max(rawBounds.size.x, Mathf.Max(rawBounds.size.y, rawBounds.size.z));
            float uniformScale = maxExtent > 0.0001f ? (targetSize / maxExtent) : 1f;

            // 2. Pusatkan X & Z ke tengah bounds, sejajarkan dasar (min.y) ke y = 0 (permukaan meja)
            rawModelInstance.transform.localScale = Vector3.one * uniformScale;
            Vector3 scaledCenterOffset = new Vector3(
                -rawBounds.center.x * uniformScale,
                -rawBounds.min.y * uniformScale,
                -rawBounds.center.z * uniformScale);
            rawModelInstance.transform.localPosition = scaledCenterOffset;

            // 3. Pindahkan seluruh hierarchy model & meja ke layer MenuPreview
            SetLayerRecursively(wrapper, previewLayerIndex);
            if (tabletopTransform != null)
            {
                SetLayerRecursively(tabletopTransform.gameObject, previewLayerIndex);
                // Sesuaikan ukuran alas meja proporsional dengan targetSize agar tidak terpotong
                float tableDiameter = targetSize * 1.38f;
                tabletopTransform.position = new Vector3(0f, -0.02f, 0f);
                tabletopTransform.localScale = new Vector3(tableDiameter, 0.02f, tableDiameter);
                tabletopTransform.gameObject.SetActive(true);
            }

            activeNormalizedRoot = wrapper;

            // 4. Hitung bounds final pasca-normalisasi & auto-fit kamera berdasarkan FOV & aspect Stage
            normalizedWorldBounds = ComputeCombinedWorldBounds(wrapper);
            ComputeCameraFit(normalizedWorldBounds, true);

            return activeNormalizedRoot;
        }

        public void AdjustZoomByDelta(float normalizedDelta)
        {
            if (activeNormalizedRoot == null) return;
            float range = MaxZoomDistance - MinZoomDistance;
            targetZoomDistance = Mathf.Clamp(targetZoomDistance - normalizedDelta * range * 0.45f, MinZoomDistance, MaxZoomDistance);
        }

        public void ResetZoomAndCamera()
        {
            if (activeNormalizedRoot == null) return;
            ComputeCameraFit(normalizedWorldBounds, true);
        }

        public void ClearCurrentModel(bool unloadUnusedAssets)
        {
            activeIngredientAnchors.Clear();
            if (activeNormalizedRoot != null)
            {
                Destroy(activeNormalizedRoot);
                activeNormalizedRoot = null;
            }
            if (unloadUnusedAssets)
            {
                ProceduralMenuModelFactory.ReleaseMaterials();
                Resources.UnloadUnusedAssets();
            }
        }

        private void ComputeCameraFit(Bounds bounds, bool snapImmediately)
        {
            if (previewCamera == null) return;

            float aspect = previewCamera.aspect;
            if (stageRenderTexture != null && stageRenderTexture.height > 0)
            {
                aspect = (float)stageRenderTexture.width / stageRenderTexture.height;
                previewCamera.aspect = aspect;
            }

            float radius = Mathf.Max(0.15f, bounds.extents.magnitude);
            float vFovRad = previewCamera.fieldOfView * Mathf.Deg2Rad;
            float hFovRad = 2f * Mathf.Atan(Mathf.Tan(vFovRad * 0.5f) * Mathf.Max(0.25f, aspect));
            float limitingFovRad = Mathf.Min(vFovRad, hFovRad);

            bool isTallModel = bounds.size.y > Mathf.Max(bounds.size.x, bounds.size.z) * 1.12f;
            float margin = isTallModel ? tallModelFitMargin : defaultFitMargin;

            float sinHalf = Mathf.Max(0.15f, Mathf.Sin(limitingFovRad * 0.5f));
            currentFitDistance = (radius / sinHalf) * margin;

            // Untuk model tinggi (minuman), naikkan sedikit titik tatap agar topping atas punya ruang aman
            float yBias = isTallModel ? bounds.size.y * 0.06f : 0f;
            currentLookTarget = new Vector3(bounds.center.x, bounds.center.y + yBias, bounds.center.z);

            if (snapImmediately)
            {
                currentZoomDistance = currentFitDistance;
                targetZoomDistance = currentFitDistance;
                ApplyCameraTransform(currentZoomDistance);
            }
            else
            {
                targetZoomDistance = Mathf.Clamp(targetZoomDistance, MinZoomDistance, MaxZoomDistance);
                ApplyCameraTransform(currentZoomDistance);
            }
        }

        private void ApplyCameraTransform(float distance)
        {
            if (previewCamera == null) return;
            float elevRad = cameraElevationDegrees * Mathf.Deg2Rad;
            Vector3 offset = new Vector3(
                0f,
                Mathf.Sin(elevRad) * distance,
                -Mathf.Cos(elevRad) * distance);
            previewCamera.transform.position = currentLookTarget + offset;
            previewCamera.transform.LookAt(currentLookTarget);
        }

        private void SyncRenderTextureToStage()
        {
            if (stageRectTransform == null || previewCamera == null || stageRawImage == null) return;

            Rect pixelRect = RectTransformUtility.PixelAdjustRect(stageRectTransform, stageRawImage.canvas);
            Canvas rootCanvas = stageRawImage.canvas != null ? stageRawImage.canvas.rootCanvas : null;
            float scaleFactor = rootCanvas != null ? rootCanvas.scaleFactor : 1f;

            int maxDim = Application.isMobilePlatform ? 1024 : 1600;
            int maxW = Mathf.Min(maxDim, Mathf.Max(256, Screen.width));
            int maxH = Mathf.Min(maxDim, Mathf.Max(256, Screen.height));
            int targetW = Mathf.Clamp(Mathf.RoundToInt(Mathf.Abs(pixelRect.width) * scaleFactor), 256, maxW);
            int targetH = Mathf.Clamp(Mathf.RoundToInt(Mathf.Abs(pixelRect.height) * scaleFactor), 256, maxH);

            if (stageRenderTexture != null && Mathf.Abs(targetW - lastRtWidth) <= 2 && Mathf.Abs(targetH - lastRtHeight) <= 2)
            {
                return;
            }

            ReleaseRenderTexture();

            stageRenderTexture = new RenderTexture(targetW, targetH, 24, RenderTextureFormat.ARGB32)
            {
                name = "MenuPreviewStage_RT",
                antiAliasing = Application.isMobilePlatform ? 1 : 2,
                useMipMap = false,
                autoGenerateMips = false,
                filterMode = FilterMode.Bilinear
            };
            stageRenderTexture.Create();

            lastRtWidth = targetW;
            lastRtHeight = targetH;

            previewCamera.targetTexture = stageRenderTexture;
            previewCamera.aspect = (float)targetW / targetH;
            stageRawImage.texture = stageRenderTexture;
            stageRawImage.uvRect = new Rect(0f, 0f, 1f, 1f);

            if (activeNormalizedRoot != null)
            {
                ComputeCameraFit(normalizedWorldBounds, false);
            }
        }

        private void ReleaseRenderTexture()
        {
            if (previewCamera != null && previewCamera.targetTexture == stageRenderTexture)
            {
                previewCamera.targetTexture = null;
            }
            if (stageRawImage != null && stageRawImage.texture == stageRenderTexture)
            {
                stageRawImage.texture = null;
            }
            if (stageRenderTexture != null)
            {
                stageRenderTexture.Release();
                Destroy(stageRenderTexture);
                stageRenderTexture = null;
            }
            lastRtWidth = -1;
            lastRtHeight = -1;
        }

        private void ResolvePreviewLayer()
        {
            int namedLayer = LayerMask.NameToLayer(PreviewLayerName);
            previewLayerIndex = namedLayer >= 0 ? namedLayer : FallbackPreviewLayer;
        }

        private void ConfigurePreviewCamera()
        {
            if (previewCamera == null) return;
            previewCamera.clearFlags = CameraClearFlags.SolidColor;
            previewCamera.backgroundColor = new Color(0.118f, 0.106f, 0.094f, 1f);
            previewCamera.cullingMask = 1 << previewLayerIndex;
            previewCamera.nearClipPlane = 0.05f;
            previewCamera.farClipPlane = 30f;
            previewCamera.fieldOfView = 38f;
        }

        public static void SetLayerRecursively(GameObject obj, int layer)
        {
            if (obj == null) return;
            obj.layer = layer;
            Transform t = obj.transform;
            int childCount = t.childCount;
            for (int i = 0; i < childCount; i++)
            {
                SetLayerRecursively(t.GetChild(i).gameObject, layer);
            }
        }

        private static Bounds ComputeCombinedWorldBounds(GameObject root)
        {
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            bool hasBounds = false;
            Bounds combined = new Bounds(root.transform.position, Vector3.one * 0.2f);
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer r = renderers[i];
                if (r == null) continue;
                if (!hasBounds)
                {
                    combined = r.bounds;
                    hasBounds = true;
                }
                else
                {
                    combined.Encapsulate(r.bounds);
                }
            }
            return combined;
        }
    }
}
