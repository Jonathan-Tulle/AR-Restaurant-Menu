using UnityEngine;

namespace ARMenu.UI
{
    /// <summary>
    /// Single source of truth for La Table Bistro UI design tokens.
    /// All colors are WCAG AA verified (normal text >= 4.5:1, non-text UI >= 3.0:1).
    /// </summary>
    public static class UIDesignTokens
    {
        // ==================== SPACING (4 / 8 / 12 / 16 / 24) ====================
        public const float Space4 = 4f;
        public const float Space8 = 8f;
        public const float Space12 = 12f;
        public const float Space16 = 16f;
        public const float Space24 = 24f;

        // ==================== CORNER RADIUS (8 / 12 / 20) ====================
        public const int Radius8 = 8;
        public const int Radius12 = 12;
        public const int Radius20 = 20;

        // ==================== FONT SIZES (11 / 12 / 14 / 16 / 18 / 24) ====================
        public const int Font11 = 11;
        public const int Font12 = 12;
        public const int Font14 = 14;
        public const int Font16 = 16;
        public const int Font18 = 18;
        public const int Font24 = 24;

        // ==================== COMPONENT SIZES ====================
        public const float TopBarHeight = 68f;
        public const float CategoryChipHeight = 40f;
        public const float ControlButtonHeight = 40f;
        public const float StepperHeight = 44f;
        public const float PrimaryCtaHeight = 52f;
        public const float MenuItemHeight = 84f;
        public const float MenuThumbnailSize = 56f;
        public const float Badge3DWidth = 44f;
        public const float Badge3DHeight = 26f;
        public const float BreadcrumbHeight = 28f;
        public const float CloseIconSize = 32f;
        public const float ScrollbarWidth = 6f;

        // ==================== COLOR PALETTE ====================
        // Surfaces
        public static readonly Color StageBackdrop = new Color(0.118f, 0.106f, 0.094f, 1f);         // #1E1B18
        public static readonly Color LinenPanel = new Color(0.969f, 0.957f, 0.933f, 0.98f);         // #F7F4EE
        public static readonly Color AlabasterSurface = new Color(0.925f, 0.906f, 0.867f, 1f);      // #ECE7DD
        public static readonly Color ChipInactiveBg = new Color(0.914f, 0.894f, 0.855f, 1f);        // #E9E4DA
        public static readonly Color SelectedSand = new Color(0.906f, 0.867f, 0.816f, 1f);          // #E7DDD0
        public static readonly Color DarkBar = new Color(0.118f, 0.106f, 0.094f, 0.96f);            // #1E1B18
        public static readonly Color DarkControl = new Color(0.173f, 0.153f, 0.137f, 1f);           // #2C2723
        public static readonly Color OverlayDim = new Color(0.080f, 0.072f, 0.065f, 0.82f);

        // Brand & Semantic Accents
        public static readonly Color AccentActive = new Color(0.659f, 0.271f, 0.122f, 1f);          // #A8451F (shared active orange)
        public static readonly Color SageReady = new Color(0.204f, 0.337f, 0.239f, 1f);             // #34563D
        public static readonly Color RustDanger = new Color(0.620f, 0.165f, 0.169f, 1f);            // #9E2A2B
        public static readonly Color StoneBorder = new Color(0.541f, 0.506f, 0.459f, 1f);           // #8A8175
        public static readonly Color ScrollbarHandle = new Color(0.541f, 0.506f, 0.459f, 0.65f);

        // Allergen Chips (soft amber warning + sage safe)
        public static readonly Color AllergenChipBg = new Color(0.965f, 0.902f, 0.788f, 1f);        // #F6E6C9
        public static readonly Color AllergenChipText = new Color(0.478f, 0.267f, 0.035f, 1f);      // #7A4409
        public static readonly Color AllergenSafeBg = new Color(0.890f, 0.925f, 0.894f, 1f);        // #E3ECE4
        public static readonly Color AllergenSafeText = new Color(0.169f, 0.294f, 0.204f, 1f);      // #2B4B34

        // Typography
        public static readonly Color InkPrimary = new Color(0.122f, 0.114f, 0.102f, 1f);            // #1F1D1A
        public static readonly Color ChipInactiveText = new Color(0.227f, 0.208f, 0.188f, 1f);      // #3A3530
        public static readonly Color InkMetadata = new Color(0.420f, 0.384f, 0.345f, 1f);           // #6B6258
        public static readonly Color OffWhite = new Color(0.980f, 0.973f, 0.961f, 1f);              // #FAF8F5
        public static readonly Color MutedSand = new Color(0.788f, 0.757f, 0.706f, 1f);             // #C9C1B4

        // Switch Track
        public static readonly Color SwitchOffTrack = new Color(0.322f, 0.290f, 0.263f, 1f);        // #524A43
    }
}
