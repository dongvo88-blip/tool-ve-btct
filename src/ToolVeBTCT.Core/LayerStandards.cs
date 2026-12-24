using System.Collections.Generic;

namespace ToolVeBTCT.Core
{
    public sealed class LayerDef
    {
        public string Name { get; }
        public short ColorIndex { get; }
        public string Linetype { get; }
        public int LineweightHundredthsMm { get; }

        public LayerDef(string name, short colorIndex, string linetype = "Continuous", int lineweightHundredthsMm = 25)
        {
            Name = name;
            ColorIndex = colorIndex;
            Linetype = linetype;
            LineweightHundredthsMm = lineweightHundredthsMm;
        }
    }

    public static class LayerStandards
    {
        public const string ConcreteOutline = "BTCT-NET-BAO";
        public const string SupportOutline = "BTCT-COT-GOI";
        public const string MainRebar = "BTCT-THEP-CHU";
        public const string StirrupRebar = "BTCT-THEP-DAI";
        public const string AxisLine = "BTCT-TRUC";
        public const string Dimension = "BTCT-DIM";
        public const string TextNote = "BTCT-TEXT";
        public const string SectionCut = "BTCT-MANH-CAT";
        public const string RebarHatch = "BTCT-HATCH";

        public static IReadOnlyList<LayerDef> AllLayers { get; } = new[]
        {
            new LayerDef(ConcreteOutline, 7, "Continuous", 30),   // White/Black, 0.30mm
            new LayerDef(SupportOutline, 8, "Continuous", 18),    // Gray, 0.18mm
            new LayerDef(MainRebar, 1, "Continuous", 50),         // Red, 0.50mm
            new LayerDef(StirrupRebar, 3, "Continuous", 25),      // Green, 0.25mm
            new LayerDef(AxisLine, 9, "CENTER", 13),              // Light gray, 0.13mm
            new LayerDef(Dimension, 2, "Continuous", 15),         // Yellow, 0.15mm
            new LayerDef(TextNote, 4, "Continuous", 18),          // Cyan, 0.18mm
            new LayerDef(SectionCut, 6, "Continuous", 25),        // Magenta, 0.25mm
            new LayerDef(RebarHatch, 252, "Continuous", 13)       // Dark gray, 0.13mm
        };
    }
}
