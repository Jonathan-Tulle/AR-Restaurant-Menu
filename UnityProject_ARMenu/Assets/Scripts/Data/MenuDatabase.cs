using System.Collections.Generic;
using UnityEngine;

namespace ARMenu.Data
{
    public class MenuDatabase : MonoBehaviour
    {
        public static MenuDatabase Instance { get; private set; }

        [SerializeField]
        private List<MenuItemData> menuCatalog = new List<MenuItemData>();

        public List<MenuItemData> AllMenus => menuCatalog;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            InitializeDefaultCatalog();
        }

        private void InitializeDefaultCatalog()
        {
            if (menuCatalog != null && menuCatalog.Count >= 10) return;

            menuCatalog = CreateDefaultCatalog();
        }

        public static List<MenuItemData> CreateDefaultCatalog()
        {
            return new List<MenuItemData>
            {
                new MenuItemData
                {
                    id = "MKR-01",
                    menuName = "Gourmet Beef Burger + Fries",
                    category = FoodCategory.MainCourse,
                    description = "Patty daging sapi Australia 150g dengan keju cheddar leleh, caramelized onion, dan kentang goreng renyah.",
                    price = 68000,
                    calories = 720,
                    spicyLevel = 1,
                    allergens = AllergenType.Gluten | AllergenType.Dairy,
                    ingredientCallouts = new List<IngredientCalloutData>
                    {
                        new IngredientCalloutData { ingredientName = "Patty Sapi", estimatedCalories = 320, allergens = AllergenType.None, localPosition = new Vector3(0f, 0.048f, 0f) },
                        new IngredientCalloutData { ingredientName = "Keju Cheddar", estimatedCalories = 110, allergens = AllergenType.Dairy, localPosition = new Vector3(-0.035f, 0.062f, -0.02f) },
                        new IngredientCalloutData { ingredientName = "Roti Brioche & Kentang", estimatedCalories = 290, allergens = AllergenType.Gluten, localPosition = new Vector3(0f, 0.082f, 0.005f) }
                    },
                    markerTargetName = "Marker_01_Burger",
                    creatorName = "Anggota Tim 1 (3D Modeler)",
                    licenseType = "Mandiri (100% Karya Asli Tim)"
                },
                new MenuItemData
                {
                    id = "MKR-02",
                    menuName = "Pepperoni Pizza Slice",
                    category = FoodCategory.MainCourse,
                    description = "Sepotong pizza tipis renyah gaya New York dengan keju mozzarella melimpah dan irisan pepperoni premium.",
                    price = 45000,
                    calories = 480,
                    spicyLevel = 0,
                    allergens = AllergenType.Gluten | AllergenType.Dairy,
                    ingredientCallouts = new List<IngredientCalloutData>
                    {
                        new IngredientCalloutData { ingredientName = "Adonan Pizza", estimatedCalories = 190, allergens = AllergenType.Gluten, localPosition = new Vector3(0f, 0.032f, 0.015f) },
                        new IngredientCalloutData { ingredientName = "Keju Mozzarella", estimatedCalories = 160, allergens = AllergenType.Dairy, localPosition = new Vector3(0f, 0.038f, -0.02f) },
                        new IngredientCalloutData { ingredientName = "Pepperoni & Saus", estimatedCalories = 130, allergens = AllergenType.None, localPosition = new Vector3(-0.028f, 0.044f, -0.035f) }
                    },
                    markerTargetName = "Marker_02_Pizza",
                    creatorName = "Anggota Tim 1 (3D Modeler)",
                    licenseType = "Mandiri (100% Karya Asli Tim)"
                },
                new MenuItemData
                {
                    id = "MKR-03",
                    menuName = "Sirloin Steak with Herb Butter",
                    category = FoodCategory.MainCourse,
                    description = "Daging sirloin panggang kematangan medium-well dengan lelehan garlic herb butter dan roasted potato wedges.",
                    price = 115000,
                    calories = 650,
                    spicyLevel = 0,
                    allergens = AllergenType.Dairy,
                    ingredientCallouts = new List<IngredientCalloutData>
                    {
                        new IngredientCalloutData { ingredientName = "Daging Sirloin", estimatedCalories = 430, allergens = AllergenType.None, localPosition = new Vector3(-0.018f, 0.058f, 0f) },
                        new IngredientCalloutData { ingredientName = "Herb Butter", estimatedCalories = 90, allergens = AllergenType.Dairy, localPosition = new Vector3(-0.005f, 0.077f, -0.008f) },
                        new IngredientCalloutData { ingredientName = "Potato Wedges", estimatedCalories = 130, allergens = AllergenType.None, localPosition = new Vector3(0.078f, 0.032f, 0.02f) }
                    },
                    markerTargetName = "Marker_03_Steak",
                    creatorName = "Anggota Tim 1 (3D Modeler)",
                    licenseType = "Mandiri (100% Karya Asli Tim)"
                },
                new MenuItemData
                {
                    id = "MKR-04",
                    menuName = "Spaghetti Creamy Carbonara",
                    category = FoodCategory.MainCourse,
                    description = "Pasta al dente dengan saus carbonara krim kuning telur asli, taburan smoked beef iris dan keju parmesan parut.",
                    price = 55000,
                    calories = 590,
                    spicyLevel = 0,
                    allergens = AllergenType.Gluten | AllergenType.Dairy | AllergenType.Eggs,
                    ingredientCallouts = new List<IngredientCalloutData>
                    {
                        new IngredientCalloutData { ingredientName = "Pasta Spaghetti", estimatedCalories = 250, allergens = AllergenType.Gluten, localPosition = new Vector3(0.005f, 0.069f, 0.005f) },
                        new IngredientCalloutData { ingredientName = "Saus Carbonara", estimatedCalories = 230, allergens = AllergenType.Dairy | AllergenType.Eggs, localPosition = new Vector3(0f, 0.083f, -0.01f) },
                        new IngredientCalloutData { ingredientName = "Smoked Beef & Parmesan", estimatedCalories = 110, allergens = AllergenType.Dairy, localPosition = new Vector3(-0.043f, 0.068f, 0.018f) }
                    },
                    markerTargetName = "Marker_04_Carbonara",
                    creatorName = "Anggota Tim 1 (3D Modeler)",
                    licenseType = "Mandiri (100% Karya Asli Tim)"
                },
                new MenuItemData
                {
                    id = "MKR-05",
                    menuName = "Crispy Chicken Tenders Basket",
                    category = FoodCategory.MainCourse,
                    description = "Fillet dada ayam renyah keemasan disajikan dalam keranjang kayu dengan saus honey mustard dan coleslaw.",
                    price = 42000,
                    calories = 510,
                    spicyLevel = 1,
                    allergens = AllergenType.Gluten | AllergenType.Eggs,
                    ingredientCallouts = new List<IngredientCalloutData>
                    {
                        new IngredientCalloutData { ingredientName = "Chicken Tenders", estimatedCalories = 300, allergens = AllergenType.Gluten | AllergenType.Eggs, localPosition = new Vector3(0f, 0.061f, -0.012f) },
                        new IngredientCalloutData { ingredientName = "Saus Honey Mustard", estimatedCalories = 90, allergens = AllergenType.Eggs, localPosition = new Vector3(0.078f, 0.043f, 0.045f) },
                        new IngredientCalloutData { ingredientName = "Coleslaw", estimatedCalories = 120, allergens = AllergenType.None, localPosition = new Vector3(-0.075f, 0.043f, 0.045f) }
                    },
                    markerTargetName = "Marker_05_Tenders",
                    creatorName = "Anggota Tim 1 (3D Modeler)",
                    licenseType = "Mandiri (100% Karya Asli Tim)"
                },
                new MenuItemData
                {
                    id = "MKR-06",
                    menuName = "Golden Butter Croissant",
                    category = FoodCategory.PastryAndDessert,
                    description = "Pastry Prancis renyah berlapis dengan aroma butter New Zealand murni, dipanggang segar setiap pagi.",
                    price = 28000,
                    calories = 290,
                    spicyLevel = 0,
                    allergens = AllergenType.Gluten | AllergenType.Dairy | AllergenType.Eggs,
                    ingredientCallouts = new List<IngredientCalloutData>
                    {
                        new IngredientCalloutData { ingredientName = "Pastry Croissant", estimatedCalories = 180, allergens = AllergenType.Gluten, localPosition = new Vector3(0f, 0.052f, 0.016f) },
                        new IngredientCalloutData { ingredientName = "Lapisan Butter", estimatedCalories = 80, allergens = AllergenType.Dairy, localPosition = new Vector3(-0.035f, 0.046f, 0.011f) },
                        new IngredientCalloutData { ingredientName = "Olesan Telur", estimatedCalories = 30, allergens = AllergenType.Eggs, localPosition = new Vector3(0.035f, 0.046f, 0.011f) }
                    },
                    markerTargetName = "Marker_06_Croissant",
                    creatorName = "Anggota Tim 2 (3D Modeler)",
                    licenseType = "Mandiri (100% Karya Asli Tim)"
                },
                new MenuItemData
                {
                    id = "MKR-07",
                    menuName = "Chocolate Lava Cake + Ice Cream",
                    category = FoodCategory.PastryAndDessert,
                    description = "Kue cokelat Belgia hangat dengan lelehan cokelat di bagian dalam, disajikan dengan satu scoop es krim vanila.",
                    price = 38000,
                    calories = 440,
                    spicyLevel = 0,
                    allergens = AllergenType.Gluten | AllergenType.Dairy | AllergenType.Eggs,
                    ingredientCallouts = new List<IngredientCalloutData>
                    {
                        new IngredientCalloutData { ingredientName = "Cake Cokelat", estimatedCalories = 220, allergens = AllergenType.Gluten | AllergenType.Eggs, localPosition = new Vector3(-0.036f, 0.032f, 0f) },
                        new IngredientCalloutData { ingredientName = "Cokelat Lava", estimatedCalories = 120, allergens = AllergenType.Dairy, localPosition = new Vector3(0.029f, 0.038f, -0.017f) },
                        new IngredientCalloutData { ingredientName = "Es Krim Vanila", estimatedCalories = 100, allergens = AllergenType.Dairy, localPosition = new Vector3(0.008f, 0.073f, 0.005f) }
                    },
                    markerTargetName = "Marker_07_LavaCake",
                    creatorName = "Anggota Tim 2 (3D Modeler)",
                    licenseType = "Mandiri (100% Karya Asli Tim)"
                },
                new MenuItemData
                {
                    id = "MKR-08",
                    menuName = "Belgian Waffle with Berry Topping",
                    category = FoodCategory.PastryAndDessert,
                    description = "Waffle Belgia karamel renyah dengan siraman saus buah beri segar, madu hutan, dan taburan gula halus.",
                    price = 36000,
                    calories = 380,
                    spicyLevel = 0,
                    allergens = AllergenType.Gluten | AllergenType.Dairy | AllergenType.Eggs,
                    ingredientCallouts = new List<IngredientCalloutData>
                    {
                        new IngredientCalloutData { ingredientName = "Adonan Waffle", estimatedCalories = 210, allergens = AllergenType.Gluten | AllergenType.Eggs, localPosition = new Vector3(-0.04f, 0.045f, 0.025f) },
                        new IngredientCalloutData { ingredientName = "Waffle & Butter", estimatedCalories = 90, allergens = AllergenType.Dairy, localPosition = new Vector3(0.04f, 0.047f, -0.025f) },
                        new IngredientCalloutData { ingredientName = "Berry & Madu", estimatedCalories = 80, allergens = AllergenType.None, localPosition = new Vector3(0f, 0.07f, -0.025f) }
                    },
                    markerTargetName = "Marker_08_Waffle",
                    creatorName = "Anggota Tim 2 (3D Modeler)",
                    licenseType = "Mandiri (100% Karya Asli Tim)"
                },
                new MenuItemData
                {
                    id = "MKR-09",
                    menuName = "Iced Caramel Macchiato",
                    category = FoodCategory.Beverage,
                    description = "Espresso robusta-arabika ganda dengan susu segar dingin, vanilla syrup, dan drizzle saus karamel pekat.",
                    price = 32000,
                    calories = 190,
                    spicyLevel = 0,
                    allergens = AllergenType.Dairy,
                    ingredientCallouts = new List<IngredientCalloutData>
                    {
                        new IngredientCalloutData { ingredientName = "Espresso", estimatedCalories = 10, allergens = AllergenType.None, localPosition = new Vector3(0f, 0.149f, 0f) },
                        new IngredientCalloutData { ingredientName = "Susu", estimatedCalories = 120, allergens = AllergenType.Dairy, localPosition = new Vector3(0f, 0.075f, 0f) },
                        new IngredientCalloutData { ingredientName = "Saus Karamel", estimatedCalories = 60, allergens = AllergenType.Dairy, localPosition = new Vector3(0.03f, 0.181f, 0.018f) }
                    },
                    markerTargetName = "Marker_09_Macchiato",
                    creatorName = "Anggota Tim 2 (3D Modeler)",
                    licenseType = "Mandiri (100% Karya Asli Tim)"
                },
                new MenuItemData
                {
                    id = "MKR-10",
                    menuName = "Strawberry Freakshake Jumbo",
                    category = FoodCategory.Beverage,
                    description = "Milkshake stroberi kental dingin dengan topping whipped cream melimpah, marshmallow, dan wafer stick.",
                    price = 38000,
                    calories = 360,
                    spicyLevel = 0,
                    allergens = AllergenType.Gluten | AllergenType.Dairy,
                    ingredientCallouts = new List<IngredientCalloutData>
                    {
                        new IngredientCalloutData { ingredientName = "Milkshake Stroberi", estimatedCalories = 200, allergens = AllergenType.Dairy, localPosition = new Vector3(0f, 0.105f, 0f) },
                        new IngredientCalloutData { ingredientName = "Whipped Cream", estimatedCalories = 90, allergens = AllergenType.Dairy, localPosition = new Vector3(0f, 0.22f, 0f) },
                        new IngredientCalloutData { ingredientName = "Wafer Stick", estimatedCalories = 70, allergens = AllergenType.Gluten | AllergenType.Dairy, localPosition = new Vector3(0.035f, 0.255f, -0.015f) }
                    },
                    markerTargetName = "Marker_10_Freakshake",
                    creatorName = "Anggota Tim 2 (3D Modeler)",
                    licenseType = "Mandiri (100% Karya Asli Tim)"
                }
            };
        }

        public MenuItemData GetMenuById(string id)
        {
            return menuCatalog.Find(m => m.id == id);
        }

        public MenuItemData GetMenuByMarkerName(string markerName)
        {
            return menuCatalog.Find(m => m.markerTargetName == markerName);
        }
    }
}
