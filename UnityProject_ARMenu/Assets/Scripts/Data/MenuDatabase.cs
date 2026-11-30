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

            menuCatalog = new List<MenuItemData>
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
                    allergens = AllergenType.Dairy,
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
