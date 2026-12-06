using System.Collections.Generic;
using UnityEngine;

namespace ARMenu.Core
{
    [System.Serializable]
    public class AssetLicenseEntry
    {
        public string assetId;
        public string assetName;
        public string category;       // 3D Visual, Marker 2D, UI/UX, Audio
        public string authorOrSource; // e.g. "Anggota Tim 1" or "Google Fonts"
        public bool isSelfMade;       // true = 100% mandiri, false = eksternal legal
        public string licenseType;    // "Karya Asli Tim", "CC0", "Apache 2.0"
        public string sourceUrl;
    }

    public class LicenseAuditor : MonoBehaviour
    {
        [Header("Asset Compliance Register (80/20 Rule)")]
        [SerializeField] private List<AssetLicenseEntry> registry = new List<AssetLicenseEntry>();

        public IReadOnlyList<AssetLicenseEntry> Registry
        {
            get
            {
                InitializeDefaultRegistry();
                return registry;
            }
        }

        private void Awake()
        {
            InitializeDefaultRegistry();
        }

        private void InitializeDefaultRegistry()
        {
            if (registry != null && registry.Count > 0) return;

            registry = new List<AssetLicenseEntry>
            {
                // 10 3D Models (100% Mandiri)
                new AssetLicenseEntry { assetId="AST-3D-01", assetName="3D Beef Burger Model", category="3D Visual", authorOrSource="Anggota Tim 1 (Blender)", isSelfMade=true, licenseType="Karya Asli Tim" },
                new AssetLicenseEntry { assetId="AST-3D-02", assetName="3D Pizza Slice Model", category="3D Visual", authorOrSource="Anggota Tim 1 (Blender)", isSelfMade=true, licenseType="Karya Asli Tim" },
                new AssetLicenseEntry { assetId="AST-3D-03", assetName="3D Sirloin Steak Model", category="3D Visual", authorOrSource="Anggota Tim 1 (Blender)", isSelfMade=true, licenseType="Karya Asli Tim" },
                new AssetLicenseEntry { assetId="AST-3D-04", assetName="3D Carbonara Pasta Model", category="3D Visual", authorOrSource="Anggota Tim 1 (Blender)", isSelfMade=true, licenseType="Karya Asli Tim" },
                new AssetLicenseEntry { assetId="AST-3D-05", assetName="3D Chicken Tenders Model", category="3D Visual", authorOrSource="Anggota Tim 1 (Blender)", isSelfMade=true, licenseType="Karya Asli Tim" },
                new AssetLicenseEntry { assetId="AST-3D-06", assetName="3D Butter Croissant Model", category="3D Visual", authorOrSource="Anggota Tim 2 (Blender)", isSelfMade=true, licenseType="Karya Asli Tim" },
                new AssetLicenseEntry { assetId="AST-3D-07", assetName="3D Lava Cake Model", category="3D Visual", authorOrSource="Anggota Tim 2 (Blender)", isSelfMade=true, licenseType="Karya Asli Tim" },
                new AssetLicenseEntry { assetId="AST-3D-08", assetName="3D Belgian Waffle Model", category="3D Visual", authorOrSource="Anggota Tim 2 (Blender)", isSelfMade=true, licenseType="Karya Asli Tim" },
                new AssetLicenseEntry { assetId="AST-3D-09", assetName="3D Caramel Macchiato Model", category="3D Visual", authorOrSource="Anggota Tim 2 (Blender)", isSelfMade=true, licenseType="Karya Asli Tim" },
                new AssetLicenseEntry { assetId="AST-3D-10", assetName="3D Strawberry Shake Model", category="3D Visual", authorOrSource="Anggota Tim 2 (Blender)", isSelfMade=true, licenseType="Karya Asli Tim" },
                
                // 10 Marker 2D (100% Mandiri)
                new AssetLicenseEntry { assetId="AST-MKR-01to10", assetName="10 Image Target Menu Cards (MKR-01 s/d MKR-10)", category="Marker 2D", authorOrSource="Anggota Tim 3 (Desain Mandiri)", isSelfMade=true, licenseType="Karya Asli Tim" },
                
                // UI & Audio
                new AssetLicenseEntry { assetId="AST-UI-01", assetName="UI Canvas Layout & Editorial Panels", category="UI/UX", authorOrSource="Anggota Tim 3 (Desain Mandiri)", isSelfMade=true, licenseType="Karya Asli Tim" },
                new AssetLicenseEntry { assetId="AST-UI-02", assetName="Navigational Vector Icons", category="UI/UX", authorOrSource="Google Material Symbols", isSelfMade=false, licenseType="Apache 2.0", sourceUrl="https://fonts.google.com/icons" },
                new AssetLicenseEntry { assetId="AST-3D-11", assetName="Procedural 3D Ingredient Callouts", category="3D Visual/UI", authorOrSource="Tim (Procedural C#)", isSelfMade=true, licenseType="Karya Asli Tim" },
                new AssetLicenseEntry { assetId="AST-AUD-01", assetName="Button Click SFX", category="Audio", authorOrSource="Freesound.org", isSelfMade=false, licenseType="CC0 1.0 Universal", sourceUrl="https://freesound.org" },
                new AssetLicenseEntry { assetId="AST-AUD-02", assetName="Foley Order Chime", category="Audio", authorOrSource="Anggota Tim 2 (Synthesizer)", isSelfMade=true, licenseType="Karya Asli Tim" }
            };
        }

        public float GetSelfMadePercentage()
        {
            if (registry == null || registry.Count == 0) return 100f;
            int selfCount = 0;
            foreach (var item in registry)
            {
                if (item.isSelfMade) selfCount++;
            }
            return ((float)selfCount / registry.Count) * 100f;
        }
    }
}
