using System;
using System.Collections.Generic;
using System.Text;

namespace Voxora.Services
{
    public interface IRecordService
    {
        void StartRecording(string fileAddress);
        void StopRecording();
        void StartTestMicLive();
        void StopTestMicLive();

        event Action<double>? LevelChanged;
    }
}
