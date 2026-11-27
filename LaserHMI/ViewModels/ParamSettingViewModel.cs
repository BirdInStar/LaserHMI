using LaserHMI.Models;
using Prism.Commands;
using Prism.Mvvm;
using System.Collections.ObjectModel;
using System.Windows;

namespace LaserHMI.ViewModels
{
    public class ParamSettingViewModel : BindableBase
    {
        public ObservableCollection<ParameterModel> Parameters { get; }

        private ParameterModel _selectedParameter;
        public ParameterModel SelectedParameter
        {
            get => _selectedParameter;
            set => SetProperty(ref _selectedParameter, value);
        }

        public DelegateCommand SaveCommand { get; }
        public DelegateCommand ResetCommand { get; }

        public ParamSettingViewModel()
        {
            Parameters = new ObservableCollection<ParameterModel>
            {
                new ParameterModel { Id = 1, Name = "激光功率", Value = "80", Unit = "%", Description = "控制激光器的输出功率" },
                new ParameterModel { Id = 2, Name = "脉冲频率", Value = "20", Unit = "kHz", Description = "激光脉冲的重复频率" },
                new ParameterModel { Id = 3, Name = "扫描速度", Value = "3500", Unit = "mm/s", Description = "振镜的扫描移动速度" },
                new ParameterModel { Id = 4, Name = "加工间距", Value = "0.05", Unit = "mm", Description = "相邻两条扫描线之间的距离" },
                new ParameterModel { Id = 5, Name = "焦点位置", Value = "0.0", Unit = "mm", Description = "Z轴方向的对焦位置" },
                new ParameterModel { Id = 6, Name = "开光延时", Value = "150", Unit = "us", Description = "激光开启的延迟时间" },
                new ParameterModel { Id = 7, Name = "关光延时", Value = "200", Unit = "us", Description = "激光关闭的延迟时间" }
            };

            SaveCommand = new DelegateCommand(ExecuteSave);
            ResetCommand = new DelegateCommand(ExecuteReset);
        }

        private void ExecuteSave()
        {
            MessageBox.Show("工艺参数已成功下发至设备！", "参数设置", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ExecuteReset()
        {
            foreach (var param in Parameters)
            {
                if (param.Name == "激光功率") param.Value = "50";
                if (param.Name == "脉冲频率") param.Value = "20";
                if (param.Name == "扫描速度") param.Value = "2000";
            }
        }
    }
}
