using LaserHMI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LaserHMI.Services
{
    public interface ICommunicationService
    {
        bool IsConnected { get; }
        event Action<bool> OnConnectionStatusChanged;
        event Action<string> OnDataReceived;

        Task<bool> ConnectAsync(IConnectionConfig config);
        Task DisconnectAsync();
        Task SendCommandAsync(byte[] data);
        void StartPolling(int intervalMs = 100);
        void StopPolling();
    }

    public enum ConnectionType { Serial, Tcp }
}
