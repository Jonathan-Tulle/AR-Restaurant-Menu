using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace ARMenu.Core
{
    public static class ProceduralMenuModelFactory
    {
        private enum MaterialFinish
        {
            Food,
            Meat,
            Sauce,
            Glass
        }

        private static readonly Dictionary<string, Material> Materials = new Dictionary<string, Material>();
        private static readonly List<Mesh> GeneratedMeshes = new List<Mesh>();

        private static readonly Color PlateWhite = new Color(0.94f, 0.91f, 0.84f);
        private static readonly Color PlateShadow = new Color(0.74f, 0.65f, 0.51f);
        private static readonly Color CrustGold = new Color(0.66f, 0.34f, 0.13f);
        private static readonly Color CheeseGold = new Color(1f, 0.72f, 0.25f);
        private static readonly Color TomatoRed = new Color(0.72f, 0.12f, 0.12f);
        private static readonly Color HerbGreen = new Color(0.19f, 0.42f, 0.19f);
        private static readonly Color SteakBrown = new Color(0.31f, 0.12f, 0.075f);
        private static readonly Color PastaCream = new Color(0.91f, 0.73f, 0.42f);
        private static readonly Color ChickenGold = new Color(0.79f, 0.43f, 0.13f);
        private static readonly Color CroissantGold = new Color(0.74f, 0.36f, 0.095f);
        private static readonly Color ChocolateBrown = new Color(0.19f, 0.075f, 0.045f);
        private static readonly Color BerryRed = new Color(0.67f, 0.035f, 0.11f);
        private static readonly Color GlassBlue = new Color(0.76f, 0.92f, 0.96f, 0.24f);
        private static readonly Color StrawberryPink = new Color(0.88f, 0.25f, 0.39f);

        public static GameObject CreateMissingMenuModel(int menuIndex, Transform parent)
        {
            if (menuIndex < 1 || menuIndex > 9)
            {
                Debug.LogError($"[ProceduralMenuModelFactory] Unsupported menu index: {menuIndex}.");
                return null;
            }

            GameObject model = new GameObject(GetModelName(menuIndex));
            model.transform.SetParent(parent, false);
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.identity;
            model.transform.localScale = Vector3.one;

            switch (menuIndex)
            {
                case 1: BuildPizza(model); break;
                case 2: BuildSteak(model); break;
                case 3: BuildCarbonara(model); break;
                case 4: BuildChickenTenders(model); break;
                case 5: BuildCroissant(model); break;
                case 6: BuildLavaCake(model); break;
                case 7: BuildWaffle(model); break;
                case 8: BuildMacchiato(model); break;
                case 9: BuildFreakshake(model); break;
            }

            model.SetActive(false);
            return model;
        }

        public static void ReleaseMaterials()
        {
            foreach (Material material in Materials.Values)
            {
                if (material == null) continue;
                if (Application.isPlaying) Object.Destroy(material);
                else Object.DestroyImmediate(material);
            }
            Materials.Clear();
            foreach (Mesh mesh in GeneratedMeshes)
            {
                if (mesh == null) continue;
                if (Application.isPlaying) Object.Destroy(mesh);
                else Object.DestroyImmediate(mesh);
            }
            GeneratedMeshes.Clear();
        }

        private static void BuildPizza(GameObject root)
        {
            BuildPlate(root);
            CreatePizzaWedge(root, "PizzaCrust", 0.085f, -0.09f, 0.06f, 0.0165f, 0.033f, CrustGold);
            CreatePizzaWedge(root, "MozzarellaTop", 0.076f, -0.078f, 0.046f, 0.033f, 0.039f, CheeseGold);
            CreateTube(root, "RaisedCrust", new[]
            {
                new Vector3(-0.075f, 0.039f, 0.052f),
                new Vector3(-0.04f, 0.041f, 0.055f),
                new Vector3(0f, 0.042f, 0.056f),
                new Vector3(0.04f, 0.041f, 0.055f),
                new Vector3(0.075f, 0.039f, 0.052f)
            }, new[] { 0.008f, 0.011f, 0.012f, 0.011f, 0.008f }, CrustGold);

            Vector3[] pepperoniPositions =
            {
                new Vector3(-0.035f, 0.0405f, -0.02f),
                new Vector3(0.018f, 0.0405f, -0.045f),
                new Vector3(0.038f, 0.0405f, 0.005f),
                new Vector3(-0.012f, 0.0405f, 0.015f),
                new Vector3(0.01f, 0.0405f, -0.005f)
            };
            foreach (Vector3 position in pepperoniPositions)
            {
                CreateEllipsoid(root, "Pepperoni", position, new Vector3(0.012f, 0.0015f, 0.012f),
                    TomatoRed, MaterialFinish.Meat);
            }
        }

        private static void BuildSteak(GameObject root)
        {
            BuildPlate(root);
            CreateOrganicSteak(root);
            CreateSteakGrillMarks(root);

            CreateEllipsoid(root, "HerbButter", new Vector3(-0.005f, 0.065f, -0.008f),
                new Vector3(0.027f, 0.009f, 0.021f), new Color(0.98f, 0.79f, 0.3f), MaterialFinish.Sauce);
            for (int i = 0; i < 5; i++)
            {
                float x = -0.014f + (i % 3) * 0.011f;
                float z = -0.014f + (i / 3) * 0.011f;
                CreateEllipsoid(root, "HerbFlake", new Vector3(x, 0.073f, z),
                    Vector3.one * 0.0028f, HerbGreen);
            }

            Vector3[] wedgePositions =
            {
                new Vector3(0.07f, 0.03f, -0.045f),
                new Vector3(0.083f, 0.03f, -0.012f),
                new Vector3(0.085f, 0.03f, 0.023f),
                new Vector3(0.073f, 0.03f, 0.055f)
            };
            for (int i = 0; i < wedgePositions.Length; i++)
            {
                CreatePotatoWedge(root, wedgePositions[i], new Vector3(0.048f, 0.027f, 0.028f),
                    new Vector3(0f, (i % 2 == 0) ? -16f : 16f, 0f));
            }
        }

        private static void BuildCarbonara(GameObject root)
        {
            BuildPlate(root);
            CreateEllipsoid(root, "CarbonaraCreamMound", new Vector3(0f, 0.043f, 0f),
                new Vector3(0.064f, 0.026f, 0.054f), PastaCream, MaterialFinish.Sauce);
            CreateSpaghettiNest(root);
            CreateEllipsoid(root, "EggYolk", new Vector3(0f, 0.067f, -0.01f),
                new Vector3(0.018f, 0.011f, 0.018f), new Color(1f, 0.61f, 0.08f), MaterialFinish.Sauce);

            Vector3[] beefPositions =
            {
                new Vector3(-0.043f, 0.064f, 0.018f),
                new Vector3(0.041f, 0.064f, 0.025f),
                new Vector3(-0.034f, 0.069f, -0.03f),
                new Vector3(0.035f, 0.068f, -0.025f)
            };
            for (int i = 0; i < beefPositions.Length; i++)
            {
                beefPositions[i].y = CarbonaraSurfaceY(beefPositions[i].x, beefPositions[i].z) + 0.0013f;
                CreateOrganicSlice(root, "SmokedBeef", beefPositions[i],
                    new Vector2(0.015f, 0.009f), new Color(0.63f, 0.25f, 0.2f), MaterialFinish.Meat, i);
            }

            for (int i = 0; i < 16; i++)
            {
                float angle = i * 2.4f;
                float radius = 0.025f + (i % 4) * 0.008f;
                float x = Mathf.Cos(angle) * radius;
                float z = Mathf.Sin(angle) * radius;
                CreateEllipsoid(root, "ParmesanShaving",
                    new Vector3(x, CarbonaraSurfaceY(x, z) + 0.001f, z),
                    new Vector3(0.004f, 0.0012f, 0.002f), PlateWhite, MaterialFinish.Sauce);
            }
        }

        private static void BuildChickenTenders(GameObject root)
        {
            BuildPlate(root);
            CreateWovenBasket(root);
            CreateChickenTender(root, "ChickenTender", new[]
            {
                new Vector3(-0.03f, 0.051f, -0.027f),
                new Vector3(-0.008f, 0.059f, -0.019f),
                new Vector3(0.014f, 0.055f, -0.012f),
                new Vector3(0.034f, 0.051f, -0.004f)
            }, 0.012f, ChickenGold);
            CreateChickenTender(root, "ChickenTender", new[]
            {
                new Vector3(-0.038f, 0.063f, 0.006f),
                new Vector3(-0.015f, 0.07f, 0.012f),
                new Vector3(0.009f, 0.065f, 0.019f),
                new Vector3(0.032f, 0.061f, 0.023f)
            }, 0.012f, new Color(0.88f, 0.55f, 0.2f));
            CreateChickenTender(root, "ChickenTender", new[]
            {
                new Vector3(-0.032f, 0.075f, -0.009f),
                new Vector3(-0.006f, 0.081f, -0.002f),
                new Vector3(0.017f, 0.075f, 0.005f),
                new Vector3(0.037f, 0.072f, 0.012f)
            }, 0.011f, new Color(0.84f, 0.46f, 0.15f));

            CreateBowl(root, "MustardBowl", new Vector3(0.078f, 0.018f, 0.045f), 0.029f, PlateShadow);
            CreateEllipsoid(root, "HoneyMustard", new Vector3(0.078f, 0.034f, 0.045f),
                new Vector3(0.024f, 0.007f, 0.024f), new Color(0.96f, 0.68f, 0.16f), MaterialFinish.Sauce);

            CreateBowl(root, "ColeslawBowl", new Vector3(-0.076f, 0.018f, 0.045f), 0.03f, PlateShadow);
            for (int i = 0; i < 9; i++)
            {
                float angle = i * 40f * Mathf.Deg2Rad;
                Vector3 position = new Vector3(
                    -0.076f + Mathf.Cos(angle) * 0.022f,
                    0.034f,
                    0.045f + Mathf.Sin(angle) * 0.022f);
                Color cabbage = i % 3 == 0 ? new Color(0.67f, 0.79f, 0.39f) : PlateWhite;
                CreateEllipsoid(root, "ColeslawShred", position,
                    new Vector3(0.006f, 0.0025f, 0.003f), cabbage);
            }
        }

        private static void BuildCroissant(GameObject root)
        {
            BuildPlate(root);
            CreateCroissantMesh(root);
        }

        private static void BuildLavaCake(GameObject root)
        {
            BuildPlate(root);
            CreateLavaCakeBody(root);
            CreateCakeGlazeAndDrips(root);
            Vector3 scoopBase = new Vector3(0f, 0.05f, 0f);
            const float scoopRadius = 0.025f;
            Color vanillaCream = new Color(0.98f, 0.90f, 0.68f);
            CreateHemisphere(root, "VanillaIceCream", scoopBase, scoopRadius, vanillaCream, 5);
            CreateVanillaSpeckles(root, scoopBase, scoopRadius);
            CreateEllipsoid(root, "IceCreamHighlight", new Vector3(0.009f, 0.0722f, -0.006f),
                new Vector3(0.007f, 0.0015f, 0.004f), new Color(1f, 0.97f, 0.87f), MaterialFinish.Sauce);
        }

        private static void BuildWaffle(GameObject root)
        {
            BuildPlate(root);
            CreatePart(root, "WaffleBase", PrimitiveType.Cube,
                new Vector3(0f, 0.02975f, 0f), new Vector3(0.135f, 0.0265f, 0.125f),
                new Color(0.53f, 0.29f, 0.095f));
            CreateWaffleGrid(root);
            Vector3[] saucePath =
            {
                new Vector3(-0.05f, 0f, -0.024f),
                new Vector3(-0.025f, 0f, -0.004f),
                new Vector3(0f, 0f, -0.011f),
                new Vector3(0.025f, 0f, 0.008f),
                new Vector3(0.05f, 0f, 0.029f)
            };
            for (int i = 0; i < saucePath.Length; i++)
            {
                saucePath[i].y = WaffleSurfaceY(saucePath[i].x, saucePath[i].z) + 0.0015f;
            }
            CreateTube(root, "BerrySauce", saucePath,
                new[] { 0.002f, 0.0025f, 0.002f, 0.0025f, 0.0015f }, BerryRed, MaterialFinish.Sauce);

            Vector3[] berryPositions =
            {
                new Vector3(-0.018f, 0.064f, -0.022f),
                new Vector3(0.012f, 0.064f, -0.015f),
                new Vector3(0.03f, 0.063f, 0.005f),
                new Vector3(-0.035f, 0.062f, 0.025f)
            };
            foreach (Vector3 position in berryPositions)
            {
                Vector3 pos = position;
                pos.y = WaffleSurfaceY(pos.x, pos.z) + 0.0125f;
                CreateBerry(root, pos);
            }

            CreateWhippedCream(root, new Vector3(0.045f, 0.043f, 0.032f), 0.025f, 0.018f);
        }

        private static void BuildMacchiato(GameObject root)
        {
            BuildSaucer(root);
            CreateLathedCup(root, "TransparentGlass", 0.0165f, 0.158f, 0.046f, 0.06f, 0.0025f, GlassBlue);
            CreateTaperedDrink(root, "MilkLayer", 0.019f, 0.091f, 0.0435f, 0.052f,
                new Color(0.96f, 0.89f, 0.74f), MaterialFinish.Food);
            CreateTaperedDrink(root, "CoffeeBlend", 0.091f, 0.126f, 0.052f, 0.055f,
                new Color(0.48f, 0.25f, 0.12f), MaterialFinish.Sauce);
            CreateTaperedDrink(root, "EspressoLayer", 0.126f, 0.148f, 0.055f, 0.057f,
                new Color(0.22f, 0.09f, 0.045f), MaterialFinish.Sauce);
            CreateTaperedDrink(root, "Foam", 0.146f, 0.16f, 0.055f, 0.058f,
                new Color(0.88f, 0.72f, 0.51f), MaterialFinish.Sauce);
            CreateWhippedCream(root, new Vector3(0f, 0.158f, 0f), 0.067f, 0.036f);
            CreateEllipsoid(root, "Marshmallow", new Vector3(-0.04f, 0.179f, 0.015f),
                new Vector3(0.01f, 0.009f, 0.009f), new Color(1f, 0.92f, 0.88f));
            CreateTube(root, "ChocolateWaferStick", new[]
            {
                new Vector3(0.035f, 0.177f, -0.018f),
                new Vector3(0.039f, 0.207f, -0.018f)
            }, new[] { 0.0035f, 0.0035f }, new Color(0.31f, 0.12f, 0.07f));

            CreateEllipsoid(root, "IceCube", new Vector3(-0.018f, 0.158f, -0.008f),
                new Vector3(0.012f, 0.012f, 0.012f), new Color(0.77f, 0.91f, 0.95f, 0.78f),
                MaterialFinish.Glass);
            CreateEllipsoid(root, "IceCube", new Vector3(0.018f, 0.16f, 0.012f),
                new Vector3(0.011f, 0.011f, 0.011f), new Color(0.82f, 0.94f, 0.96f, 0.78f),
                MaterialFinish.Glass);

            CreateTube(root, "CaramelDrizzle", new[]
            {
                new Vector3(-0.045f, 0.174f, -0.008f),
                new Vector3(-0.03f, 0.181f, 0.018f),
                new Vector3(0f, 0.186f, 0.025f),
                new Vector3(0.03f, 0.181f, 0.018f),
                new Vector3(0.045f, 0.174f, -0.005f)
            }, new[] { 0.002f, 0.0025f, 0.0025f, 0.002f, 0.0015f },
                new Color(0.75f, 0.36f, 0.09f), MaterialFinish.Sauce);
            CreateTube(root, "Straw", new[]
            {
                new Vector3(0.026f, 0.178f, -0.01f),
                new Vector3(0.031f, 0.221f, -0.01f)
            }, new[] { 0.003f, 0.003f }, new Color(0.84f, 0.22f, 0.18f));
        }

        private static void BuildFreakshake(GameObject root)
        {
            BuildSaucer(root);
            CreateLathedCup(root, "TransparentShakeGlass", 0.0165f, 0.166f, 0.051f, 0.063f, 0.0025f, GlassBlue);
            CreateTaperedDrink(root, "StrawberryShake", 0.019f, 0.165f, 0.048f, 0.059f,
                StrawberryPink, MaterialFinish.Food);
            CreateWhippedCream(root, new Vector3(0f, 0.164f, 0f), 0.071f, 0.072f);

            CreateEllipsoid(root, "Marshmallow", new Vector3(-0.041f, 0.194f, 0.004f),
                new Vector3(0.013f, 0.012f, 0.012f), new Color(1f, 0.91f, 0.85f));
            CreateEllipsoid(root, "Marshmallow", new Vector3(0.041f, 0.2f, -0.01f),
                new Vector3(0.012f, 0.011f, 0.011f), new Color(1f, 0.92f, 0.88f));

            CreateTube(root, "ChocolateWaferStick", new[]
            {
                new Vector3(0.032f, 0.185f, -0.018f),
                new Vector3(0.038f, 0.229f, -0.018f),
                new Vector3(0.043f, 0.276f, -0.018f)
            }, new[] { 0.004f, 0.004f, 0.0035f }, new Color(0.31f, 0.12f, 0.07f));
            CreateTube(root, "WaferStripe", new[]
            {
                new Vector3(0.035f, 0.207f, -0.018f),
                new Vector3(0.036f, 0.212f, -0.018f)
            }, new[] { 0.0045f, 0.0045f }, new Color(0.9f, 0.68f, 0.42f));
            CreateBerry(root, new Vector3(-0.022f, 0.215f, -0.012f));
        }

        private static void BuildPlate(GameObject root)
        {
            CreatePart(root, "BistroPlateRim", PrimitiveType.Cylinder,
                new Vector3(0f, 0.008f, 0f), new Vector3(0.23f, 0.008f, 0.23f), PlateShadow);
            CreatePart(root, "BistroPlateWell", PrimitiveType.Cylinder,
                new Vector3(0f, 0.015f, 0f), new Vector3(0.195f, 0.003f, 0.195f), PlateWhite);
        }

        private static void BuildSaucer(GameObject root)
        {
            CreatePart(root, "DrinkSaucer", PrimitiveType.Cylinder,
                new Vector3(0f, 0.008f, 0f), new Vector3(0.17f, 0.008f, 0.17f), PlateShadow);
            CreatePart(root, "SaucerCenter", PrimitiveType.Cylinder,
                new Vector3(0f, 0.015f, 0f), new Vector3(0.125f, 0.003f, 0.125f), PlateWhite);
        }

        private static void CreateOrganicSteak(GameObject root)
        {
            const int segments = 36;
            float[] heights = { 0.0165f, 0.024f, 0.041f, 0.057f, 0.063f };
            float[] widths = { 0.76f, 0.94f, 1f, 0.94f, 0.79f };
            List<Vector3> vertices = new List<Vector3>();
            List<int> triangles = new List<int>();
            for (int ring = 0; ring < heights.Length; ring++)
            {
                for (int i = 0; i < segments; i++)
                {
                    float angle = i * Mathf.PI * 2f / segments;
                    float irregularity = 1f + 0.035f * Mathf.Sin(angle * 3f + 0.4f)
                        + 0.022f * Mathf.Sin(angle * 5f - 0.7f);
                    vertices.Add(new Vector3(
                        -0.014f + Mathf.Cos(angle) * 0.083f * widths[ring] * irregularity,
                        heights[ring],
                        Mathf.Sin(angle) * 0.055f * widths[ring] * irregularity));
                }
            }

            for (int ring = 0; ring < heights.Length - 1; ring++)
            {
                for (int i = 0; i < segments; i++)
                {
                    int next = (i + 1) % segments;
                    int lower = ring * segments + i;
                    int lowerNext = ring * segments + next;
                    int upper = (ring + 1) * segments + i;
                    int upperNext = (ring + 1) * segments + next;
                    triangles.AddRange(new[] { lower, upper, lowerNext, lowerNext, upper, upperNext });
                }
            }
            AddCap(triangles, vertices, segments, false);
            AddCap(triangles, vertices, (heights.Length - 1) * segments, true);
            CreateMeshObject(root, "OrganicGrilledSirloin", vertices, triangles.ToArray(), SteakBrown, MaterialFinish.Meat);
        }

        private static void AddCap(List<int> triangles, List<Vector3> vertices, int ringStart, bool top)
        {
            Vector3 center = Vector3.zero;
            for (int i = 0; i < 36; i++) center += vertices[ringStart + i];
            center /= 36f;
            int centerIndex = vertices.Count;
            vertices.Add(center);
            for (int i = 0; i < 36; i++)
            {
                int current = ringStart + i;
                int next = ringStart + (i + 1) % 36;
                if (top) triangles.AddRange(new[] { centerIndex, next, current });
                else triangles.AddRange(new[] { centerIndex, current, next });
            }
        }

        private static float SteakSurfaceY(float x, float z)
        {
            float nx = (x + 0.014f) / 0.083f;
            float nz = z / 0.055f;
            float radial = Mathf.Clamp01(nx * nx + nz * nz);
            return 0.041f + 0.022f * Mathf.Sqrt(1f - radial);
        }

        private static void CreateSteakGrillMarks(GameObject root)
        {
            Color charColor = new Color(0.12f, 0.045f, 0.025f);
            for (int mark = 0; mark < 4; mark++)
            {
                float offset = -0.029f + mark * 0.019f;
                List<Vector3> points = new List<Vector3>();
                for (int step = 0; step <= 8; step++)
                {
                    float t = step / 8f;
                    float x = -0.066f + t * 0.104f;
                    float z = offset + (t - 0.5f) * 0.035f;
                    points.Add(new Vector3(x, SteakSurfaceY(x, z) + 0.0007f, z));
                }
                float[] radii = new float[points.Count];
                for (int i = 0; i < radii.Length; i++) radii[i] = 0.0012f;
                CreateTube(root, "SearedGrillMark", points.ToArray(), radii, charColor, MaterialFinish.Meat);
            }
        }

        private static void CreatePotatoWedge(GameObject root, Vector3 position, Vector3 size, Vector3 rotation)
        {
            float halfLength = size.x * 0.5f;
            float halfWidth = size.z * 0.5f;
            float halfHeight = size.y * 0.5f;
            Vector3[] vertices =
            {
                new Vector3(-halfLength, -halfHeight, -halfWidth),
                new Vector3(-halfLength, -halfHeight, halfWidth),
                new Vector3(-halfLength, halfHeight, 0f),
                new Vector3(halfLength, -halfHeight, -halfWidth),
                new Vector3(halfLength, -halfHeight, halfWidth),
                new Vector3(halfLength, halfHeight, 0f)
            };
            int[] triangles =
            {
                0, 1, 2, 3, 5, 4,
                0, 2, 5, 0, 5, 3,
                1, 4, 5, 1, 5, 2,
                0, 3, 4, 0, 4, 1
            };
            GameObject wedge = CreateMeshObject(root, "RoastedPotatoWedge", vertices, triangles,
                new Color(0.9f, 0.62f, 0.25f), MaterialFinish.Food);
            wedge.transform.localPosition = position;
            wedge.transform.localRotation = Quaternion.Euler(rotation);
        }

        private static float CarbonaraSurfaceY(float x, float z)
        {
            float radial = Mathf.Clamp01((x * x) / (0.064f * 0.064f) + (z * z) / (0.054f * 0.054f));
            return 0.043f + 0.026f * Mathf.Sqrt(1f - radial);
        }

        private static void CreateSpaghettiNest(GameObject root)
        {
            Color[] noodleColors =
            {
                new Color(0.96f, 0.81f, 0.53f),
                new Color(0.9f, 0.7f, 0.4f),
                new Color(0.98f, 0.85f, 0.61f)
            };
            for (int strand = 0; strand < 3; strand++)
            {
                const int pointsCount = 100;
                Vector3[] points = new Vector3[pointsCount];
                float startAngle = strand * 2.1f;
                for (int i = 0; i < pointsCount; i++)
                {
                    float t = i / (float)(pointsCount - 1);
                    float angle = startAngle + t * Mathf.PI * 5.2f;
                    float radius = Mathf.Lerp(0.058f, 0.012f, t) + 0.0015f * Mathf.Sin(t * 41f + strand);
                    float x = Mathf.Cos(angle) * radius;
                    float z = Mathf.Sin(angle) * radius * 0.85f;
                    points[i] = new Vector3(x, CarbonaraSurfaceY(x, z) + 0.0025f, z);
                }
                float[] radii = new float[pointsCount];
                for (int i = 0; i < pointsCount; i++) radii[i] = 0.0032f;
                CreateTube(root, "CoiledSpaghetti", points, radii, noodleColors[strand], MaterialFinish.Sauce);
            }
        }

        private static void CreateOrganicSlice(
            GameObject root,
            string objectName,
            Vector3 center,
            Vector2 size,
            Color color,
            MaterialFinish finish,
            int variation)
        {
            const int sides = 9;
            List<Vector3> vertices = new List<Vector3> { center };
            List<int> triangles = new List<int>();
            int bottomCenterIndex = sides + 1;
            for (int i = 0; i < sides; i++)
            {
                float angle = i * Mathf.PI * 2f / sides;
                float irregularity = 0.83f + 0.12f * Mathf.Sin(i * 5.7f + variation);
                float x = Mathf.Cos(angle) * size.x * irregularity;
                float z = Mathf.Sin(angle) * size.y * irregularity;
                float y = 0.001f * Mathf.Sin(angle * 2f + variation);
                vertices.Add(new Vector3(center.x + x, center.y + y, center.z + z));
            }
            vertices.Add(center - Vector3.up * 0.0015f);
            for (int i = 0; i < sides; i++)
            {
                float angle = i * Mathf.PI * 2f / sides;
                float irregularity = 0.83f + 0.12f * Mathf.Sin(i * 5.7f + variation);
                float x = Mathf.Cos(angle) * size.x * irregularity;
                float z = Mathf.Sin(angle) * size.y * irregularity;
                float y = 0.001f * Mathf.Sin(angle * 2f + variation);
                vertices.Add(new Vector3(center.x + x, center.y + y - 0.003f, center.z + z));
            }
            for (int i = 0; i < sides; i++)
            {
                int next = (i + 1) % sides;
                int topCurrent = i + 1;
                int topNext = next + 1;
                int bottomCurrent = bottomCenterIndex + 1 + i;
                int bottomNext = bottomCenterIndex + 1 + next;
                triangles.AddRange(new[]
                {
                    0, topNext, topCurrent,
                    bottomCenterIndex, bottomCurrent, bottomNext,
                    topCurrent, topNext, bottomCurrent,
                    topNext, bottomNext, bottomCurrent
                });
            }
            CreateMeshObject(root, objectName, vertices, triangles.ToArray(), color, finish);
        }

        private static void CreateWovenBasket(GameObject root)
        {
            CreateEllipsoid(root, "BasketFloor", new Vector3(0f, 0.028f, 0f),
                new Vector3(0.067f, 0.012f, 0.061f), new Color(0.31f, 0.16f, 0.085f));

            const int segments = 32;
            Vector3[] vertices = new Vector3[segments * 3];
            float[] heights = { 0.026f, 0.047f, 0.066f };
            float[] radiiX = { 0.062f, 0.073f, 0.084f };
            float[] radiiZ = { 0.055f, 0.066f, 0.075f };
            for (int ring = 0; ring < heights.Length; ring++)
            {
                for (int i = 0; i < segments; i++)
                {
                    float angle = i * Mathf.PI * 2f / segments;
                    float wobble = 1f + 0.025f * Mathf.Sin(angle * 5f);
                    vertices[ring * segments + i] = new Vector3(
                        Mathf.Cos(angle) * radiiX[ring] * wobble,
                        heights[ring],
                        Mathf.Sin(angle) * radiiZ[ring] * wobble);
                }
            }
            List<int> triangles = new List<int>();
            for (int ring = 0; ring < 2; ring++)
            {
                for (int i = 0; i < segments; i++)
                {
                    int next = (i + 1) % segments;
                    int lower = ring * segments + i;
                    int lowerNext = ring * segments + next;
                    int upper = (ring + 1) * segments + i;
                    int upperNext = (ring + 1) * segments + next;
                    triangles.AddRange(new[] { lower, upper, lowerNext, lowerNext, upper, upperNext });
                }
            }
            CreateMeshObject(root, "TaperedBasketWall", vertices, triangles.ToArray(), new Color(0.36f, 0.19f, 0.095f));

            for (int band = 0; band < 3; band++)
            {
                float t = band / 2f;
                CreateEllipseLoop(root, "BasketWeaveBand", 0.062f + 0.022f * t,
                    0.055f + 0.02f * t, 0.03f + 0.017f * band, 0.0018f,
                    new Color(0.53f, 0.3f, 0.14f));
            }
            for (int strand = 0; strand < 14; strand++)
            {
                float angle = strand * Mathf.PI * 2f / 14f;
                Vector3[] path = new Vector3[4];
                for (int ring = 0; ring < path.Length; ring++)
                {
                    float t = ring / 3f;
                    path[ring] = new Vector3(
                        Mathf.Cos(angle) * Mathf.Lerp(0.062f, 0.084f, t),
                        Mathf.Lerp(0.027f, 0.066f, t),
                        Mathf.Sin(angle) * Mathf.Lerp(0.055f, 0.075f, t));
                }
                CreateTube(root, "BasketUprightWeave", path,
                    new[] { 0.0014f, 0.0016f, 0.0016f, 0.0014f }, new Color(0.58f, 0.34f, 0.16f));
            }
        }

        private static void CreateChickenTender(GameObject root, string name, Vector3[] path, float radius, Color color)
        {
            float[] radii = new float[path.Length];
            for (int i = 0; i < radii.Length; i++)
            {
                float endTaper = Mathf.Lerp(0.62f, 1f, Mathf.Sin(Mathf.PI * i / (radii.Length - 1)));
                radii[i] = radius * endTaper;
            }
            CreateTube(root, name, path, radii, color, MaterialFinish.Meat);
        }

        private static void CreateBowl(GameObject root, string name, Vector3 center, float radius, Color color)
        {
            CreateEllipsoid(root, name, center + Vector3.up * 0.007f,
                new Vector3(radius, 0.011f, radius), color);
            CreateEllipseLoop(root, name + "Rim", radius * 0.82f, radius * 0.82f,
                center.y + 0.012f, 0.0015f, new Color(0.86f, 0.8f, 0.67f));
        }

        private static void CreateCroissantMesh(GameObject root)
        {
            const int along = 40;
            const int around = 18;
            List<Vector3> vertices = new List<Vector3>();
            List<int> triangles = new List<int>();
            for (int i = 0; i <= along; i++)
            {
                float t = i / (float)along;
                float arch = Mathf.Max(0f, Mathf.Sin(Mathf.PI * t));
                float radius = Mathf.Max(0.0015f, 0.002f + 0.026f * Mathf.Pow(arch, 0.72f));
                float x = Mathf.Lerp(-0.085f, 0.085f, t);
                float z = -0.008f + 0.024f * arch;
                float y = 0.0167f + radius * 0.62f;
                for (int j = 0; j < around; j++)
                {
                    float angle = j * Mathf.PI * 2f / around;
                    vertices.Add(new Vector3(x, y + Mathf.Cos(angle) * radius * 0.62f,
                        z + Mathf.Sin(angle) * radius));
                }
            }
            for (int i = 0; i < along; i++)
            {
                for (int j = 0; j < around; j++)
                {
                    int next = (j + 1) % around;
                    int a = i * around + j;
                    int b = (i + 1) * around + j;
                    int c = i * around + next;
                    int d = (i + 1) * around + next;
                    triangles.AddRange(new[] { a, c, b, c, d, b });
                }
            }
            CreateMeshObject(root, "ContinuousCrescentCroissant", vertices, triangles.ToArray(), CroissantGold, MaterialFinish.Sauce);

            for (int band = 1; band < 7; band++)
            {
                float t = band / 7f;
                float arch = Mathf.Max(0f, Mathf.Sin(Mathf.PI * t));
                float radius = Mathf.Max(0.0015f, 0.002f + 0.026f * Mathf.Pow(arch, 0.72f));
                float x = Mathf.Lerp(-0.085f, 0.085f, t);
                float z = -0.008f + 0.024f * arch;
                float y = 0.0167f + radius * 0.62f;
                List<Vector3> seam = new List<Vector3>();
                for (int j = 0; j <= 16; j++)
                {
                    float angle = j * Mathf.PI * 2f / 16f;
                    seam.Add(new Vector3(x, y + Mathf.Cos(angle) * radius * 0.64f,
                        z + Mathf.Sin(angle) * radius * 1.01f));
                }
                float[] seamRadii = new float[seam.Count];
                for (int j = 0; j < seamRadii.Length; j++) seamRadii[j] = 0.001f;
                CreateTube(root, "CroissantFold", seam.ToArray(), seamRadii,
                    new Color(0.54f, 0.25f, 0.075f), MaterialFinish.Meat, true);
            }
        }

        private static void CreateLavaCakeBody(GameObject root)
        {
            const int segments = 36;
            float[] heights = { 0.0165f, 0.019f, 0.045f, 0.05f };
            float[] radii = { 0.031f, 0.036f, 0.035f, 0.032f };
            List<Vector3> vertices = new List<Vector3>();
            List<int> triangles = new List<int>();
            for (int ring = 0; ring < heights.Length; ring++)
            {
                for (int i = 0; i < segments; i++)
                {
                    float angle = i * Mathf.PI * 2f / segments;
                    float unevenEdge = 1f + 0.012f * Mathf.Sin(angle * 5f) + 0.008f * Mathf.Sin(angle * 9f);
                    vertices.Add(new Vector3(
                        Mathf.Cos(angle) * radii[ring] * unevenEdge,
                        heights[ring],
                        Mathf.Sin(angle) * radii[ring] * unevenEdge));
                }
            }
            for (int ring = 0; ring < heights.Length - 1; ring++)
            {
                for (int i = 0; i < segments; i++)
                {
                    int next = (i + 1) % segments;
                    int lower = ring * segments + i;
                    int lowerNext = ring * segments + next;
                    int upper = (ring + 1) * segments + i;
                    int upperNext = (ring + 1) * segments + next;
                    triangles.AddRange(new[] { lower, upper, lowerNext, lowerNext, upper, upperNext });
                }
            }
            AddCap(triangles, vertices, segments, false);
            AddCap(triangles, vertices, (heights.Length - 1) * segments, true);
            CreateMeshObject(root, "SoftLavaCake", vertices, triangles.ToArray(), ChocolateBrown, MaterialFinish.Meat);
        }

        private static void CreateCakeGlazeAndDrips(GameObject root)
        {
            CreateEllipsoid(root, "GlossyChocolateGlaze", new Vector3(0f, 0.049f, 0f),
                new Vector3(0.034f, 0.003f, 0.034f), new Color(0.28f, 0.09f, 0.045f),
                MaterialFinish.Sauce);

            float[] angles = { -30f, 43f, 128f, 210f };
            float[] dripEnds = { 0.025f, 0.031f, 0.027f, 0.035f };
            for (int drip = 0; drip < angles.Length; drip++)
            {
                float angle = angles[drip] * Mathf.Deg2Rad;
                float radius = 0.034f;
                Vector3[] path =
                {
                    new Vector3(Mathf.Cos(angle) * radius, 0.049f, Mathf.Sin(angle) * radius),
                    new Vector3(Mathf.Cos(angle) * (radius + 0.0005f), 0.044f, Mathf.Sin(angle) * (radius + 0.0005f)),
                    new Vector3(Mathf.Cos(angle) * (radius + 0.0005f), (0.044f + dripEnds[drip]) * 0.5f,
                        Mathf.Sin(angle) * (radius + 0.001f)),
                    new Vector3(Mathf.Cos(angle) * radius, dripEnds[drip], Mathf.Sin(angle) * radius)
                };
                CreateTube(root, "FlowingChocolateDrip", path,
                    new[] { 0.005f, 0.005f, 0.004f, 0.0015f },
                    new Color(0.24f, 0.065f, 0.03f), MaterialFinish.Sauce);
            }
        }

        private static void CreateHemisphere(
            GameObject root,
            string name,
            Vector3 baseCenter,
            float radius,
            Color color,
            int detailSeed)
        {
            const int rings = 10;
            const int segments = 28;
            List<Vector3> vertices = new List<Vector3>();
            List<int> triangles = new List<int>();
            for (int ring = 0; ring <= rings; ring++)
            {
                float latitude = ring / (float)rings * Mathf.PI * 0.5f;
                float ringRadius = radius * Mathf.Cos(latitude);
                float y = baseCenter.y + radius * Mathf.Sin(latitude);
                for (int segment = 0; segment < segments; segment++)
                {
                    float angle = segment * Mathf.PI * 2f / segments;
                    float dimple = 1f + 0.012f * Mathf.Sin(angle * 7f + detailSeed) * Mathf.Cos(latitude * 8f);
                    vertices.Add(new Vector3(
                        baseCenter.x + Mathf.Cos(angle) * ringRadius * dimple,
                        y,
                        baseCenter.z + Mathf.Sin(angle) * ringRadius * dimple));
                }
            }
            for (int ring = 0; ring < rings; ring++)
            {
                for (int segment = 0; segment < segments; segment++)
                {
                    int next = (segment + 1) % segments;
                    int a = ring * segments + segment;
                    int b = (ring + 1) * segments + segment;
                    int c = ring * segments + next;
                    int d = (ring + 1) * segments + next;
                    triangles.AddRange(new[] { a, b, c, c, b, d });
                }
            }
            CreateMeshObject(root, name, vertices, triangles.ToArray(), color, MaterialFinish.Food);
        }

        private static void CreateVanillaSpeckles(GameObject root, Vector3 baseCenter, float radius)
        {
            const int speckleCount = 18;
            const float goldenAngle = 2.39996323f;
            Color vanillaBean = new Color(0.52f, 0.34f, 0.17f);
            for (int i = 0; i < speckleCount; i++)
            {
                float radial = radius * 0.78f * Mathf.Sqrt((i + 0.5f) / speckleCount);
                float angle = i * goldenAngle;
                float x = Mathf.Cos(angle) * radial;
                float z = Mathf.Sin(angle) * radial;
                float surfaceY = baseCenter.y + Mathf.Sqrt(radius * radius - radial * radial);
                CreateEllipsoid(root, "VanillaBeanSpeckle",
                    new Vector3(baseCenter.x + x, surfaceY - 0.00015f, baseCenter.z + z),
                    new Vector3(0.001f, 0.0007f, 0.0008f), vanillaBean);
            }
        }

        private static void CreateWaffleGrid(GameObject root)
        {
            const int resolution = 31;
            List<Vector3> vertices = new List<Vector3>(resolution * resolution);
            List<int> triangles = new List<int>();
            for (int z = 0; z < resolution; z++)
            {
                float pz = z / (float)(resolution - 1);
                float localZ = Mathf.Lerp(-0.057f, 0.057f, pz);
                float cellZ = Mathf.Abs(Mathf.Repeat(pz * 5f + 0.5f, 1f) - 0.5f) * 0.0228f;
                float ridgeZ = 1f - Mathf.Clamp01(cellZ / 0.0045f);
                for (int x = 0; x < resolution; x++)
                {
                    float px = x / (float)(resolution - 1);
                    float localX = Mathf.Lerp(-0.063f, 0.063f, px);
                    float cellX = Mathf.Abs(Mathf.Repeat(px * 5f + 0.5f, 1f) - 0.5f) * 0.0252f;
                    float ridgeX = 1f - Mathf.Clamp01(cellX / 0.0045f);
                    float ridge = Mathf.Max(ridgeX, ridgeZ);
                    float height = 0.043f + Mathf.SmoothStep(0f, 1f, ridge) * 0.01f;
                    vertices.Add(new Vector3(localX, height, localZ));
                }
            }
            for (int z = 0; z < resolution - 1; z++)
            {
                for (int x = 0; x < resolution - 1; x++)
                {
                    int a = z * resolution + x;
                    int b = a + 1;
                    int c = a + resolution;
                    int d = c + 1;
                    triangles.AddRange(new[] { a, c, b, b, c, d });
                }
            }
            CreateMeshObject(root, "RecessedBelgianWaffleGrid", vertices, triangles.ToArray(),
                new Color(0.91f, 0.62f, 0.24f), MaterialFinish.Food);
        }

        private static float WaffleSurfaceY(float x, float z)
        {
            float px = Mathf.InverseLerp(-0.063f, 0.063f, x);
            float pz = Mathf.InverseLerp(-0.057f, 0.057f, z);
            float cellX = Mathf.Abs(Mathf.Repeat(px * 5f + 0.5f, 1f) - 0.5f) * 0.0252f;
            float cellZ = Mathf.Abs(Mathf.Repeat(pz * 5f + 0.5f, 1f) - 0.5f) * 0.0228f;
            float ridgeX = 1f - Mathf.Clamp01(cellX / 0.0045f);
            float ridgeZ = 1f - Mathf.Clamp01(cellZ / 0.0045f);
            return 0.043f + Mathf.SmoothStep(0f, 1f, Mathf.Max(ridgeX, ridgeZ)) * 0.01f;
        }

        private static void CreateBerry(GameObject root, Vector3 center)
        {
            CreateEllipsoid(root, "FreshBerry", center, new Vector3(0.013f, 0.014f, 0.012f),
                BerryRed, MaterialFinish.Sauce);
            float leafY = center.y + 0.011f;
            for (int leaf = 0; leaf < 3; leaf++)
            {
                float angle = leaf * Mathf.PI * 2f / 3f;
                Vector3 leafCenter = new Vector3(
                    center.x + Mathf.Cos(angle) * 0.006f,
                    leafY,
                    center.z + Mathf.Sin(angle) * 0.006f);
                CreateEllipsoid(root, "BerryCalyx", leafCenter,
                    new Vector3(0.006f, 0.002f, 0.003f), HerbGreen);
            }
        }

        private static void CreateLathedCup(
            GameObject root,
            string name,
            float bottomY,
            float topY,
            float bottomRadius,
            float topRadius,
            float wallThickness,
            Color glassColor)
        {
            const int segments = 36;
            float[] heights = { bottomY, topY, topY, bottomY + wallThickness };
            float[] radii =
            {
                bottomRadius,
                topRadius,
                topRadius - wallThickness,
                bottomRadius - wallThickness
            };
            Vector3[] vertices = new Vector3[heights.Length * segments];
            for (int ring = 0; ring < heights.Length; ring++)
            {
                for (int segment = 0; segment < segments; segment++)
                {
                    float angle = segment * Mathf.PI * 2f / segments;
                    vertices[ring * segments + segment] = new Vector3(
                        Mathf.Cos(angle) * radii[ring],
                        heights[ring],
                        Mathf.Sin(angle) * radii[ring]);
                }
            }

            List<int> triangles = new List<int>();
            AddRingSurface(triangles, 0, 1, segments, false);
            AddRingSurface(triangles, 1, 2, segments, false);
            AddRingSurface(triangles, 2, 3, segments, false);
            AddRingSurface(triangles, 3, 0, segments, false);
            CreateMeshObject(root, name, vertices, triangles.ToArray(), glassColor, MaterialFinish.Glass);
        }

        private static void AddRingSurface(List<int> triangles, int firstRing, int secondRing, int segments, bool reverse)
        {
            for (int segment = 0; segment < segments; segment++)
            {
                int next = (segment + 1) % segments;
                int a = firstRing * segments + segment;
                int b = secondRing * segments + segment;
                int c = firstRing * segments + next;
                int d = secondRing * segments + next;
                if (reverse) triangles.AddRange(new[] { a, c, b, c, d, b });
                else triangles.AddRange(new[] { a, b, c, c, b, d });
            }
        }

        private static void CreateTaperedDrink(
            GameObject root,
            string name,
            float bottomY,
            float topY,
            float bottomRadius,
            float topRadius,
            Color color,
            MaterialFinish finish)
        {
            const int segments = 36;
            Vector3[] vertices = new Vector3[segments * 2 + 2];
            for (int segment = 0; segment < segments; segment++)
            {
                float angle = segment * Mathf.PI * 2f / segments;
                float wave = 1f + 0.008f * Mathf.Sin(angle * 5f);
                float x = Mathf.Cos(angle) * bottomRadius * wave;
                float z = Mathf.Sin(angle) * bottomRadius * wave;
                vertices[segment] = new Vector3(x, bottomY, z);
                vertices[segments + segment] = new Vector3(
                    Mathf.Cos(angle) * topRadius * wave, topY, Mathf.Sin(angle) * topRadius * wave);
            }
            vertices[segments * 2] = new Vector3(0f, bottomY, 0f);
            vertices[segments * 2 + 1] = new Vector3(0f, topY, 0f);
            List<int> triangles = new List<int>();
            for (int segment = 0; segment < segments; segment++)
            {
                int next = (segment + 1) % segments;
                triangles.AddRange(new[]
                {
                    segment, segments + segment, next,
                    next, segments + segment, segments + next,
                    segments * 2, segment, next,
                    segments * 2 + 1, segments + next, segments + segment
                });
            }
            CreateMeshObject(root, name, vertices, triangles.ToArray(), color, finish);
        }

        private static void CreateWhippedCream(GameObject root, Vector3 baseCenter, float radius, float height)
        {
            const int segments = 32;
            float[] heightRatios = { 0f, 0.12f, 0.34f, 0.57f, 0.78f, 0.93f, 1f };
            float[] radiusRatios = { 0.92f, 1f, 0.82f, 0.6f, 0.39f, 0.18f, 0.015f };
            List<Vector3> vertices = new List<Vector3>();
            List<int> triangles = new List<int>();
            for (int ring = 0; ring < heightRatios.Length; ring++)
            {
                for (int segment = 0; segment < segments; segment++)
                {
                    float angle = segment * Mathf.PI * 2f / segments;
                    float twist = heightRatios[ring] * Mathf.PI * 2.2f;
                    float radiusVariation = 1f + 0.025f * Mathf.Sin(angle * 5f + twist);
                    float r = radius * radiusRatios[ring] * radiusVariation;
                    vertices.Add(new Vector3(
                        baseCenter.x + Mathf.Cos(angle + twist * 0.12f) * r,
                        baseCenter.y + height * heightRatios[ring],
                        baseCenter.z + Mathf.Sin(angle + twist * 0.12f) * r));
                }
            }
            for (int ring = 0; ring < heightRatios.Length - 1; ring++)
            {
                for (int segment = 0; segment < segments; segment++)
                {
                    int next = (segment + 1) % segments;
                    int a = ring * segments + segment;
                    int b = (ring + 1) * segments + segment;
                    int c = ring * segments + next;
                    int d = (ring + 1) * segments + next;
                    triangles.AddRange(new[] { a, b, c, c, b, d });
                }
            }
            int bottomCenter = vertices.Count;
            vertices.Add(baseCenter);
            int topCenter = vertices.Count;
            vertices.Add(baseCenter + Vector3.up * height);
            for (int segment = 0; segment < segments; segment++)
            {
                int next = (segment + 1) % segments;
                int topRingStart = (heightRatios.Length - 1) * segments;
                triangles.AddRange(new[]
                {
                    bottomCenter, segment, next,
                    topCenter, topRingStart + next, topRingStart + segment
                });
            }
            CreateMeshObject(root, "TieredWhippedCream", vertices, triangles.ToArray(),
                new Color(1f, 0.97f, 0.86f), MaterialFinish.Sauce);
        }

        private static void CreateEllipseLoop(
            GameObject root,
            string name,
            float radiusX,
            float radiusZ,
            float y,
            float tubeRadius,
            Color color)
        {
            const int segments = 32;
            Vector3[] points = new Vector3[segments + 1];
            float[] radii = new float[segments + 1];
            for (int i = 0; i <= segments; i++)
            {
                float angle = i * Mathf.PI * 2f / segments;
                points[i] = new Vector3(Mathf.Cos(angle) * radiusX, y, Mathf.Sin(angle) * radiusZ);
                radii[i] = tubeRadius;
            }
            CreateTube(root, name, points, radii, color, MaterialFinish.Food, true);
        }

        private static void CreatePizzaWedge(
            GameObject parent,
            string objectName,
            float halfWidth,
            float tipZ,
            float backZ,
            float bottomY,
            float topY,
            Color color)
        {
            GameObject wedge = new GameObject(objectName, typeof(MeshFilter), typeof(MeshRenderer));
            wedge.transform.SetParent(parent.transform, false);

            Mesh mesh = new Mesh { name = objectName + "Mesh" };
            mesh.vertices = new[]
            {
                new Vector3(-halfWidth, bottomY, backZ),
                new Vector3(halfWidth, bottomY, backZ),
                new Vector3(0f, bottomY, tipZ),
                new Vector3(-halfWidth, topY, backZ),
                new Vector3(halfWidth, topY, backZ),
                new Vector3(0f, topY, tipZ)
            };
            mesh.triangles = new[]
            {
                3, 4, 5, 0, 2, 1,
                0, 1, 4, 0, 4, 3,
                0, 3, 5, 0, 5, 2,
                1, 2, 5, 1, 5, 4
            };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            GeneratedMeshes.Add(mesh);
            wedge.GetComponent<MeshFilter>().sharedMesh = mesh;
            wedge.GetComponent<MeshRenderer>().sharedMaterial = GetMaterial(color);
        }

        private static GameObject CreateMeshObject(
            GameObject parent,
            string objectName,
            Vector3[] vertices,
            int[] triangles,
            Color color,
            MaterialFinish finish = MaterialFinish.Food)
        {
            return CreateMeshObject(parent, objectName, new List<Vector3>(vertices), triangles, color, finish);
        }

        private static GameObject CreateMeshObject(
            GameObject parent,
            string objectName,
            List<Vector3> vertices,
            int[] triangles,
            Color color,
            MaterialFinish finish = MaterialFinish.Food)
        {
            if (!HasOnlyFiniteVertices(vertices))
            {
                Debug.LogError($"[ProceduralMenuModelFactory] Mesh '{objectName}' contains invalid vertex coordinates.");
                return null;
            }

            GameObject meshObject = new GameObject(objectName, typeof(MeshFilter), typeof(MeshRenderer));
            meshObject.transform.SetParent(parent.transform, false);
            Mesh mesh = new Mesh { name = objectName + "Mesh" };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(new List<int>(triangles), 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            GeneratedMeshes.Add(mesh);
            meshObject.GetComponent<MeshFilter>().sharedMesh = mesh;
            meshObject.GetComponent<MeshRenderer>().sharedMaterial = GetMaterial(color, false, finish);
            return meshObject;
        }

        private static bool HasOnlyFiniteVertices(List<Vector3> vertices)
        {
            for (int i = 0; i < vertices.Count; i++)
            {
                Vector3 vertex = vertices[i];
                if (float.IsNaN(vertex.x) || float.IsInfinity(vertex.x) ||
                    float.IsNaN(vertex.y) || float.IsInfinity(vertex.y) ||
                    float.IsNaN(vertex.z) || float.IsInfinity(vertex.z))
                {
                    return false;
                }
            }
            return true;
        }

        private static GameObject CreateEllipsoid(
            GameObject parent,
            string name,
            Vector3 center,
            Vector3 radii,
            Color color,
            MaterialFinish finish = MaterialFinish.Food)
        {
            const int latitudeCount = 12;
            const int longitudeCount = 24;
            List<Vector3> vertices = new List<Vector3>();
            List<int> triangles = new List<int>();
            for (int latitude = 0; latitude <= latitudeCount; latitude++)
            {
                float pitch = -Mathf.PI * 0.5f + Mathf.PI * latitude / latitudeCount;
                float ringRadius = Mathf.Cos(pitch);
                for (int longitude = 0; longitude < longitudeCount; longitude++)
                {
                    float angle = longitude * Mathf.PI * 2f / longitudeCount;
                    vertices.Add(center + new Vector3(
                        Mathf.Cos(angle) * ringRadius * radii.x,
                        Mathf.Sin(pitch) * radii.y,
                        Mathf.Sin(angle) * ringRadius * radii.z));
                }
            }
            for (int latitude = 0; latitude < latitudeCount; latitude++)
            {
                for (int longitude = 0; longitude < longitudeCount; longitude++)
                {
                    int next = (longitude + 1) % longitudeCount;
                    int a = latitude * longitudeCount + longitude;
                    int b = (latitude + 1) * longitudeCount + longitude;
                    int c = latitude * longitudeCount + next;
                    int d = (latitude + 1) * longitudeCount + next;
                    triangles.AddRange(new[] { a, b, c, c, b, d });
                }
            }
            return CreateMeshObject(parent, name, vertices, triangles.ToArray(), color, finish);
        }

        private static GameObject CreateTube(
            GameObject parent,
            string name,
            Vector3[] points,
            float[] radii,
            Color color,
            MaterialFinish finish = MaterialFinish.Food,
            bool closed = false)
        {
            if (points == null || radii == null || points.Length < 2 || points.Length != radii.Length)
            {
                Debug.LogError($"[ProceduralMenuModelFactory] Invalid tube geometry for {name}.");
                return null;
            }

            const int sides = 8;
            int pathCount = closed && (points[0] - points[points.Length - 1]).sqrMagnitude < 0.000001f
                ? points.Length - 1
                : points.Length;
            if (pathCount < 3 && closed)
            {
                Debug.LogError($"[ProceduralMenuModelFactory] Closed tube {name} needs at least 3 points.");
                return null;
            }

            List<Vector3> vertices = new List<Vector3>(pathCount * sides);
            List<int> triangles = new List<int>();
            for (int i = 0; i < pathCount; i++)
            {
                int previous = closed ? (i - 1 + pathCount) % pathCount : Mathf.Max(0, i - 1);
                int next = closed ? (i + 1) % pathCount : Mathf.Min(pathCount - 1, i + 1);
                Vector3 tangent = points[next] - points[previous];
                if (tangent.sqrMagnitude > 1e-6f)
                {
                    tangent.Normalize();
                }
                else
                {
                    tangent = points[next] - points[i];
                    if (tangent.sqrMagnitude > 1e-6f)
                    {
                        tangent.Normalize();
                    }
                    else
                    {
                        tangent = points[i] - points[previous];
                        if (tangent.sqrMagnitude > 1e-6f) tangent.Normalize();
                        else tangent = Vector3.forward;
                    }
                }

                Vector3 side = Vector3.Cross(tangent, Vector3.up);
                if (side.sqrMagnitude < 0.0001f) side = Vector3.Cross(tangent, Vector3.right);
                if (side.sqrMagnitude > 1e-6f) side.Normalize();
                else side = Vector3.forward;

                Vector3 up = Vector3.Cross(side, tangent);
                if (up.sqrMagnitude > 1e-6f) up.Normalize();
                else up = Vector3.up;

                for (int sideIndex = 0; sideIndex < sides; sideIndex++)
                {
                    float angle = sideIndex * Mathf.PI * 2f / sides;
                    Vector3 offset = side * Mathf.Cos(angle) + up * Mathf.Sin(angle);
                    vertices.Add(points[i] + offset * radii[i]);
                }
            }

            int segmentCount = closed ? pathCount : pathCount - 1;
            for (int i = 0; i < segmentCount; i++)
            {
                int nextPath = (i + 1) % pathCount;
                for (int sideIndex = 0; sideIndex < sides; sideIndex++)
                {
                    int nextSide = (sideIndex + 1) % sides;
                    int a = i * sides + sideIndex;
                    int b = nextPath * sides + sideIndex;
                    int c = i * sides + nextSide;
                    int d = nextPath * sides + nextSide;
                    triangles.AddRange(new[] { a, b, c, c, b, d });
                }
            }
            if (!closed)
            {
                int startCenter = vertices.Count;
                vertices.Add(points[0]);
                int endCenter = vertices.Count;
                vertices.Add(points[pathCount - 1]);
                for (int sideIndex = 0; sideIndex < sides; sideIndex++)
                {
                    int nextSide = (sideIndex + 1) % sides;
                    triangles.AddRange(new[]
                    {
                        startCenter, sideIndex, nextSide,
                        endCenter, (pathCount - 1) * sides + nextSide,
                        (pathCount - 1) * sides + sideIndex
                    });
                }
            }
            return CreateMeshObject(parent, name, vertices, triangles.ToArray(), color, finish);
        }

        private static GameObject CreatePart(
            GameObject parent,
            string objectName,
            PrimitiveType primitive,
            Vector3 localPosition,
            Vector3 localScale,
            Color color,
            Vector3 localEulerAngles = default(Vector3),
            bool transparent = false,
            MaterialFinish finish = MaterialFinish.Food)
        {
            GameObject part = GameObject.CreatePrimitive(primitive);
            part.name = objectName;
            part.transform.SetParent(parent.transform, false);
            part.transform.localPosition = localPosition;
            part.transform.localRotation = Quaternion.Euler(localEulerAngles);
            part.transform.localScale = localScale;

            Collider partCollider = part.GetComponent<Collider>();
            if (partCollider != null) Object.Destroy(partCollider);

            Renderer partRenderer = part.GetComponent<Renderer>();
            if (partRenderer != null) partRenderer.sharedMaterial = GetMaterial(color, transparent, finish);
            return part;
        }

        private static Material GetMaterial(
            Color color,
            bool transparent = false,
            MaterialFinish finish = MaterialFinish.Food)
        {
            bool useTransparency = transparent || finish == MaterialFinish.Glass;
            Color32 colorKey = color;
            string key = $"{colorKey.r}_{colorKey.g}_{colorKey.b}_{colorKey.a}_{(int)finish}_{useTransparency}";
            if (Materials.TryGetValue(key, out Material cachedMaterial))
            {
                return cachedMaterial;
            }

            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader == null)
            {
                Debug.LogError("[ProceduralMenuModelFactory] No supported material shader is available.");
                return null;
            }

            Material material = new Material(shader)
            {
                name = useTransparency ? "ARMenu Procedural Glass" : $"ARMenu Procedural {finish}",
                color = color
            };
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            float metallic = finish == MaterialFinish.Meat ? 0.04f : 0.02f;
            float smoothness = finish == MaterialFinish.Sauce ? 0.82f
                : finish == MaterialFinish.Meat ? 0.48f
                : finish == MaterialFinish.Glass ? 0.92f
                : 0.34f;
            if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
            if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", smoothness);

            if (useTransparency)
            {
                material.SetOverrideTag("RenderType", "Transparent");
                if (material.HasProperty("_Mode")) material.SetFloat("_Mode", 3f);
                if (material.HasProperty("_Surface")) material.SetFloat("_Surface", 1f);
                if (material.HasProperty("_Blend")) material.SetFloat("_Blend", 0f);
                if (material.HasProperty("_SrcBlend")) material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
                if (material.HasProperty("_DstBlend")) material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                if (material.HasProperty("_ZWrite")) material.SetFloat("_ZWrite", 0f);
                material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                material.EnableKeyword("_ALPHABLEND_ON");
                material.DisableKeyword("_ALPHATEST_ON");
                material.renderQueue = (int)RenderQueue.Transparent;
            }

            Materials.Add(key, material);
            return material;
        }

        private static string GetModelName(int menuIndex)
        {
            switch (menuIndex)
            {
                case 1: return "Food_02_Pizza";
                case 2: return "Food_03_Steak";
                case 3: return "Food_04_Carbonara";
                case 4: return "Food_05_Tenders";
                case 5: return "Food_06_Croissant";
                case 6: return "Food_07_LavaCake";
                case 7: return "Food_08_Waffle";
                case 8: return "Food_09_Macchiato";
                case 9: return "Food_10_Freakshake";
                default: return "Food_Procedural";
            }
        }

    }
}
