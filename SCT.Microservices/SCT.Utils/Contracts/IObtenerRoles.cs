using System.Windows;

namespace SCT.Utils.Contracts
{
    public interface IObtenerRoles
    {
        System.Collections.ObjectModel.ObservableCollection<Models.RolModel> Roles { get; set; }
        public Visibility Esperar { get; set; }
    }
}
