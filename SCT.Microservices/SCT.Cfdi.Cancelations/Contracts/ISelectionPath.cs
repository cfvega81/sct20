using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SCT.Cfdi.Cancelations.Contracts
{
    public interface ISelectionPath
    {
        event EventHandler<string> PathChanged;
        string Path { get; set; }
    }
}
