using Prism.Commands;
using Prism.Mvvm;

namespace LaserHMI.ViewModels
{
    public class MotionControlViewModel : BindableBase
    {
        public double MoveDistance { get; set; } = 10.0;
        public double MoveSpeed { get; set; } = 3500;
        public double Frequency { get; set; } = 20;

        public DelegateCommand<string> MoveCommand { get; }

        private readonly WorkAreaViewModel _ws;

        public MotionControlViewModel(WorkAreaViewModel ws)
        {
            _ws = ws;
            MoveCommand = new DelegateCommand<string>(Move);
        }

        private void Move(string dir)
        {
            switch (dir)
            {
                case "Up": _ws.LaserY -= MoveDistance; break;
                case "Down": _ws.LaserY += MoveDistance; break;
                case "Left": _ws.LaserX -= MoveDistance; break;
                case "Right": _ws.LaserX += MoveDistance; break;
            }
        }
    }
}
