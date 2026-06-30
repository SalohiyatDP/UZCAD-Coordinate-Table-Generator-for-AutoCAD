using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace UZCAD.CoordinateTable.Settings
{
    /// <summary>
    /// All configurable parameters of the coordinate table (column widths, row
    /// heights, text height, precision, fonts, labels, ...). Values are expressed
    /// in drawing units (millimeters) at a 1:1 scale.
    ///
    /// The class implements <see cref="INotifyPropertyChanged"/> so it can be bound
    /// directly to the WPF settings window (MVVM). A process-wide <see cref="Current"/>
    /// instance holds the active configuration.
    /// </summary>
    public sealed class TableSettings : INotifyPropertyChanged
    {
        /// <summary>The process-wide active settings instance.</summary>
        public static TableSettings Current { get; set; } = new TableSettings();

        // ----- Column widths (mm) -----------------------------------------
        private double _column1Width = 18.0;  // Nuqta tartib raqami
        private double _column2Width = 24.0;  // Uzunligi (m)
        private double _column3Width = 34.0;  // X
        private double _column4Width = 34.0;  // Y

        // ----- Row heights (mm) -------------------------------------------
        private double _rowHeight = 8.0;
        private double _headerHeight = 10.0;
        private double _titleHeight = 9.0;

        // ----- Text -------------------------------------------------------
        private double _textHeight = 2.5;
        private double _headerTextHeight = 2.5;
        private double _pointNumberTextHeight = 2.5;
        private string _fontFileName = "romans.shx"; // or simplex.shx

        // ----- Point markers (mm) -----------------------------------------
        private double _pointCircleRadius = 1.8;
        private bool _drawPointMarkers = true;

        // ----- Precision --------------------------------------------------
        private int _coordinateDecimals = 3; // 0.001
        private int _distanceDecimals = 3;    // 0.001 m
        private int _areaSquareMeterDecimals = 2;
        private int _areaHectareDecimals = 4;

        // ----- Summary block ----------------------------------------------
        private double _summaryGap = 6.0;          // gap between table bottom and summary text
        private double _summaryLineSpacing = 5.0;  // line spacing for summary lines

        // ----- Labels (Uzbek) ---------------------------------------------
        private string _titleText = "Geoma'lumotlar";
        private string _headerNumber = "Nuqta tartib raqami";
        private string _headerLength = "Uzunligi (m)";
        private string _headerX = "X";
        private string _headerY = "Y";
        private string _areaLabel = "Yer maydoni";
        private string _perimeterLabel = "Chegara uzunligi";

        #region Properties

        public double Column1Width { get => _column1Width; set => Set(ref _column1Width, value); }
        public double Column2Width { get => _column2Width; set => Set(ref _column2Width, value); }
        public double Column3Width { get => _column3Width; set => Set(ref _column3Width, value); }
        public double Column4Width { get => _column4Width; set => Set(ref _column4Width, value); }

        public double RowHeight { get => _rowHeight; set => Set(ref _rowHeight, value); }
        public double HeaderHeight { get => _headerHeight; set => Set(ref _headerHeight, value); }
        public double TitleHeight { get => _titleHeight; set => Set(ref _titleHeight, value); }

        public double TextHeight { get => _textHeight; set => Set(ref _textHeight, value); }
        public double HeaderTextHeight { get => _headerTextHeight; set => Set(ref _headerTextHeight, value); }
        public double PointNumberTextHeight { get => _pointNumberTextHeight; set => Set(ref _pointNumberTextHeight, value); }
        public string FontFileName { get => _fontFileName; set => Set(ref _fontFileName, value); }

        public double PointCircleRadius { get => _pointCircleRadius; set => Set(ref _pointCircleRadius, value); }
        public bool DrawPointMarkers { get => _drawPointMarkers; set => Set(ref _drawPointMarkers, value); }

        public int CoordinateDecimals { get => _coordinateDecimals; set => Set(ref _coordinateDecimals, value); }
        public int DistanceDecimals { get => _distanceDecimals; set => Set(ref _distanceDecimals, value); }
        public int AreaSquareMeterDecimals { get => _areaSquareMeterDecimals; set => Set(ref _areaSquareMeterDecimals, value); }
        public int AreaHectareDecimals { get => _areaHectareDecimals; set => Set(ref _areaHectareDecimals, value); }

        public double SummaryGap { get => _summaryGap; set => Set(ref _summaryGap, value); }
        public double SummaryLineSpacing { get => _summaryLineSpacing; set => Set(ref _summaryLineSpacing, value); }

        public string TitleText { get => _titleText; set => Set(ref _titleText, value); }
        public string HeaderNumber { get => _headerNumber; set => Set(ref _headerNumber, value); }
        public string HeaderLength { get => _headerLength; set => Set(ref _headerLength, value); }
        public string HeaderX { get => _headerX; set => Set(ref _headerX, value); }
        public string HeaderY { get => _headerY; set => Set(ref _headerY, value); }
        public string AreaLabel { get => _areaLabel; set => Set(ref _areaLabel, value); }
        public string PerimeterLabel { get => _perimeterLabel; set => Set(ref _perimeterLabel, value); }

        #endregion

        /// <summary>Total table width = sum of all column widths.</summary>
        public double TotalWidth => Column1Width + Column2Width + Column3Width + Column4Width;

        /// <summary>
        /// Creates an independent copy (used by the settings dialog so the user can
        /// cancel without side effects). The <see cref="PropertyChanged"/> subscribers
        /// are intentionally NOT copied.
        /// </summary>
        public TableSettings Clone()
        {
            return new TableSettings
            {
                Column1Width = Column1Width,
                Column2Width = Column2Width,
                Column3Width = Column3Width,
                Column4Width = Column4Width,
                RowHeight = RowHeight,
                HeaderHeight = HeaderHeight,
                TitleHeight = TitleHeight,
                TextHeight = TextHeight,
                HeaderTextHeight = HeaderTextHeight,
                PointNumberTextHeight = PointNumberTextHeight,
                FontFileName = FontFileName,
                PointCircleRadius = PointCircleRadius,
                DrawPointMarkers = DrawPointMarkers,
                CoordinateDecimals = CoordinateDecimals,
                DistanceDecimals = DistanceDecimals,
                AreaSquareMeterDecimals = AreaSquareMeterDecimals,
                AreaHectareDecimals = AreaHectareDecimals,
                SummaryGap = SummaryGap,
                SummaryLineSpacing = SummaryLineSpacing,
                TitleText = TitleText,
                HeaderNumber = HeaderNumber,
                HeaderLength = HeaderLength,
                HeaderX = HeaderX,
                HeaderY = HeaderY,
                AreaLabel = AreaLabel,
                PerimeterLabel = PerimeterLabel
            };
        }

        #region INotifyPropertyChanged

        public event PropertyChangedEventHandler PropertyChanged;

        private void Set<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (Equals(field, value)) return;
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }
}
