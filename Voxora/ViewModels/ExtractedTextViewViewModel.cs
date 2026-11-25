using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Voxora.Models;
using System.Windows.Forms;
using System.IO;
using Voxora.Services;

namespace Voxora.ViewModels
{
    /// <summary>
    /// ViewModel that manages the extracted text view, providing window manipulation,
    /// clipboard copy, and text export functionalities.
    /// </summary>
    public class ExtractedTextViewViewModel : INotifyPropertyChanged
    {
        /// <summary>
        /// The window service used for managing window actions.
        /// </summary>
        public readonly IWindowService _windowService;

        // Window control commands
        /// <summary>
        /// Gets or sets the command that closes the window.
        /// </summary>
        public ICommand WindowCloseCommand { get; set; }

        /// <summary>
        /// Gets or sets the command that toggles the window state between maximized and normal.
        /// </summary>
        public ICommand WindowStateCommand { get; set; }

        /// <summary>
        /// Gets or sets the command that minimizes the window.
        /// </summary>
        public ICommand WindowMinimizeCommand { get; set; }

        /// <summary>
        /// Gets or sets the command that copies the extracted text to the clipboard.
        /// </summary>
        public ICommand CopyTextCommand { get; set; }

        /// <summary>
        /// Gets or sets the command that exports the extracted text to a file.
        /// </summary>
        public ICommand ExportTextCommand { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="ExtractedTextViewViewModel"/> class.
        /// </summary>
        /// <param name="windowService">The window service used for controlling the view window.</param>
        /// <param name="textExtract">The initial extracted text to display.</param>
        public ExtractedTextViewViewModel(WindowService windowService, string textExtract)
        {
            _windowService = windowService;

            // Connect commands to their methods
            WindowCloseCommand = new RelayCommand(CloseMethod);
            WindowStateCommand = new RelayCommand(WindowStateMethod);
            WindowMinimizeCommand = new RelayCommand(MinimizeMethod);
            CopyTextCommand = new RelayCommand(CopyTextMethod);
            ExportTextCommand = new RelayCommand(ExportTextMethod);

            ExtractedText = textExtract;
        }

        /// <summary>
        /// Invokes the window service to close the window.
        /// </summary>
        // Closes the window
        private void CloseMethod()
        {
            _windowService.WindowClose();
        }

        /// <summary>
        /// Invokes the window service to toggle the window state.
        /// </summary>
        // Changes the window state
        private void WindowStateMethod()
        {
            _windowService.WindowState();
        }

        /// <summary>
        /// Invokes the window service to minimize the window.
        /// </summary>
        // Minimizes the window
        private void MinimizeMethod()
        {
            _windowService.WindowMinimize();
        }

        /// <summary>
        /// Backing field for the extracted text.
        /// </summary>
        private string _extractedText;

        /// <summary>
        /// Gets or sets the extracted text content and notifies listeners of changes.
        /// </summary>
        public string ExtractedText
        {
            get => _extractedText;
            set
            {
                _extractedText = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Copies the extracted text to the system clipboard.
        /// </summary>
        // Copy text
        private void CopyTextMethod()
        {
            System.Windows.Forms.Clipboard.SetText(ExtractedText);
        }

        /// <summary>
        /// Opens a save file dialog and exports the extracted text to a user-selected text file.
        /// </summary>
        // Export text to file
        private void ExportTextMethod()
        {
            if (string.IsNullOrWhiteSpace(ExtractedText))
                return;

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            saveFileDialog.FilterIndex = 1;

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(saveFileDialog.FileName, ExtractedText);
            }
        }

        /// <summary>
        /// Occurs when a property value changes.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Raises the <see cref="PropertyChanged"/> event.
        /// </summary>
        /// <param name="propertyName">The name of the property that changed. Automatically supplied via <see cref="CallerMemberNameAttribute"/>.</param>
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName ?? ""));
        }
    }
}