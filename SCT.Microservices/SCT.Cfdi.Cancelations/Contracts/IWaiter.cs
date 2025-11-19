using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace SCT.Cfdi.Cancelations.Contracts
{
    public interface IWaiter
    {
        event EventHandler<bool> Dispatcher;
        void FireDispatcher(bool isWaiting);
        Visibility IsWaiting { get; set; }
    }
}
