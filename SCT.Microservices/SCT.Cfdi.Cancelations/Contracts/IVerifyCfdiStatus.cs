using SCT.Cfdi.Cancelations.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SCT.Cfdi.Cancelations.Contracts
{
    public interface IVerifyCfdiStatus : IWaiter
    {
        ObservableCollection<FileModel> Files {get;set;}
        bool IsVerified { get; set; }
        bool EsNomina { get; set; }
    }
}
