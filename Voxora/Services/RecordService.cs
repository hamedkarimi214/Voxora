using Microsoft.VisualBasic;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using System;
using System.Windows;
using Voxora.Services;

namespace Voxora.Models
{
    /// <summary>
    /// Manages audio recording operations, capturing microphone input and writing it to a WAV file.
    /// </summary>
    public class RecordService : IRecordService
    {
        // Fields
        private WaveFormat? _format;
        private WaveIn? _input;
        private WaveFileWriter? _file;

        private WaveFormat? _testFormat;
        private WaveIn? _testInput;
        private WaveOut? _testOutput;
        private BufferedWaveProvider? _buffer;

        public event Action<double>? LevelChanged;

        // Methods
        public void StartRecording(string fileAddress)
        {
            if (WaveIn.DeviceCount < 1)
                throw new InvalidOperationException("Microphone not found.");

            _format = new WaveFormat(16000, 16, 1);

            _file = new WaveFileWriter(fileAddress, _format);

            _input = new WaveIn();
            _input.DeviceNumber = Settings.MicDeviceNum;
            _input.WaveFormat = _format;

            _input.DataAvailable += (s, e) =>
            {
                _file.Write(e.Buffer, 0, e.BytesRecorded);
            };

            _input.StartRecording();
        }

        public void StopRecording()
        {
            _input.StopRecording();
            _input.Dispose();

            _input.RecordingStopped += (s, e) =>
            {
                _file.Close();
                _file.Dispose();
            };

            _input = null;
            _file = null;
            _format = null;
        }

        public void StartTestMicLive()
        {
            if (_testInput != null) return;

            _testInput = new WaveIn
            {
                DeviceNumber = Settings.MicDeviceNum,
                WaveFormat = new WaveFormat(16000, 16, 1),
                BufferMilliseconds = 50
            };
            _testInput.DataAvailable += OnTestData;
            _testInput.StartRecording();
        }

        public void StopTestMicLive()
        {
            if (_testInput == null) return;
            _testInput.DataAvailable -= OnTestData;
            _testInput.StopRecording();
            _testInput.Dispose();
            _testInput = null;
            LevelChanged?.Invoke(0);
        }

        private void OnTestData(object? sender, WaveInEventArgs e)
        {
            int samples = e.BytesRecorded / 2;
            if (samples == 0) return;

            double sum = 0;
            for (int i = 0; i < samples; i++)
            {
                double n = BitConverter.ToInt16(e.Buffer, i * 2) / 32768.0;
                sum += n * n;
            }

            double rms = Math.Sqrt(sum / samples);
            double db = 20 * Math.Log10(Math.Max(rms, 1e-5));
            double level = Math.Clamp((db + 60) / 60 * 100, 0, 100);
            LevelChanged?.Invoke(level);
        }
    }
}