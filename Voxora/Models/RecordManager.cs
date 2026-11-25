using NAudio.Wave;
using System;
using System.Windows;

namespace Voxora.Models
{
    /// <summary>
    /// Manages audio recording operations, capturing microphone input and writing it to a WAV file.
    /// </summary>
    public class RecordManager
    {
        /// <summary>
        /// The audio format settings (sample rate and channels) used for recording.
        /// </summary>
        private WaveFormat _format;

        /// <summary>
        /// The audio input device listener used to record audio data.
        /// </summary>
        private WaveIn _input;

        /// <summary>
        /// The file writer used to output recorded audio data into a WAV file.
        /// </summary>
        private WaveFileWriter _file;

        /// <summary>
        /// Initializes a new instance of the <see cref="RecordManager"/> class and prepares the recording device and output file.
        /// </summary>
        /// <param name="fileAddress">The destination file path where the recorded audio will be saved.</param>
        /// <exception cref="InvalidOperationException">Thrown when no recording devices (microphones) are detected on the system.</exception>
        public RecordManager(string fileAddress)
        {
            if (WaveIn.DeviceCount < 1)
                throw new InvalidOperationException("Microphone not found.");

            _format = new WaveFormat(16000, 1);

            _file = new WaveFileWriter(fileAddress, _format);

            _input = new WaveIn();
            _input.DeviceNumber = Settings.MicDeviceNum;
            _input.WaveFormat = _format;

            _input.DataAvailable += _input_DataAvailable;
        }

        /// <summary>
        /// Handles the incoming audio data event and writes the recorded bytes to the target WAV file.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">Event data containing the recorded audio buffer and byte count.</param>
        private void _input_DataAvailable(object? sender, WaveInEventArgs e)
        {
            _file.Write(e.Buffer, 0, e.BytesRecorded);
        }

        /// <summary>
        /// Starts capturing audio from the configured input device.
        /// </summary>
        public async void StartRecording()
        {
            _input.StartRecording();
        }

        /// <summary>
        /// Stops capturing audio, closes the output file, and disposes of all underlying recording resources.
        /// </summary>
        public async void StopRecording()
        {
            _input.StopRecording();
            _input.Dispose();
            _file.Close();
            _file.Dispose();
        }
    }
}