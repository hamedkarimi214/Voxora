using System.Windows;
using System.Windows.Input;
using Voxora.Models;
using Voxora.Services;
using Voxora.ViewModels;

namespace Voxora.Views
{
    /// <summary>
    /// Interaction logic for Settings.xaml
    /// </summary>
    public partial class Settings : Window
    {
        public Settings()
        {
            InitializeComponent();

            var windowService = new WindowService(this);
            var recordService = new RecordService();

            DataContext = new SettingsViewModel(windowService, recordService);
        }

        // Drag current window
        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }
    }
}
