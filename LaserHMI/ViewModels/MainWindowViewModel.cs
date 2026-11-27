using LaserHMI.Services;
using LaserHMI.Models;
using Prism.Events;
using Prism.Mvvm;
using System;
using System.Collections.ObjectModel;
using System.Security.Claims;
using MaterialDesignThemes.Wpf;
using System.Windows;

namespace LaserHMI.ViewModels
{
    public class MainWindowViewModel : BindableBase
    {
        private string _title = "LaserHMI";
        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value); }
        }
        public ObservableCollection<MenuItemModel> MenuList { get; }

        private MenuItemModel _selectedMenu;
        public MenuItemModel SelectedMenu
        {
            get => _selectedMenu;
            set
            {
                if (SetProperty(ref _selectedMenu, value))
                {
                    UpdateCurrentPage();
                }
            }
        }

        private string _mainPageTitle;
        public string MainPageTitle { get => _mainPageTitle; set => SetProperty(ref _mainPageTitle, value); }

        private object _currentPage;
        public object CurrentPage { get => _currentPage; set => SetProperty(ref _currentPage, value); }

        public WorkAreaViewModel WorkArea { get; }
        public MotionControlViewModel MotionControl { get; }
        public LaserControlViewModel LaserControl { get; }
        public AlarmLogViewModel AlarmLog { get; }
        public ParamSettingViewModel ParamSetting { get; }

        private MenuItemModel _lastValidMenu;

        public MainWindowViewModel(WorkAreaViewModel w, 
            MotionControlViewModel m,
            LaserControlViewModel l,
            AlarmLogViewModel a,
            ParamSettingViewModel p,
            ICommunicationService c)
        {
            WorkArea = w; MotionControl = m; LaserControl = l; AlarmLog = a; ParamSetting = p;
            LaserControl.WorkArea = WorkArea;

            c.OnConnectionStatusChanged += (status) =>
            {
                System.Windows.Application.Current.Dispatcher.Invoke(() =>
                {
                    IsDeviceConnected = status;
                });
            };

            MenuList = new ObservableCollection<MenuItemModel>
            {
                new MenuItemModel("首页", PackIconKind.Home),
                new MenuItemModel("参数设置", PackIconKind.Cog),
                new MenuItemModel("切换皮肤", PackIconKind.Palette)
            };

            SelectedMenu = MenuList[0];
        }

        private void UpdateCurrentPage()
        {
            if (SelectedMenu == null) return;

            if (SelectedMenu.Title == "切换皮肤")
            {
                ThemeManager.ToggleTheme();

                Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                {
                    SelectedMenu = _lastValidMenu;
                }));

                return;
            }

            _lastValidMenu = SelectedMenu;
            MainPageTitle = SelectedMenu.Title;

            switch (SelectedMenu.Title)
            {
                case "首页":
                    CurrentPage = WorkArea;
                    break;
                case "参数设置":
                    CurrentPage = ParamSetting;
                    break;
            }
        }

        public bool IsDeviceConnected { get => _isDeviceConnected; set => SetProperty(ref _isDeviceConnected, value); }
        private bool _isDeviceConnected;
        public string ConnectionStatusText => IsDeviceConnected ? "🟢 通信在线" : "🔴 通信断开";

    }
}
