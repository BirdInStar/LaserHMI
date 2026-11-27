using LaserHMI.Models;
using LaserHMI.Services;
using Prism.Mvvm;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Threading;

namespace LaserHMI.ViewModels
{
    public class AlarmLogViewModel : BindableBase
    {
        public ObservableCollection<LogInfo> Logs { get; } = new();

        private readonly Random _random = new Random();

        public AlarmLogViewModel(IFetchLog deviceService)
        {
            deviceService.OnLogReceived += log =>
            {
                Application.Current.Dispatcher.Invoke(() => Logs.Insert(0, log));
            };

            var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
            timer.Tick += (s, e) =>
            {
                GenerateRandomLog();
            };
            timer.Start();
        }

        private void GenerateRandomLog()
        {
            int roll = _random.Next(1, 101);
            LogInfo newLog = new LogInfo();

            if (roll <= 10)
            {
                newLog.Type = LogType.Fault;
                newLog.Message = "激光器功率过高，触发保护报警！";
            }
            else if (roll <= 30)
            {
                newLog.Type = LogType.Warning;
                newLog.Message = "加工轨迹超出边界，请检查坐标是否正确。";
            }
            else
            {
                newLog.Type = LogType.Info;
                newLog.Message = "设备状态正常。";
            }

            Application.Current.Dispatcher.Invoke(() => AddLog(newLog));
        }

        private void AddLog(LogInfo log)
        {
            Logs.Insert(0, log);

            if (Logs.Count > 20)
            {
                Logs.RemoveAt(Logs.Count - 1);
            }
        }
    }
}
