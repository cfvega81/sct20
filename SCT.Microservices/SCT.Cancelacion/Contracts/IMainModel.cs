using System.Windows.Input;

namespace SCT.Cancelacion.Contracts
{
    public interface IMainModel
    {
        ICommand Start { get; set; }
        ICommand Stop { get; set; }
    }
}
