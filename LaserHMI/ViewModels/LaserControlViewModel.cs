using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace LaserHMI.ViewModels
{
    public class LaserControlViewModel : BindableBase
    {
        public WorkAreaViewModel WorkArea { get; set; }
        public int Power { get; set; } = 80;

        private readonly MotionControlViewModel _motionControl;

        public DelegateCommand StartCommand { get; }
        public DelegateCommand PauseCommand { get; }
        public DelegateCommand StopCommand { get; }
        public DelegateCommand HomeCommand { get; }

        private CancellationTokenSource _cts;
        private bool _isPaused = false;

        public LaserControlViewModel(MotionControlViewModel motionControl)
        {
            _motionControl = motionControl;

            StartCommand = new DelegateCommand(async () => await StartAsync());
            PauseCommand = new DelegateCommand(() => _isPaused = !_isPaused);
            StopCommand = new DelegateCommand(() => _cts?.Cancel());
            HomeCommand = new DelegateCommand(() => { if (WorkArea != null) { WorkArea.LaserX = WorkArea.ZeroX; WorkArea.LaserY = WorkArea.ZeroY; } });
        }

        private async Task StartAsync()
        {
            if (WorkArea == null || WorkArea.TrajectoryPoints.Count == 0) return;

            _cts = new CancellationTokenSource();
            _isPaused = false;

            try
            {
                double lastX = WorkArea.LaserX;
                double lastY = WorkArea.LaserY;

                foreach (var pt in WorkArea.TrajectoryPoints)
                {
                    if (_cts.IsCancellationRequested) break;
                    while (_isPaused) await Task.Delay(100, _cts.Token);

                    double distance = Math.Sqrt(Math.Pow(pt.X - lastX, 2) + Math.Pow(pt.Y - lastY, 2));

                    double speed = _motionControl.MoveSpeed;
                    if (speed <= 0) speed = 3500;

                    double delayMs = (distance / speed) * 1000;

                    if (delayMs < 1) delayMs = 1;
                    if (delayMs > 500) delayMs = 500;

                    WorkArea.LaserX = pt.X;
                    WorkArea.LaserY = pt.Y;

                    lastX = pt.X;
                    lastY = pt.Y;

                    await Task.Delay((int)delayMs, _cts.Token);
                }
            }
            catch (TaskCanceledException) {  }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"加工异常: {ex.Message}");
            }
        }
    }
}
