using SCT.Utils.Contracts;
using SCT.Utils.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows;

namespace SCT.Utils.Controllers
{
    public class RutasRolController : INotifyPropertyChanged, IDisposable, IObtenerRoles, IObtenerRutasPorRol, IObtenerRutasNoRol, IAsignarRutaToRol, IDesasignarRutaToRol
    {
        private RolModel rolSelected;
        private RutaModel rutaSelected;
        private RutaModel rutaToRemoveSelected;
        private Visibility esperar;
        private ObservableCollection<RolModel> roles;
        private ObservableCollection<RutaModel> rutasRol;
        private ObservableCollection<RutaModel> rutasNoRol;
        public event PropertyChangedEventHandler PropertyChanged;

        public RutasRolController()
        {
            ObtenerRoles = new Commands.ObtenerRolesCommand();
            ObtenerRutasRol = new Commands.ObtenerRutasRolCommand();
            ObtenerRutasNoRol = new Commands.ObtenerRutasNoRolCommand();
            GuardarAsignacionRutaToRol = new Commands.GuardarAsignacionRutaToRolCommand();
            GuardarAsignacionRutaToRol.Executed += GuardarAsignacionRutaToRol_Executed;
            GuardarDesasignacionRutaToRol = new Commands.GuardarDesasignacionRutaToRolCommand();
            GuardarDesasignacionRutaToRol.Executed += GuardarDesasignacionRutaToRol_Executed;
            GenerarJSON = new Commands.GenerateJSONCommand();
        }

        private void GuardarDesasignacionRutaToRol_Executed(object sender, EventArgs e)
        {
            RutasRol = new ObservableCollection<RutaModel>();
            RutasNoRol = new ObservableCollection<RutaModel>();
            ObtenerRutasRol.Execute(this);
            ObtenerRutasNoRol.Execute(this);
        }

        private void GuardarAsignacionRutaToRol_Executed(object sender, EventArgs e)
        {
            RutasRol = new ObservableCollection<RutaModel>();
            RutasNoRol = new ObservableCollection<RutaModel>();
            ObtenerRutasRol.Execute(this);
            ObtenerRutasNoRol.Execute(this);
        }

        public void Dispose()
        {
            ObtenerRoles = null;
            ObtenerRutasRol = null;
            ObtenerRutasNoRol = null;
            GuardarAsignacionRutaToRol.Executed -= GuardarAsignacionRutaToRol_Executed;
            GuardarAsignacionRutaToRol = null;
            GuardarDesasignacionRutaToRol.Executed -= GuardarDesasignacionRutaToRol_Executed;
            GuardarDesasignacionRutaToRol = null;
            GenerarJSON = null;
        }

        public RolModel RolSelected
        {
            get => rolSelected;
            set
            {
                RutasRol = new ObservableCollection<RutaModel>();
                RutasNoRol = new ObservableCollection<RutaModel>();
                rolSelected = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("RolSelected"));
                GuardarAsignacionRutaToRol.CanExecute(this);
                GuardarDesasignacionRutaToRol.CanExecute(this);
                GenerarJSON.CanExecute(this);
                if (rolSelected != null)
                {
                    ObtenerRutasRol.Execute(this);
                    ObtenerRutasNoRol.Execute(this);
                }
            }
        }
        public RutaModel RutaSelected
        {
            get => rutaSelected;
            set
            {
                rutaSelected = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("RutaSelected"));
                GuardarAsignacionRutaToRol.CanExecute(this);
            }
        }
        public RutaModel RutaToRemoveSelected
        {
            get => rutaToRemoveSelected;
            set
            {
                rutaToRemoveSelected = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("RutaToRemoveSelected"));
                GuardarDesasignacionRutaToRol.CanExecute(this);
            }
        }
        public ObservableCollection<RolModel> Roles
        {
            get { return roles; }
            set
            {
                roles = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Roles"));
            }
        }
        public ObservableCollection<RutaModel> RutasRol
        {
            get { return rutasRol; }
            set
            {
                rutasRol = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("RutasRol"));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Data"));
            }
        }
        public ObservableCollection<RutaModel> RutasNoRol
        {
            get { return rutasNoRol; }
            set
            {
                rutasNoRol = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("RutasNoRol"));
            }
        }
        public Visibility Esperar
        {
            get => esperar;
            set
            {
                esperar = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Esperar"));
            }
        }

        public Commands.ObtenerRolesCommand ObtenerRoles { get; set; }
        public Commands.ObtenerRutasRolCommand ObtenerRutasRol { get; set; }
        public Commands.ObtenerRutasNoRolCommand ObtenerRutasNoRol { get; set; }
        public Commands.GuardarAsignacionRutaToRolCommand GuardarAsignacionRutaToRol { get; set; }
        public Commands.GuardarDesasignacionRutaToRolCommand GuardarDesasignacionRutaToRol { get; set; }
        public Commands.GenerateJSONCommand GenerarJSON { get; set; }
        public object[] Data
        {
            get
            {
                return RutasRol.Select(e => e.Path).ToArray();
            }
            set { }
        }
    }
}
