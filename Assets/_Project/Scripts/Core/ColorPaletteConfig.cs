using UnityEngine;

namespace StackPop
{
    [CreateAssetMenu(fileName = "ColorPaletteConfig", menuName = "StackPop/Color Palette Config")]
    public class ColorPaletteConfig : ScriptableObject
    {
        [System.Serializable]
        public struct DiscPaletteEntry
        {
            public DiscColor color;
            public Color topColor;
            public Color sideColor;
            public Color glowColor;
            public Color highlightColor;
        }

        // High-contrast Midnight Neon Tailwind palette
        public DiscPaletteEntry[] entries = new DiscPaletteEntry[]
        {
            new DiscPaletteEntry
            {
                color = DiscColor.Red,
                topColor = new Color(1.00f, 0.28f, 0.34f, 1f),      // #FF4757 Rose-Coral
                sideColor = new Color(0.76f, 0.12f, 0.20f, 1f),
                glowColor = new Color(1.00f, 0.36f, 0.42f, 1f),
                highlightColor = new Color(1.00f, 0.68f, 0.72f, 1f)
            },
            new DiscPaletteEntry
            {
                color = DiscColor.Blue,
                topColor = new Color(0.23f, 0.54f, 1.00f, 1f),      // #3B82F6 Electric Blue
                sideColor = new Color(0.11f, 0.32f, 0.84f, 1f),
                glowColor = new Color(0.36f, 0.68f, 1.00f, 1f),
                highlightColor = new Color(0.68f, 0.86f, 1.00f, 1f)
            },
            new DiscPaletteEntry
            {
                color = DiscColor.Yellow,
                topColor = new Color(1.00f, 0.77f, 0.16f, 1f),      // #FBBF24 Solar Amber
                sideColor = new Color(0.84f, 0.50f, 0.04f, 1f),
                glowColor = new Color(1.00f, 0.84f, 0.32f, 1f),
                highlightColor = new Color(1.00f, 0.94f, 0.64f, 1f)
            },
            new DiscPaletteEntry
            {
                color = DiscColor.Green,
                topColor = new Color(0.08f, 0.80f, 0.54f, 1f),      // #10B981 Neon Emerald
                sideColor = new Color(0.03f, 0.52f, 0.35f, 1f),
                glowColor = new Color(0.22f, 0.90f, 0.66f, 1f),
                highlightColor = new Color(0.64f, 0.96f, 0.84f, 1f)
            }
        };

        // Deep Tailwind slate-950 Night Mode arena palette
        public Color outlineColor = new Color(0.03f, 0.045f, 0.085f, 1f);
        public Color arenaBackgroundColor = new Color(0.031f, 0.047f, 0.098f, 1f); // #080C19
        public Color arenaGridLineColor = new Color(0.105f, 0.155f, 0.275f, 1f);   // #1B2746
        public Color dangerFlashColor = new Color(1.0f, 0.24f, 0.32f, 1f);

        public DiscPaletteEntry GetEntry(DiscColor color)
        {
            if (entries != null)
            {
                for (int i = 0; i < entries.Length; i++)
                {
                    if (entries[i].color == color)
                        return entries[i];
                }
            }

            return new DiscPaletteEntry
            {
                color = color,
                topColor = Color.white,
                sideColor = Color.gray,
                glowColor = Color.white,
                highlightColor = Color.white
            };
        }

        public Color GetPrimaryColor(DiscColor color) => GetEntry(color).topColor;
        public Color GetSideColor(DiscColor color) => GetEntry(color).sideColor;
        public Color GetGlowColor(DiscColor color) => GetEntry(color).glowColor;
    }
}
