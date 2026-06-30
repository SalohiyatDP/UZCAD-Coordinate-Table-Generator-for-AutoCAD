using System.Windows;
using UZCAD.CoordinateTable.ViewModels;

namespace UZCAD.CoordinateTable.Views
{
    /// <summary>
    /// Code-behind for the settings window. Wires the view model's
    /// <see cref="TableSettingsViewModel.CloseRequested"/> event to the dialog result.
    /// </summary>
    public partial class TableSettingsWindow : Window
    {
        public TableSettingsWindow(TableSettingsViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
            viewModel.CloseRequested += OnCloseRequested;
        }

        private void OnCloseRequested(bool result)
        {
            DialogResult = result;
            Close();
        }
    }
}
