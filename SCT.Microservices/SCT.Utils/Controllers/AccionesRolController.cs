using SCT.Utils.Contracts;
using SCT.Utils.Models;
using SCT.Utils.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows;

namespace SCT.Utils.Controllers
{
    public class AccionesRolController : INotifyPropertyChanged, IDisposable, IObtenerRoles, IObtenerAccionesNoRol, IObtenerAccionesPorRol, IAsignarAccionToRol, IDesasignarAccionToRol
    {
        private RolModel rolSelected;
        private AccionModel accionSelected;
        private AccionModel accionToRemoveSelected;
        private Visibility esperar;
        private ObservableCollection<RolModel> roles;
        private ObservableCollection<AccionModel> accionesRol;
        private ObservableCollection<AccionModel> accionesNoRol;
        public event PropertyChangedEventHandler PropertyChanged;

        public AccionesRolController()
        {
            ObtenerRoles = new Commands.ObtenerRolesCommand();
            ObtenerAccionesRol = new Commands.ObtenerAccionesRolCommand();
            ObtenerAccionesNoRol = new Commands.ObtenerAccionesNoRolCommand();
            GuardarAsignacionAccionToRol = new Commands.GuardarAsignacionAccionToRolCommand();
            GuardarAsignacionAccionToRol.Executed += GuardarAsignacionAccionToRol_Executed;
            GuardarDesasignacionAccionToRol = new Commands.GuardarDesasignacionAccionToRolCommand();
            GuardarDesasignacionAccionToRol.Executed += GuardarDesasignacionAccionToRol_Executed;
            GenerarJSON = new Commands.GenerateJSONCommand();
        }

        private void GuardarDesasignacionAccionToRol_Executed(object sender, EventArgs e)
        {
            AccionesRol = new ObservableCollection<AccionModel>();
            AccionesNoRol = new ObservableCollection<AccionModel>();
            ObtenerAccionesRol.Execute(this);
            ObtenerAccionesNoRol.Execute(this);
        }

        private void GuardarAsignacionAccionToRol_Executed(object sender, EventArgs e)
        {
            AccionesRol = new ObservableCollection<AccionModel>();
            AccionesNoRol = new ObservableCollection<AccionModel>();
            ObtenerAccionesRol.Execute(this);
            ObtenerAccionesNoRol.Execute(this);
        }

        public void Dispose()
        {
            ObtenerRoles = null;
            ObtenerAccionesRol = null;
            ObtenerAccionesNoRol = null;
            GuardarAsignacionAccionToRol.Executed -= GuardarAsignacionAccionToRol_Executed;
            GuardarAsignacionAccionToRol = null;
            GuardarDesasignacionAccionToRol.Executed -= GuardarDesasignacionAccionToRol_Executed;
            GuardarDesasignacionAccionToRol = null;
            GenerarJSON = null;
        }

        public RolModel RolSelected
        {
            get => rolSelected;
            set
            {
                AccionesRol = new ObservableCollection<AccionModel>();
                AccionesNoRol = new ObservableCollection<AccionModel>();
                rolSelected = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("RolSelected"));
                GuardarAsignacionAccionToRol.CanExecute(this);
                GuardarDesasignacionAccionToRol.CanExecute(this);
                GenerarJSON.CanExecute(this);
                if (rolSelected != null)
                {
                    ObtenerAccionesRol.Execute(this);
                    ObtenerAccionesNoRol.Execute(this);
                }
            }
        }
        public AccionModel AccionSelected
        {
            get => accionSelected;
            set
            {
                accionSelected = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("AccionSelected"));
                GuardarAsignacionAccionToRol.CanExecute(this);
            }
        }
        public AccionModel AccionToRemoveSelected
        {
            get => accionToRemoveSelected;
            set
            {
                accionToRemoveSelected = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("AccionToRemoveSelected"));
                GuardarDesasignacionAccionToRol.CanExecute(this);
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
        public ObservableCollection<AccionModel> AccionesRol
        {
            get { return accionesRol; }
            set
            {
                accionesRol = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("AccionesRol"));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Data"));
            }
        }
        public ObservableCollection<AccionModel> AccionesNoRol
        {
            get { return accionesNoRol; }
            set
            {
                accionesNoRol = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("AccionesNoRol"));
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
        public Commands.ObtenerAccionesRolCommand ObtenerAccionesRol { get; set; }
        public Commands.ObtenerAccionesNoRolCommand ObtenerAccionesNoRol { get; set; }
        public Commands.GuardarAsignacionAccionToRolCommand GuardarAsignacionAccionToRol { get; set; }
        public Commands.GuardarDesasignacionAccionToRolCommand GuardarDesasignacionAccionToRol { get; set; }
        public Commands.GenerateJSONCommand GenerarJSON { get; set; }
        public object[] Data
        {
            get
            {
                return AccionesRol.Select(e => e.Name).ToArray();
            }
            set { }
        }
    }
}
