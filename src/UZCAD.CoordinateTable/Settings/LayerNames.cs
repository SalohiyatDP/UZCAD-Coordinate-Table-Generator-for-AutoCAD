using Autodesk.AutoCAD.Colors;

namespace UZCAD.CoordinateTable.Settings
{
    /// <summary>
    /// Centralized definition of all layer names used by the plugin together with
    /// their default ACI (AutoCAD Color Index) colors. Keeping them here makes it
    /// trivial to rename or recolor layers in one place.
    /// </summary>
    public static class LayerNames
    {
        /// <summary>Layer for the circled point numbers placed on the drawing.</summary>
        public const string PointNumber = "POINT_NUMBER";

        /// <summary>Layer for the table grid container.</summary>
        public const string Table = "TABLE";

        /// <summary>Layer for the table text.</summary>
        public const string TableText = "TABLE_TEXT";

        /// <summary>Layer for the table border / grid lines.</summary>
        public const string TableBorder = "TABLE_BORDER";

        /// <summary>Default ACI color index per layer.</summary>
        public static short ColorIndexFor(string layerName)
        {
            switch (layerName)
            {
                case PointNumber: return 1;   // red
                case Table: return 7;         // white/black
                case TableText: return 3;     // green
                case TableBorder: return 7;   // white/black
                default: return 7;
            }
        }

        /// <summary>Convenience factory returning an ACI <see cref="Color"/> for a layer.</summary>
        public static Color ColorFor(string layerName)
            => Color.FromColorIndex(ColorMethod.ByAci, ColorIndexFor(layerName));
    }
}
