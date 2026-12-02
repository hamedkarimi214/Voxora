using NAudio.Wave;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using NAudio.CoreAudioApi;
using System.Windows.Input;
using Voxora.Models;
using Voxora.Services;
using System.Windows;

namespace Voxora.ViewModels
{
    public class SettingsViewModel : INotifyPropertyChanged
    {
        // Fields
        private readonly IWindowService _windowService;
        private readonly IRecordService _recordService;

        MMDeviceEnumerator end;
        MMDevice mic;

        private int _selectedMicrophone = 0;
        private string? _errorMessage;
        private string _errorMessageFound = "Collapsed";
        private int _microphoneVolume;
        private int _microphoneInputLevel = 0;
        private bool _isMicTest = false;

        public ObservableCollection<MicrophoneDevice> AvailableMicrophones { get; set; } = new ObservableCollection<MicrophoneDevice>();

        // Properties
        public int SelectedMicrophone
        {
            get => _selectedMicrophone;
            set
            {
                if (_selectedMicrophone == value)
                    return;

                Settings.MicDeviceNum = value;
                _selectedMicrophone = value;
                OnPropertyChanged();
            }
        }

        public string? ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value;

                if (value != null)
                    ErrorMessageFound = "Visible";
                else
                    ErrorMessageFound = "Collapsed";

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

        public int MicrophoneVolume
        {
            get => _microphoneVolume;
            set
            {
                if (value == _microphoneVolume)
                    return;

                if (value < 0 || value > 100)
                    value = 50;

                mic.AudioEndpointVolume.MasterVolumeLevelScalar = (float)value / 100.0f;

                Settings.InputVolume = value;

                _microphoneVolume = value;
                OnPropertyChanged();
            }
        }

        public int MicrophoneInputLevel
        {
            get => _microphoneInputLevel;
            set
            {
                _microphoneInputLevel = value;
                OnPropertyChanged();
            }
        }

        // Commands
        public ICommand WindowCloseCommand { get; }
        public ICommand TestMicrophoneCommand { get; }

        // Constructor
        public SettingsViewModel(IWindowService windowService, IRecordService recordService)
        {
            _windowService = windowService;
            _recordService = recordService;

            _recordService.LevelChanged += OnLevelChanged;

            WindowCloseCommand = new RelayCommand(WindowCloseMethod);
            TestMicrophoneCommand = new RelayCommand(TestMicrophoneMethod);

            try
            {
                GetMics();

                SelectedMicrophone = Settings.MicDeviceNum;
            }
            catch (InvalidOperationException ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        private void OnLevelChanged(double level)
        {
            Application.Current.Dispatcher.BeginInvoke(() =>
            {
                MicrophoneInputLevel = (int)level;
            });
        }

        // Window Methods
        private void WindowCloseMethod()
        {
            _windowService.WindowClose();
        }

        // Mics Methods
        private void GetMics()
        {
            if (WaveIn.DeviceCount < 1)
                throw new InvalidOperationException("No microphone found.");

            for (int i = 0; i < WaveIn.DeviceCount; i++)
            {
                WaveInCapabilities device = WaveIn.GetCapabilities(i);

                AvailableMicrophones.Add(new MicrophoneDevice
                {
                    DeviceNumber = i,
                    Name = device.ProductName
                });
            }

            SetInputVolume();
        }

        private void SetInputVolume()
        {
            end = new MMDeviceEnumerator();
            mic = end.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Communications);

            MicrophoneVolume = (int)(mic.AudioEndpointVolume.MasterVolumeLevelScalar * 100);
        }

        private void TestMicrophoneMethod()
        {
            if (_isMicTest)
                _recordService.StopTestMicLive();
            else
            {
                _recordService.StartTestMicLive();
            }

            _isMicTest = !_isMicTest;
        }

        // Property Changed
        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}