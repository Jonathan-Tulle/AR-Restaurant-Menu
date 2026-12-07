using System;
using System.Collections.Generic;
using UnityEngine;

namespace ARMenu.Data
{
    public enum FoodCategory
    {
        MainCourse,
        PastryAndDessert,
        Beverage
    }

    [System.Flags]
    public enum AllergenType
    {
        None = 0,
        Gluten = 1 << 0,
        Dairy = 1 << 1,
        Nuts = 1 << 2,
        Seafood = 1 << 3,
        Eggs = 1 << 4
    }

    [System.Serializable]
    public class IngredientCalloutData
    {
        public string ingredientName;
        public int estimatedCalories;
        public AllergenType allergens;
        public Vector3 localPosition;
    }

    [System.Serializable]
    public class MenuItemData
    {
        [Header("Identity")]
        public string id;                  // e.g. "MKR-01"
        public string menuName;            // e.g. "Gourmet Beef Burger"
        public FoodCategory category;
        public string description;

        [Header("Pricing & Nutrition")]
        public double price;               // in IDR, e.g. 65000
        public int calories;               // in kcal, e.g. 620
        public int spicyLevel;             // 0 to 3
        public AllergenType allergens;
        public List<IngredientCalloutData> ingredientCallouts = new List<IngredientCalloutData>();

        [Header("AR Configuration")]
        public string markerTargetName;    // Vuforia Image Target name
        public Vector3 defaultScale = Vector3.one;
        public float realWorldPlateDiameterMeters = 0.22f; // Real scale (22 cm)
        
        [Header("Compliance & Asset Info")]
        public string creatorName;         // e.g. "Anggota Tim 1"
        public string licenseType;         // e.g. "Original 100% Tim"

        public string GetFormattedPrice()
        {
            return string.Format(new System.Globalization.CultureInfo("id-ID"), "Rp {0:N0}", price);
        }

        public string GetAllergensString()
        {
            var list = GetLocalizedAllergenList();
            if (list.Count == 0) return "Bebas Alergen Utama";
            return string.Join(", ", list);
        }

        public List<string> GetLocalizedAllergenList()
        {
            var list = new List<string>();
            if (allergens == AllergenType.None) return list;
            if ((allergens & AllergenType.Gluten) != 0) list.Add("Gluten");
            if ((allergens & AllergenType.Dairy) != 0) list.Add("Susu");
            if ((allergens & AllergenType.Nuts) != 0) list.Add("Kacang");
            if ((allergens & AllergenType.Seafood) != 0) list.Add("Seafood");
            if ((allergens & AllergenType.Eggs) != 0) list.Add("Telur");
            return list;
        }
    }
}
