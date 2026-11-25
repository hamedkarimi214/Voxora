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

        MMDeviceEnumerator end;
        MMDevice mic;

        private int _selectedMicrophone = 0;
        private string? _errorMessage;
        private string _errorMessageFound = "Collapsed";
        private int _microphoneVolume;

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

        // Commands
        public ICommand WindowCloseCommand { get; }

        // Constructor
        public SettingsViewModel(IWindowService windowService)
        {
            _windowService = windowService;

            WindowCloseCommand = new RelayCommand(WindowCloseMethod);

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

        // Property Changed
        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}