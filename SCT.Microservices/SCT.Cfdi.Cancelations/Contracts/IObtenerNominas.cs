using SCT.Cfdi.Cancelations.Models;
using System.Collections.ObjectModel;

namespace SCT.Cfdi.Cancelations.Contracts
{
    public interface IObtenerNominas : IWaiter
    {
        bool EsNomina { get; set; }
        ObservableCollection<FileModel> Files { get; set; }
    }

}
