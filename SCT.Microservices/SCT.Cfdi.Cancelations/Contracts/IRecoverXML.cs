using SCT.Cfdi.Cancelations.Models;
using System;
using System.Collections.ObjectModel;

namespace SCT.Cfdi.Cancelations.Contracts
{
    public interface IRecoverXML: IWaiter
    {
        event EventHandler FilesChanged;

        string Path { get; set; }
        ObservableCollection<FileModel> Files {get;set;}

    }
}
