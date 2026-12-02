using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Voxora.Models;
using Voxora.Services;
using Voxora.Views;

namespace Voxora.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        // Fields
        private readonly IWindowService _windowService;
        private readonly IWhisperService _whisperService;
        private RecordService? _recordService;

        private string _soundName = string.Empty;
        private bool _isRecording;
        private bool _isTranscribing;
        private string? _errorMessage = string.Empty;
        private string _errorMessageFound = "Collapsed";

        // Properties
        public WindowSizeManager WindowSize { get; } = new WindowSizeManager();

        public bool IsRecording
        {
            get => _isRecording;
            private set
            {
                if (_isRecording == value)
                    return;

                _isRecording = value;
                OnPropertyChanged();
            }
        }

        public bool IsTranscribing
        {
            get => _isTranscribing;
            private set
            {
                if (_isTranscribing == value)
                    return;

                _isTranscribing = value;
                OnPropertyChanged();
            }
        }

        public string? ErrorMessage
        {
            get => _errorMessage;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    ErrorMessageFound = "Visible";
                else
                    ErrorMessageFound = "Collapsed";

                _errorMessage = value;

                OnPropertyChanged();
            }
        }

        public string ErrorMessageFound
        {
            get => _errorMessageFound;
            set
            {
                _errorMessageFound = value;
                OnPropertyChanged();
            }
        }

        // Commands
        public ICommand WindowCloseCommand { get; }
        public ICommand WindowStateCommand { get; }
        public ICommand WindowMinimizeCommand { get; }
        public ICommand RecordCommand { get; }
        public ICommand OpenSettingsCommand { get; }

        // Constructor
        public MainWindowViewModel(IWindowService windowService, IWhisperService whisperService)
        {
            _windowService = windowService;
            _whisperService = whisperService;

            WindowSize.SetWindowSize();

            WindowCloseCommand = new RelayCommand(CloseMethod);

            WindowStateCommand = new RelayCommand(WindowStateMethod);

            WindowMinimizeCommand = new RelayCommand(MinimizeMethod);

            RecordCommand = new RelayCommand(async () => await RecordMethod());

            OpenSettingsCommand = new RelayCommand(OpenSettingsMethod);
        }

        // Window Methods
        private void CloseMethod()
        {
            _windowService.WindowClose();
        }

        private void WindowStateMethod()
        {
            _windowService.WindowState();
        }

        private void MinimizeMethod()
        {
            _windowService.WindowMinimize();
        }

        // Recording Methods
        private async Task RecordMethod()
        {
            ErrorMessage = string.Empty;

            if (IsTranscribing)
                return;

            if (IsRecording)
            {
                await StopRecording();
            }
            else
            {
                StartRecording();
            }
        }

        private void StartRecording()
        {
            try
            {
                _soundName = CreateSoundName();

                _recordService = new RecordService();

                _recordService.StartRecording(_soundName);

                IsRecording = true;
            }
            catch (InvalidOperationException ex)
            {
                ErrorMessage = ex.Message;

                _recordService = null;
                IsRecording = false;
            }
        }

        private async Task StopRecording()
        {
            try
            {
                if (_recordService == null)
                    return;

                _recordService.StopRecording();

                _recordService = null;

                IsRecording = false;

                await TranscribeRecording();
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        // Transcription Methods
        private async Task TranscribeRecording()
        {
            try
            {
                IsTranscribing = true;

                string fileName = Path.GetFileName(_soundName);

                string extractedText = await Task.Run(() => _whisperService.TranscribeVoice(fileName));

                _windowService.OpenWindow(new ExtractedTextView(extractedText));
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
            finally
            {
                IsTranscribing = false;
            }
        }

        // File Methods
        private string CreateSoundName()
        {
            string folderAddress = Path.Combine(Environment.CurrentDirectory, "Sounds");

            Directory.CreateDirectory(folderAddress);

            var existingNumbers = Directory
                .EnumerateFiles(folderAddress, "*.wav")
                .Select(Path.GetFileNameWithoutExtension)
                .Where(name => name != null && name.StartsWith("Voxora", StringComparison.OrdinalIgnoreCase))
                .Select(name => name!.Substring(6)).Select(name => int.TryParse(name, out int number) ? number : -1)
                .Where(number => number > 0)
                .ToHashSet();

            int nextNumber = 1;

            while (existingNumbers.Contains(nextNumber))
            {
                nextNumber++;
            }

            return Path.Combine(folderAddress, $"Voxora{nextNumber}.wav");
        }

        // Setting Methods
        private void OpenSettingsMethod()
        {
            _windowService.OpenWindow(new Views.Settings());
        }

        // Property Changed
        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}