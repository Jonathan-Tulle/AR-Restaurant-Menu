using System;
using System.Collections.Generic;
using System.IO;
using ARMenu.Data;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace ARMenu.Editor
{
    public static class ARMarkerCardGenerator
    {
        private const int ImageWidth = 600;
        private const int ImageHeight = 800;
        private const int FiducialModuleSize = 10;

        private static readonly Color32 Ink = new Color32(15, 17, 20, 255);
        private static readonly Color32 Gold = new Color32(198, 155, 73, 255);
        private static readonly Color32 MutedGold = new Color32(105, 78, 35, 255);
        private static readonly Color32 FiducialBlack = new Color32(5, 6, 8, 255);
        private static readonly Color32 FiducialWhite = new Color32(255, 255, 255, 255);

        [MenuItem("ARMenu/Generate 10 Marker Cards (PNG)")]
        private static void GenerateMarkerCards()
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null)
            {
                Debug.LogError("[ARMenu] Built-in LegacyRuntime.ttf font could not be loaded; no marker cards were generated.");
                return;
            }

            List<MenuItemData> catalog = GetCatalog();
            MenuItemData[] cards = new MenuItemData[10];
            for (int i = 0; i < cards.Length; i++)
            {
                string id = $"MKR-{i + 1:00}";
                cards[i] = catalog.Find(menu => menu != null && menu.id == id);
                if (cards[i] == null)
                {
                    Debug.LogError($"[ARMenu] MenuDatabase does not contain {id}; marker generation was stopped.");
                    return;
                }
            }

            byte[][] renderedCards = new byte[cards.Length][];
            for (int i = 0; i < cards.Length; i++)
            {
                renderedCards[i] = RenderCard(cards[i], i + 1, font);
            }

            string outputDirectory = Path.Combine(Application.dataPath, "Markers");
            Directory.CreateDirectory(outputDirectory);
            for (int i = 0; i < renderedCards.Length; i++)
            {
                string fileName = $"{cards[i].markerTargetName}.png";
                File.WriteAllBytes(Path.Combine(outputDirectory, fileName), renderedCards[i]);
            }

            AssetDatabase.Refresh();
            if (!ConfigureGeneratedTextures(cards))
            {
                return;
            }

            AssetDatabase.Refresh();
            Debug.Log($"[ARMenu] Generated 10 marker cards in Assets/Markers/ ({ImageWidth}x{ImageHeight} PNG).");
        }

        private static List<MenuItemData> GetCatalog()
        {
            MenuDatabase database = UnityEngine.Object.FindFirstObjectByType<MenuDatabase>();
            if (database != null && database.AllMenus != null && database.AllMenus.Count >= 10)
            {
                return database.AllMenus;
            }

            return MenuDatabase.CreateDefaultCatalog();
        }

        private static byte[] RenderCard(MenuItemData menu, int markerNumber, Font font)
        {
            Texture2D background = CreateCardBackground(markerNumber);
            RenderTexture renderTexture = new RenderTexture(ImageWidth, ImageHeight, 24, RenderTextureFormat.ARGB32)
            {
                antiAliasing = 1,
                name = $"MarkerCard_{markerNumber:00}_RenderTexture"
            };
            Texture2D result = null;
            GameObject cameraObject = null;
            GameObject canvasObject = null;
            RenderTexture previousActive = RenderTexture.active;

            try
            {
                if (!renderTexture.Create())
                {
                    throw new InvalidOperationException(
                        $"Could not create the render texture for marker {markerNumber:00}.");
                }

                cameraObject = new GameObject("MarkerCardRenderCamera")
                {
                    hideFlags = HideFlags.HideAndDontSave
                };
                Camera camera = cameraObject.AddComponent<Camera>();
                camera.enabled = false;
                camera.orthographic = true;
                camera.orthographicSize = 4f;
                camera.nearClipPlane = 0.1f;
                camera.farClipPlane = 20f;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = Ink;
                camera.cullingMask = ~0;
                camera.targetTexture = renderTexture;

                canvasObject = new GameObject("MarkerCardCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler))
                {
                    hideFlags = HideFlags.HideAndDontSave
                };
                Canvas canvas = canvasObject.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = camera;
                canvas.planeDistance = 1f;
                canvas.pixelPerfect = true;

                CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
                scaler.scaleFactor = 1f;
                scaler.referencePixelsPerUnit = 100f;

                RawImage backgroundImage = CreateRawImage(canvas.transform, background, 0f, 0f, ImageWidth, ImageHeight);
                backgroundImage.transform.SetAsFirstSibling();

                CreateText(canvas.transform, font, "LA TABLE BISTRO", 29, FontStyle.Bold,
                    new Color32(226, 189, 113, 255), 0f, 333f, 440f, 42f);
                CreateText(canvas.transform, font, "AR MENU CARD", 18, FontStyle.Normal,
                    new Color32(222, 216, 201, 255), 0f, 294f, 360f, 28f);
                CreateText(canvas.transform, font, menu.id, 56, FontStyle.Bold,
                    new Color32(244, 235, 213, 255), 0f, 165f, 460f, 76f);
                CreateText(canvas.transform, font, FormatCategory(menu.category).ToUpperInvariant(),
                    18, FontStyle.Bold, new Color32(211, 169, 91, 255), 0f, 104f, 460f, 30f);
                CreateText(canvas.transform, font, menu.menuName, 29, FontStyle.Bold,
                    new Color32(250, 247, 239, 255), 0f, 34f, 470f, 112f);
                CreateText(canvas.transform, font,
                    "Scan Kartu Ini untuk\nPreview 3D Skala 1:1\n(SDG 12 & SDG 3)",
                    23, FontStyle.Normal, new Color32(231, 222, 204, 255), 0f, -270f, 490f, 112f);

                Canvas.ForceUpdateCanvases();
                RenderCardCamera(camera, renderTexture);

                RenderTexture.active = renderTexture;
                result = new Texture2D(ImageWidth, ImageHeight, TextureFormat.RGBA32, false, false);
                result.ReadPixels(new Rect(0f, 0f, ImageWidth, ImageHeight), 0, 0, false);
                result.Apply(false, false);
                return result.EncodeToPNG();
            }
            finally
            {
                RenderTexture.active = previousActive;
                if (cameraObject != null) UnityEngine.Object.DestroyImmediate(cameraObject);
                if (canvasObject != null) UnityEngine.Object.DestroyImmediate(canvasObject);
                if (background != null) UnityEngine.Object.DestroyImmediate(background);
                if (result != null) UnityEngine.Object.DestroyImmediate(result);
                renderTexture.Release();
                UnityEngine.Object.DestroyImmediate(renderTexture);
            }
        }

        private static void RenderCardCamera(Camera camera, RenderTexture destination)
        {
            if (GraphicsSettings.currentRenderPipeline == null)
            {
                camera.Render();
                return;
            }

            UniversalRenderPipeline.SingleCameraRequest request =
                new UniversalRenderPipeline.SingleCameraRequest { destination = destination };
            if (!RenderPipeline.SupportsRenderRequest(camera, request))
            {
                throw new InvalidOperationException(
                    "The active render pipeline does not support single-camera requests for marker generation.");
            }

            RenderPipeline.SubmitRenderRequest(camera, request);
        }

        private static Texture2D CreateCardBackground(int markerNumber)
        {
            Color32[] pixels = new Color32[ImageWidth * ImageHeight];
            FillRect(pixels, ImageWidth, ImageHeight, 0, 0, ImageWidth, ImageHeight, Ink);
            StrokeRect(pixels, ImageWidth, ImageHeight, 5, 5, ImageWidth - 10, ImageHeight - 10, Gold, 3);
            StrokeRect(pixels, ImageWidth, ImageHeight, 15, 15, ImageWidth - 30, ImageHeight - 30, MutedGold, 1);
            StrokeRect(pixels, ImageWidth, ImageHeight, 22, 22, ImageWidth - 44, ImageHeight - 44, MutedGold, 1);

            DrawLine(pixels, ImageWidth, ImageHeight, 160, 646, 440, 646, Gold, 2);
            DrawLine(pixels, ImageWidth, ImageHeight, 192, 132, 408, 132, MutedGold, 2);
            DrawCircle(pixels, ImageWidth, ImageHeight, ImageWidth / 2, ImageHeight / 2, 82, 2,
                new Color32(59, 47, 28, 255));
            DrawCircle(pixels, ImageWidth, ImageHeight, ImageWidth / 2, ImageHeight / 2, 73, 1,
                new Color32(35, 31, 25, 255));

            int totalSize = FiducialModuleSize * 6 + 12;
            int inset = 24;
            DrawFiducial(pixels, ImageWidth, ImageHeight, inset, inset, markerNumber, totalSize);
            DrawFiducial(pixels, ImageWidth, ImageHeight, ImageWidth - inset - totalSize,
                inset, markerNumber, totalSize);
            DrawFiducial(pixels, ImageWidth, ImageHeight, inset,
                ImageHeight - inset - totalSize, markerNumber, totalSize);
            DrawFiducial(pixels, ImageWidth, ImageHeight, ImageWidth - inset - totalSize,
                ImageHeight - inset - totalSize, markerNumber, totalSize);

            Texture2D texture = new Texture2D(ImageWidth, ImageHeight, TextureFormat.RGBA32, false, false)
            {
                name = $"MarkerCard_{markerNumber:00}_Background",
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            texture.SetPixels32(pixels);
            texture.Apply(false, false);
            return texture;
        }

        private static void DrawFiducial(Color32[] pixels, int width, int height, int x, int y, int markerNumber, int totalSize)
        {
            int quietZone = 6;
            int markerSize = FiducialModuleSize * 6;
            FillRect(pixels, width, height, x, y, totalSize, totalSize, FiducialWhite);
            StrokeRect(pixels, width, height, x - 2, y - 2, totalSize + 4, totalSize + 4, Gold, 2);
            FillRect(pixels, width, height, x + quietZone, y + quietZone,
                markerSize, markerSize, FiducialBlack);

            for (int row = 1; row < 5; row++)
            {
                for (int column = 1; column < 5; column++)
                {
                    bool bit = ((markerNumber >> (column - 1)) & 1) != 0;
                    if ((row & 1) != 0) bit = !bit;
                    if (row == 3) bit = ((markerNumber >> (4 - column)) & 1) != 0;
                    Color32 moduleColor = bit ? FiducialBlack : FiducialWhite;
                    FillRect(pixels, width, height,
                        x + quietZone + column * FiducialModuleSize,
                        y + quietZone + row * FiducialModuleSize,
                        FiducialModuleSize, FiducialModuleSize, moduleColor);
                }
            }
        }

        private static void FillRect(
            Color32[] pixels, int width, int height, int x, int y, int rectWidth, int rectHeight, Color32 color)
        {
            int minX = Mathf.Max(0, x);
            int minY = Mathf.Max(0, y);
            int maxX = Mathf.Min(width, x + rectWidth);
            int maxY = Mathf.Min(height, y + rectHeight);
            for (int py = minY; py < maxY; py++)
            {
                int row = py * width;
                for (int px = minX; px < maxX; px++) pixels[row + px] = color;
            }
        }

        private static void StrokeRect(
            Color32[] pixels, int width, int height, int x, int y, int rectWidth, int rectHeight, Color32 color, int thickness)
        {
            FillRect(pixels, width, height, x, y, rectWidth, thickness, color);
            FillRect(pixels, width, height, x, y + rectHeight - thickness, rectWidth, thickness, color);
            FillRect(pixels, width, height, x, y, thickness, rectHeight, color);
            FillRect(pixels, width, height, x + rectWidth - thickness, y, thickness, rectHeight, color);
        }

        private static void DrawLine(
            Color32[] pixels, int width, int height, int x0, int y0, int x1, int y1, Color32 color, int thickness)
        {
            int dx = Mathf.Abs(x1 - x0);
            int sx = x0 < x1 ? 1 : -1;
            int dy = -Mathf.Abs(y1 - y0);
            int sy = y0 < y1 ? 1 : -1;
            int error = dx + dy;
            while (true)
            {
                FillRect(pixels, width, height, x0 - thickness / 2, y0 - thickness / 2,
                    thickness, thickness, color);
                if (x0 == x1 && y0 == y1) break;
                int doubledError = 2 * error;
                if (doubledError >= dy)
                {
                    error += dy;
                    x0 += sx;
                }
                if (doubledError <= dx)
                {
                    error += dx;
                    y0 += sy;
                }
            }
        }

        private static void DrawCircle(
            Color32[] pixels, int width, int height, int centerX, int centerY, int radius, int thickness, Color32 color)
        {
            int outerRadiusSquared = radius * radius;
            int innerRadius = Mathf.Max(0, radius - thickness);
            int innerRadiusSquared = innerRadius * innerRadius;
            for (int y = -radius; y <= radius; y++)
            {
                for (int x = -radius; x <= radius; x++)
                {
                    int distanceSquared = x * x + y * y;
                    if (distanceSquared > outerRadiusSquared || distanceSquared < innerRadiusSquared) continue;
                    int px = centerX + x;
                    int py = centerY + y;
                    if (px >= 0 && px < width && py >= 0 && py < height)
                    {
                        pixels[py * width + px] = color;
                    }
                }
            }
        }

        private static RawImage CreateRawImage(Transform parent, Texture2D texture, float x, float y, float width, float height)
        {
            GameObject imageObject = new GameObject("ProceduralCardBackground", typeof(RectTransform), typeof(RawImage));
            imageObject.transform.SetParent(parent, false);
            RawImage image = imageObject.GetComponent<RawImage>();
            image.texture = texture;
            image.raycastTarget = false;
            SetRect(image.rectTransform, x, y, width, height);
            return image;
        }

        private static void CreateText(
            Transform parent,
            Font font,
            string value,
            int fontSize,
            FontStyle fontStyle,
            Color color,
            float x,
            float y,
            float width,
            float height)
        {
            GameObject textObject = new GameObject(value, typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(parent, false);
            Text text = textObject.GetComponent<Text>();
            text.font = font;
            text.text = value;
            text.fontSize = fontSize;
            text.fontStyle = fontStyle;
            text.color = color;
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.supportRichText = false;
            text.raycastTarget = false;
            text.lineSpacing = 1.05f;
            SetRect(text.rectTransform, x, y, width, height);
        }

        private static void SetRect(RectTransform rect, float x, float y, float width, float height)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(x, y);
            rect.sizeDelta = new Vector2(width, height);
        }

        private static string FormatCategory(FoodCategory category)
        {
            switch (category)
            {
                case FoodCategory.MainCourse: return "MAIN COURSE";
                case FoodCategory.PastryAndDessert: return "PASTRY & DESSERT";
                case FoodCategory.Beverage: return "BEVERAGE";
                default: return category.ToString();
            }
        }

        private static bool ConfigureGeneratedTextures(MenuItemData[] cards)
        {
            bool configuredAll = true;
            for (int i = 0; i < cards.Length; i++)
            {
                string path = $"Assets/Markers/{cards[i].markerTargetName}.png";
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null)
                {
                    Debug.LogError($"[ARMenu] Could not configure generated marker texture at {path}.");
                    configuredAll = false;
                    continue;
                }

                importer.textureType = TextureImporterType.Default;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.mipmapEnabled = false;
                importer.isReadable = true;
                importer.filterMode = FilterMode.Point;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.maxTextureSize = 2048;
                importer.SaveAndReimport();
            }

            return configuredAll;
        }
    }
}
