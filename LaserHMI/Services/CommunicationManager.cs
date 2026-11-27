using LaserHMI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LaserHMI.Services
{
    public class CommunicationManager : ICommunicationService
    {
        private ICommunicationService _activeService;

        public bool IsConnected 
        {
            get { return _activeService.IsConnected; }
        }
        public event Action<bool> OnConnectionStatusChanged;
        public event Action<string> OnDataReceived;

        public CommunicationManager()
        {
            
        }

        public async Task<bool> ConnectAsync(IConnectionConfig config)
        {
            if (_activeService != null) await _activeService.DisconnectAsync();

            _activeService = config switch
            {
                SerialConfig => new SerialCommunicationService(),
                TcpConfig => new TcpCommunicationService(),
                _ => throw new ArgumentException("未知的通信配置类型")
            };

            _activeService.OnConnectionStatusChanged += (status) => OnConnectionStatusChanged?.Invoke(status);
            _activeService.OnDataReceived += (data) => OnDataReceived?.Invoke(data);

            return await _activeService.ConnectAsync(config);
        }

        public Task SendCommandAsync(byte[] data) => _activeService.SendCommandAsync(data);
        public void StartPolling(int intervalMs = 100) => _activeService.StartPolling(intervalMs);
        public void StopPolling() => _activeService.StopPolling();
        public Task DisconnectAsync() => _activeService.DisconnectAsync();
    }
}
