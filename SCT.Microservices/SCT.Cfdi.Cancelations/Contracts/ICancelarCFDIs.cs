using SCT.Cfdi.Cancelations.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace SCT.Cfdi.Cancelations.Contracts
{
    public interface ICancelarCFDIs : IWaiter
    {
        ObservableCollection<FileModel> Files { get; set; }

    }

}
