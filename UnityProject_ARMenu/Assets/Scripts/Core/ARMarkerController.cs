using System.Collections.Generic;
using UnityEngine;
using ARMenu.Data;
using ARMenu.Interaction;
using ARMenu.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace ARMenu.Core
{
    public class ARMarkerController : MonoBehaviour
    {
        public static ARMarkerController Instance { get; private set; }

        [Header("References")]
        [SerializeField] private ARTouchGestureController gestureController;
        [SerializeField] private UIOverlayManager uiManager;
        [SerializeField] private MenuPreviewStageController stageController;
        [SerializeField] private StageIngredientOverlay stageIngredientOverlay;
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private Transform tableSurfaceTransform;

        [Header("Registered Food Model Targets (10 Menus)")]
        [SerializeField] private List<GameObject> food3DModels = new List<GameObject>();

        [Header("Simulation & Testing Mode")]
        [Tooltip("Aktifkan mode simulasi untuk pengujian di Editor / PC tanpa perlu print kartu fisik")]
        [SerializeField] private bool enableSimulationMode = true;

        [Header("Camera Framing Presets")]
        [SerializeField] private Vector3 homeShowcaseCamPos = new Vector3(-0.10f, 0.18f, -0.30f);
        [SerializeField] private Vector3 homeShowcaseLookAt = new Vector3(-0.07f, 0.03f, 0f);
        [SerializeField] private Vector3 arStageCamPos = new Vector3(0.0f, 0.21f, -0.34f);
        [SerializeField] private Vector3 arStageLookAt = new Vector3(0.0f, 0.032f, 0f);

        private MenuItemData currentActiveMenu;
        private GameObject currentActiveModel;
        private bool isARModeActive = false;
        private bool isHomeShowcaseActive = false;
        private bool ingredientCalloutsEnabled;
        private float showcaseSpinSpeed = 16f;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            EnsureProceduralMenuModels();
        }

        private void Start()
        {
            if (cameraTransform == null && Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
            }
            ApplyWarmStudioLightingAndStageFraming();
        }

        private void ApplyWarmStudioLightingAndStageFraming()
        {
            // Enforce centered stage camera framing so full 22cm plate stays clear of side panels
            arStageCamPos = new Vector3(0.0f, 0.21f, -0.34f);
            arStageLookAt = new Vector3(0.0f, 0.032f, 0f);

            // Warm ambient light to soften harsh shadows under the plate
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.32f, 0.29f, 0.26f, 1f);

            Light[] sceneLights = FindObjectsByType<Light>();
            foreach (Light lightItem in sceneLights)
            {
                if (lightItem.type != LightType.Directional) continue;
                if (lightItem.shadows != LightShadows.None || lightItem.name.Contains("Key"))
                {
                    // Matikan realtime shadow pada mobile untuk menjaga 60 FPS pada perangkat low-end
                    lightItem.shadows = Application.isMobilePlatform ? LightShadows.None : LightShadows.Soft;
                    lightItem.shadowStrength = 0.38f;
                    lightItem.intensity = 1.30f;
                    lightItem.color = new Color(1.0f, 0.96f, 0.90f);
                }
                else
                {
                    lightItem.intensity = 0.50f;
                    lightItem.color = new Color(0.95f, 0.91f, 0.85f);
                }
            }

            // Keep circular tabletop comfortably framed inside open center area between side panels
            if (tableSurfaceTransform != null)
            {
                tableSurfaceTransform.localScale = new Vector3(0.34f, 0.005f, 0.34f);
            }
        }

        private void EnsureProceduralMenuModels()
        {
            if (food3DModels == null)
            {
                food3DModels = new List<GameObject>();
            }

            while (food3DModels.Count < 10)
            {
                food3DModels.Add(null);
            }

            Transform modelParent = null;
            foreach (GameObject model in food3DModels)
            {
                if (model != null && model.transform.parent != null)
                {
                    modelParent = model.transform.parent;
                    break;
                }
            }

            if (modelParent == null)
            {
                GameObject anchorObject = GameObject.Find("AR_FoodAnchor");
                if (anchorObject == null)
                {
                    anchorObject = new GameObject("AR_FoodAnchor");
                }
                modelParent = anchorObject.transform;
            }

            for (int i = 1; i < 10; i++)
            {
                if (food3DModels[i] != null) continue;

                food3DModels[i] = ProceduralMenuModelFactory.CreateMissingMenuModel(i, modelParent);
            }
        }

        private void OnDestroy()
        {
            if (Instance != this) return;
            Instance = null;
            ProceduralMenuModelFactory.ReleaseMaterials();
        }

        private void Update()
        {
            if (isHomeShowcaseActive && currentActiveModel != null && currentActiveModel.activeSelf)
            {
                currentActiveModel.transform.Rotate(Vector3.up, showcaseSpinSpeed * Time.deltaTime, Space.World);
            }

            if (cameraTransform != null)
            {
                Vector3 targetPos;
                Vector3 targetLook;
                if (isHomeShowcaseActive)
                {
                    if (Screen.height > Screen.width)
                    {
                        // Portrait Beranda: pusatkan burger + kentang utuh di area terbuka ATAS kartu putih
                        float aspect = Mathf.Max(0.4f, (float)Screen.width / Mathf.Max(1, Screen.height));
                        float vFovRad = 42f * Mathf.Deg2Rad;
                        float hFovRad = 2f * Mathf.Atan(Mathf.Tan(vFovRad * 0.5f) * aspect);
                        float dist = (0.145f / Mathf.Max(0.15f, Mathf.Sin(hFovRad * 0.5f))) * 1.18f;
                        targetLook = new Vector3(0.0f, -0.085f, 0.0f);
                        targetPos = targetLook + new Vector3(0.0f, dist * 0.42f, -dist * 0.91f);
                    }
                    else
                    {
                        targetPos = homeShowcaseCamPos;
                        targetLook = homeShowcaseLookAt;
                    }
                }
                else
                {
                    targetPos = arStageCamPos;
                    targetLook = arStageLookAt;
                }
                cameraTransform.position = Vector3.Lerp(cameraTransform.position, targetPos, Time.deltaTime * 6f);
                Quaternion targetRot = Quaternion.LookRotation(targetLook - cameraTransform.position);
                cameraTransform.rotation = Quaternion.Slerp(cameraTransform.rotation, targetRot, Time.deltaTime * 6f);
            }

            if (!enableSimulationMode || !isARModeActive) return;

            // Keyboard shortcut 1 to 0 for 10 markers (desktop)
            for (int i = 0; i < 10; i++)
            {
                if (WasDigitKeyPressed(i))
                {
                    SimulateMarkerScan(i);
                }
            }

            if (WasBackOrEscapePressed())
            {
                // Tombol Back / Escape ditangani terpusat oleh UIOverlayManager agar urutan Android Back konsisten
                if (uiManager == null)
                {
                    OnMarkerLost();
                }
            }
        }

        private bool WasDigitKeyPressed(int index)
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                Key key = index == 9 ? Key.Digit0 : (Key)((int)Key.Digit1 + index);
                if (keyboard[key].wasPressedThisFrame) return true;
            }
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            KeyCode legacyKey = index == 9 ? KeyCode.Alpha0 : (KeyCode)((int)KeyCode.Alpha1 + index);
            if (Input.GetKeyDown(legacyKey)) return true;
