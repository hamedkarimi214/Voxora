using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;

namespace Voxora.Services
{
    /// <summary>
    /// Provides audio transcription functionality using the Whisper command-line tool
    /// and supports property change notifications.
    /// </summary>
    public class WhisperService : IWhisperService, INotifyPropertyChanged
    {
        /// <summary>
        /// Transcribes a specified audio file into text using the Whisper CLI tool.
        /// </summary>
        /// <param name="soundName">The file name of the audio file (with extension) located in the "Sounds" directory.</param>
        /// <returns>The transcribed text content read from the output file.</returns>
        public string TranscribeVoice(string soundName)
        {
            string fileAddress = $"{Environment.CurrentDirectory}\\Sounds\\{soundName}";

            string command = $"whisper \"{fileAddress}\" --model turbo --language en";

            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = "cmd.exe";
            psi.Arguments = $"/c {command}";
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;

            Process process = new Process();
            process.StartInfo = psi;
            process.Start();
            process.WaitForExit();

            return GetTextOfFile(Path.GetFileNameWithoutExtension(soundName));
        }

        /// <summary>
        /// Reads the text content from the transcription output file located in the application's base directory.
        /// </summary>
        /// <param name="soundName">The name of the audio file without its file extension.</param>
        /// <returns>The content of the transcribed text file.</returns>
        private string GetTextOfFile(string soundName)
        {
            string fullAddress = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"{soundName}.txt");

            string txt = File.ReadAllText(fullAddress);

            return txt;
        }

        /// <summary>
        /// Occurs when a property value changes.
        /// </summary>
        // Notifies the UI when a property changes
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Raises the <see cref="PropertyChanged"/> event.
        /// </summary>
        /// <param name="propertyName">The name of the property that changed. This value is optional and is automatically filled via <see cref="CallerMemberNameAttribute"/>.</param>
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}