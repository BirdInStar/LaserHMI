using LaserHMI.Services;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace LaserHMI.ViewModels
{
    public class WorkAreaViewModel : BindableBase
    {
        public double LaserX { get => _laserX; set => SetProperty(ref _laserX, value); }
        private double _laserX = 200;
        public double LaserY { get => _laserY; set => SetProperty(ref _laserY, value); }
        private double _laserY = 200;

        public double ZeroX { get => _zeroX; set => SetProperty(ref _zeroX, value); }
        private double _zeroX;
        public double ZeroY { get => _zeroY; set => SetProperty(ref _zeroY, value); }
        private double _zeroY;

        private PointCollection _trajectoryPoints = new();
        public PointCollection TrajectoryPoints
        {
            get => _trajectoryPoints;
            set => SetProperty(ref _trajectoryPoints, value);
        }

        public DelegateCommand<string> DrawShapeCommand { get; }
        public DelegateCommand SetZeroCommand { get; }
        public DelegateCommand GoHomeCommand { get; }

        public IEnumerable<int> XTicks => Enumerable.Range(0, 21).Select(i => i * 100);
        public IEnumerable<int> YTicks => Enumerable.Range(0, 21).Select(i => i * 100);

        public WorkAreaViewModel(ICommunicationService commService)
        {
            SetZeroCommand = new DelegateCommand(() => { ZeroX = LaserX; ZeroY = LaserY; });
            GoHomeCommand = new DelegateCommand(() => { LaserX = ZeroX; LaserY = ZeroY; });
            DrawShapeCommand = new DelegateCommand<string>(DrawShape);

            commService.OnDataReceived += (data) =>
            {
                if (data.StartsWith("<") && data.Contains("MPos:"))
                {
                    var parts = data.Split('|');
                    var mPosPart = parts.FirstOrDefault(p => p.StartsWith("MPos:"));
                    if (mPosPart != null)
                    {
                        var coords = mPosPart.Substring(5).Split(',');
                        if (coords.Length >= 2 &&
                            double.TryParse(coords[0], out var x) &&
                            double.TryParse(coords[1], out var y))
                        {
                            Application.Current.Dispatcher.Invoke(() =>
                            {
                                LaserX = x;
                                LaserY = y;
                            });
                        }
                    }
                }
            };
        }

        private void DrawShape(string shape)
        {
            var newPoints = new PointCollection();

            if (shape == "Circle")
            {
                for (int i = 0; i <= 360; i += 5)
                    newPoints.Add(new Point(200 + 100 * Math.Cos(i * Math.PI / 180), 200 + 100 * Math.Sin(i * Math.PI / 180)));
            }
            else if (shape == "Square")
            {
                for (int x = 100; x <= 300; x += 5) newPoints.Add(new Point(x, 100));
                for (int y = 100; y <= 300; y += 5) newPoints.Add(new Point(300, y));
                for (int x = 300; x >= 100; x -= 5) newPoints.Add(new Point(x, 300));
                for (int y = 300; y >= 100; y -= 5) newPoints.Add(new Point(100, y));
            }

            TrajectoryPoints = newPoints;
        }

    }
}
