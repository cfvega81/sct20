using SCT.Cfdi.Cancelations.Models;
using System.Collections.ObjectModel;

namespace SCT.Cfdi.Cancelations.Contracts
{
    public interface ICancelarNominas : IWaiter
    {
        ObservableCollection<FileModel> Files { get; set; }
    }

}
