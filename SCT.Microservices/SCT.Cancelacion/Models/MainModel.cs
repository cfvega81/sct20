using SCT.Cancelacion.Contracts;
using System.ComponentModel;
using System.Windows.Input;

namespace SCT.Cancelacion.Models
{
    internal class MainModel : INotifyPropertyChanged, IMainModel
    {
        public ICommand Start { get; set; }
        public ICommand Stop { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;

        public MainModel(IStartCommand startCommand, IStopCommand stopCommand)
        {
            Start = startCommand;
            Stop = stopCommand;
        }
    }
}
