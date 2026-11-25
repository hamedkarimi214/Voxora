using System;
using System.Collections.Generic;
using System.Text;

namespace Voxora.Services
{
    /// <summary>
    /// Defines a contract for services that perform audio transcription using Whisper.
    /// </summary>
    public interface IWhisperService
    {
        /// <summary>
        /// Transcribes the specified audio file into text.
        /// </summary>
        /// <param name="soundName">The name or relative path of the audio file to be transcribed.</param>
        /// <returns>The transcribed text extracted from the audio.</returns>
        string TranscribeVoice(string soundName);
    }
}