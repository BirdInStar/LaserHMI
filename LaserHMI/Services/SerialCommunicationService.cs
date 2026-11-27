using LaserHMI.Models;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LaserHMI.Services
{
    public class SerialCommunicationService : ICommunicationService, IDisposable
    {
        private SerialPort _serialPort;
        private CancellationTokenSource _readCts;
        private System.Timers.Timer _pollingTimer;

        public bool IsConnected { get; private set; }
        public event Action<bool> OnConnectionStatusChanged;
        public event Action<string> OnDataReceived;

        public async Task<bool> ConnectAsync(IConnectionConfig config)
        {
            if (config is not SerialConfig serialConfig) return false;

            await DisconnectAsync(); 

            try
            {
                _serialPort = new SerialPort(serialConfig.PortName, serialConfig.BaudRate)
                {
                    ReadTimeout = 500,
                    WriteTimeout = 500
                };
                _serialPort.Open();
                _readCts = new CancellationTokenSource();
                _ = Task.Run(() => ReadSerialLoop(_readCts.Token));
                IsConnected = true;
                OnConnectionStatusChanged?.Invoke(true);

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"连接失败: {ex.Message}");
                IsConnected = false;
                OnConnectionStatusChanged?.Invoke(false);
                return false;
            }
        }

        public async Task DisconnectAsync()
        {
            _readCts?.Cancel();
            _pollingTimer?.Stop();

            if (_serialPort != null)
            {
                if (_serialPort.IsOpen) _serialPort.Close();
                _serialPort.Dispose();
                _serialPort = null;
            }

            IsConnected = false;
            OnConnectionStatusChanged?.Invoke(false);
            await Task.CompletedTask;
        }

        public async Task SendCommandAsync(byte[] data)
        {
            if (!IsConnected) return;
            await WriteDataAsync(data);
        }

        private async Task WriteDataAsync(byte[] data)
        {
            try
            {
                if (_serialPort != null && _serialPort.IsOpen)
                {
                    await _serialPort.BaseStream.WriteAsync(data, 0, data.Length);
                }
            }
            catch (Exception ex)
            {
                await DisconnectAsync();
            }
        }

        // 串口读取循环
        private async Task ReadSerialLoop(CancellationToken token)
        {
            var buffer = new byte[1024];
            while (!token.IsCancellationRequested && _serialPort?.IsOpen == true)
            {
                try
                {
                    int bytesRead = await _serialPort.BaseStream.ReadAsync(buffer, 0, buffer.Length, token);
                    if (bytesRead > 0)
                    {
                        string data = Encoding.ASCII.GetString(buffer, 0, bytesRead);
                        OnDataReceived?.Invoke(data.TrimEnd('\r', '\n'));
                    }
                }
                catch { break; }
            }
        }

        public void StartPolling(int intervalMs = 100)
        {
            _pollingTimer?.Stop();
            _pollingTimer = new System.Timers.Timer(intervalMs);
            _pollingTimer.Elapsed += async (s, e) =>
            {
                if (IsConnected) await SendCommandAsync(new byte[8]);
            };
            _pollingTimer.Start();
        }

        public void StopPolling()
        {
            _pollingTimer?.Stop();
        }

        public void Dispose() => DisconnectAsync().Wait();
    }
}
