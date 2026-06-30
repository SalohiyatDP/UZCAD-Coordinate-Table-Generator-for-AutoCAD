using System;
using System.Windows.Input;
using UZCAD.CoordinateTable.Settings;

namespace UZCAD.CoordinateTable.ViewModels
{
    /// <summary>
    /// View model for the settings window. It edits a working copy of the
    /// <see cref="TableSettings"/> so the user can cancel without side effects.
    /// On save it pushes the working copy into <see cref="TableSettings.Current"/>.
    /// </summary>
    public sealed class TableSettingsViewModel : ViewModelBase
    {
        private readonly TableSettings _original;

        /// <summary>The editable working copy bound to the UI controls.</summary>
        public TableSettings Settings { get; }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand ResetCommand { get; }

        /// <summary>
        /// Raised when the dialog should close. The boolean argument is the dialog result
        /// (true = saved, false = cancelled).
        /// </summary>
        public event Action<bool> CloseRequested;

        public TableSettingsViewModel(TableSettings current)
        {
            _original = current ?? throw new ArgumentNullException(nameof(current));
            Settings = _original.Clone();

            SaveCommand = new RelayCommand(_ => Save());
            CancelCommand = new RelayCommand(_ => CloseRequested?.Invoke(false));
            ResetCommand = new RelayCommand(_ => Reset());
        }

        private void Save()
        {
            // Apply the working copy as the new active settings.
            TableSettings.Current = Settings;
            CloseRequested?.Invoke(true);
        }

        private void Reset()
        {
            var defaults = new TableSettings();
            Settings.Column1Width = defaults.Column1Width;
            Settings.Column2Width = defaults.Column2Width;
            Settings.Column3Width = defaults.Column3Width;
            Settings.Column4Width = defaults.Column4Width;
            Settings.RowHeight = defaults.RowHeight;
            Settings.HeaderHeight = defaults.HeaderHeight;
            Settings.TitleHeight = defaults.TitleHeight;
            Settings.TextHeight = defaults.TextHeight;
            Settings.HeaderTextHeight = defaults.HeaderTextHeight;
            Settings.PointNumberTextHeight = defaults.PointNumberTextHeight;
            Settings.PointCircleRadius = defaults.PointCircleRadius;
            Settings.FontFileName = defaults.FontFileName;
            Settings.CoordinateDecimals = defaults.CoordinateDecimals;
            Settings.DistanceDecimals = defaults.DistanceDecimals;
            Settings.DrawPointMarkers = defaults.DrawPointMarkers;
        }
    }
}