#endif
            return false;
        }

        private bool WasBackOrEscapePressed()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && (keyboard.escapeKey.wasPressedThisFrame || keyboard.backspaceKey.wasPressedThisFrame))
            {
                return true;
            }
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Backspace))
            {
                return true;
            }
#endif
            return false;
        }

        /// <summary>
        /// Mengaktifkan panggung 3D Showcase di layar Home Dashboard (Burger berputar pelan di sisi kanan).
        /// </summary>
        public void SetShowcaseMode(bool enabled)
        {
            isHomeShowcaseActive = enabled;
            if (enabled)
            {
                SetIngredientCalloutsEnabled(false);
                isARModeActive = false;
                if (gestureController != null) gestureController.ClearTarget();
                if (stageController != null)
                {
                    stageController.ClearCurrentModel(false);
                    stageController.SetStageActive(false);
                }
                if (stageIngredientOverlay != null) stageIngredientOverlay.Clear();
                HideAllModels();

                if (food3DModels.Count > 0 && food3DModels[0] != null)
                {
                    currentActiveModel = food3DModels[0];
                    currentActiveModel.SetActive(true);
                    MenuPreviewStageController.SetLayerRecursively(currentActiveModel, 0);
                    currentActiveModel.transform.localRotation = Quaternion.identity;
                    currentActiveModel.transform.localScale = Vector3.one;
                }
                if (tableSurfaceTransform != null)
                {
                    MenuPreviewStageController.SetLayerRecursively(tableSurfaceTransform.gameObject, 0);
                    tableSurfaceTransform.position = new Vector3(0f, -0.005f, 0f);
                    tableSurfaceTransform.localScale = new Vector3(0.34f, 0.005f, 0.34f);
                    tableSurfaceTransform.gameObject.SetActive(true);
                }
            }
        }

        public void SetARModeActive(bool active)
        {
            isARModeActive = active;
            if (active)
            {
                isHomeShowcaseActive = false;
                HideAllModels();
                if (stageController != null) stageController.SetStageActive(true);
            }
            else
            {
                OnMarkerLost();
            }
        }

        public int GetLoadedModelCount()
        {
            if (food3DModels == null) return 0;
            int count = 0;
            foreach (var model in food3DModels)
            {
                if (model != null) count++;
            }
            return count;
        }

        public bool HasModelForIndex(int index)
        {
            return index >= 0 && index < food3DModels.Count && food3DModels[index] != null;
        }

        public void SimulateMarkerScan(int index)
        {
            if (MenuDatabase.Instance == null || MenuDatabase.Instance.AllMenus == null) return;
            if (index < 0 || index >= MenuDatabase.Instance.AllMenus.Count) return;

            isHomeShowcaseActive = false;
            isARModeActive = true;
            MenuItemData selected = MenuDatabase.Instance.AllMenus[index];
            OnMarkerDetected(selected.markerTargetName);
        }

        public void SetFoodModels(List<GameObject> models)
        {
            food3DModels = models ?? new List<GameObject>();
        }

        public void SetIngredientCalloutsEnabled(bool enabled)
        {
            ingredientCalloutsEnabled = enabled;
            if (stageIngredientOverlay != null)
            {
                stageIngredientOverlay.SetOverlayEnabled(enabled);
                return;
            }

            if (currentActiveModel == null || currentActiveMenu == null) return;

            IngredientCalloutController calloutController =
                currentActiveModel.GetComponent<IngredientCalloutController>();
            if (calloutController == null && enabled)
            {
                calloutController = currentActiveModel.AddComponent<IngredientCalloutController>();
            }

            if (calloutController != null)
            {
                calloutController.Configure(
                    currentActiveMenu,
                    cameraTransform != null ? cameraTransform.GetComponent<Camera>() : Camera.main,
                    enabled);
            }
        }

        /// <summary>
        /// Dipanggil oleh Vuforia/WebAR Event Handler atau Simulator saat Marker terdeteksi
        /// </summary>
        public void OnMarkerDetected(string markerName)
        {
            if (MenuDatabase.Instance == null) return;

            MenuItemData data = MenuDatabase.Instance.GetMenuByMarkerName(markerName);
            if (data == null)
            {
                Debug.LogWarning($"[ARMarkerController] Marker tidak terdaftar: {markerName}");
                return;
            }

            isHomeShowcaseActive = false;
            currentActiveMenu = data;
            currentActiveModel = null;
            HideAllModels();

            bool has3DModel = false;
            int index = MenuDatabase.Instance.AllMenus.IndexOf(data);
            if (stageController != null && index >= 0 && index < food3DModels.Count && food3DModels[index] != null)
            {
                stageController.SetStageActive(true);
                GameObject rawClone = Instantiate(food3DModels[index]);
                rawClone.name = food3DModels[index].name + "_PreviewInstance";
                currentActiveModel = stageController.MountAndNormalizeModel(rawClone, data);
                has3DModel = currentActiveModel != null;

                if (has3DModel && gestureController != null)
                {
                    gestureController.SetTarget(
                        currentActiveModel.transform,
                        Vector3.one,
                        Quaternion.identity);
                }

                if (stageIngredientOverlay != null)
                {
                    stageIngredientOverlay.Configure(data, stageController, ingredientCalloutsEnabled);
                }
            }
            else if (index >= 0 && index < food3DModels.Count && food3DModels[index] != null)
            {
                currentActiveModel = food3DModels[index];
                currentActiveModel.SetActive(true);
                currentActiveModel.transform.localRotation = Quaternion.identity;
                currentActiveModel.transform.localScale = data.defaultScale;
                has3DModel = true;

                if (gestureController != null)
                {
                    gestureController.SetTarget(
                        currentActiveModel.transform,
                        data.defaultScale,
                        Quaternion.identity
                    );
                }

                SetIngredientCalloutsEnabled(ingredientCalloutsEnabled);
            }
            else if (gestureController != null)
            {
                gestureController.ClearTarget();
            }

            if (uiManager != null)
            {
                uiManager.DisplayMenuInfo(data, has3DModel);
                string statusMsg = $"{data.id} · {data.menuName}";
                uiManager.SetTrackingStatus(has3DModel, statusMsg);
            }

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayMarkerDetectedSound();
            }
        }

        /// <summary>
        /// Dipanggil saat marker keluar dari jangkauan kamera atau user menutup preview
        /// </summary>
        public void OnMarkerLost()
        {
            HideAllModels();
            if (stageController != null)
            {
                stageController.ClearCurrentModel(true);
            }
            if (stageIngredientOverlay != null)
            {
                stageIngredientOverlay.Clear();
            }
            currentActiveMenu = null;
            currentActiveModel = null;
            ingredientCalloutsEnabled = false;

            if (gestureController != null)
            {
                gestureController.ClearTarget();
            }

            if (uiManager != null)
            {
                uiManager.HideMenuInfo();
                uiManager.SetTrackingStatus(false, "Pilih hidangan di panel kiri atau pindai kartu AR");
            }
        }

        public void HideAllModels()
        {
            foreach (var model in food3DModels)
            {
                if (model != null)
                {
                    model.SetActive(false);
                }
            }
        }

        public MenuItemData GetCurrentActiveMenu()
        {
            return currentActiveMenu;
        }

        public void ResetCurrentModelView()
        {
            if (gestureController != null)
            {
                gestureController.ResetTransform();
            }
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayResetSound();
            }
        }
    }
}
