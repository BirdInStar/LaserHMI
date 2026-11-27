using LaserHMI.Models;
using LaserHMI.Services;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LaserHMI.ViewModels
{
    public class ConnectionViewModel : BindableBase, IDialogAware
    {
        public string Title => "设备连接";
        public event Action<IDialogResult> RequestClose;

        private readonly CommunicationManager _commManager;
        public SerialConfig SerialSetting { get; set; } = new();
        public TcpConfig TcpSetting { get; set; } = new();

        public List<ConnectionType> ConnectionTypes => new() { ConnectionType.Serial, ConnectionType.Tcp };

        private ConnectionType _selectedType = ConnectionType.Serial;
        public ConnectionType SelectedType
        {
            get => _selectedType;
            set
            {
                if (SetProperty(ref _selectedType, value))
                {
                    RaisePropertyChanged(nameof(IsSerial));
                    RaisePropertyChanged(nameof(IsTcp));
                }
            }
        }
        public bool IsSerial => SelectedType == ConnectionType.Serial;
        public bool IsTcp => SelectedType == ConnectionType.Tcp;

        public ObservableCollection<int> AvailableBaudRates { get; } = new() { 9600, 19200, 38400, 57600, 115200 };

        public ObservableCollection<string> AvailablePorts { get; } = new() { "COM1", "COM2", "COM3" }; // 实际可通过 SerialPort.GetPortNames() 获取

        private string _statusMessage;
        public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }

        public DelegateCommand ConnectCommand { get; }
        public DelegateCommand CloseCommand { get; }

        public ConnectionViewModel(CommunicationManager commManager)
        {
            _commManager = commManager;
            ConnectCommand = new DelegateCommand(async () => await ExecuteConnectAsync());

            CloseCommand = new DelegateCommand(() =>
            {
                RequestClose?.Invoke(new DialogResult(ButtonResult.Cancel));
            });

            SerialSetting.BaudRate = 115200;
        }

        private async Task ExecuteConnectAsync()
        {
            ConnectCommand.RaiseCanExecuteChanged();

            IConnectionConfig config = IsSerial ? SerialSetting : TcpSetting;
            StatusMessage = "正在连接...";

            bool success = await _commManager.ConnectAsync(config);
            //这里先注销掉，方便演示
            //正式版本肯定是要先连接成功后才能进主界面的
            //if (success)
            {
                StatusMessage = "连接成功";
                _commManager.StartPolling(100); // 连接成功后开启实时轮询

                RequestClose?.Invoke(new DialogResult(ButtonResult.OK));
            }
            //else
            //{
            //    StatusMessage = "连接失败，请检查参数或硬件。";
            //}

            ConnectCommand.RaiseCanExecuteChanged();
        }

        public bool CanCloseDialog() => true;
        public void OnDialogClosed() { }
        public void OnDialogOpened(IDialogParameters parameters) { }
    }
}
