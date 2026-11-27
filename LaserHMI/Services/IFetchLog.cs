using LaserHMI.Models;
using System;

namespace LaserHMI.Services
{
    public interface IFetchLog
    {
        event Action<LogInfo> OnLogReceived;
        void SendFetchCmd(string cmd);
    }
}
