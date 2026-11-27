using LaserHMI.Services;
using LaserHMI.ViewModels;
using LaserHMI.Views;
using Prism.Ioc;
using Prism.Services.Dialogs;
using System.Windows;

namespace LaserHMI
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App
    {
        protected override Window CreateShell()
        {
            return Container.Resolve<MainWindow>();
        }

        protected override void OnInitialized()
        {
            var dialogService = Container.Resolve<IDialogService>();

            dialogService.ShowDialog(nameof(ConnectionWindow), null, (result) =>
            {
                if (result.Result == ButtonResult.OK)
                {
                    base.OnInitialized();
                }
                else
                {
                    Current.Shutdown();
                }
            });
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterSingleton<IFetchLog, MockFetchLog>();
            containerRegistry.RegisterSingleton<ICommunicationService, CommunicationManager>();
            containerRegistry.RegisterDialog<ConnectionWindow, ConnectionViewModel>();

            containerRegistry.RegisterSingleton<WorkAreaViewModel>();
            containerRegistry.RegisterSingleton<MotionControlViewModel>();
            containerRegistry.RegisterSingleton<LaserControlViewModel>();
            containerRegistry.RegisterSingleton<AlarmLogViewModel>();
            containerRegistry.RegisterSingleton<ParamSettingViewModel>();
            containerRegistry.Register<MainWindowViewModel>();
        }
    }
}
