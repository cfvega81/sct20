using SCT.Utils.Commands;
using SCT.Utils.Contracts;
using SCT.Utils.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows;

namespace SCT.Utils.Controllers
{
    public class UsuariosRolController : INotifyPropertyChanged, IDisposable, IObtenerRoles, IObtenerUsuariosPorRol, IObtenerUsuariosNoRol, IAsignarUsuarioToRol, IDesasignarUsuarioToRol
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private ObservableCollection<RolModel> roles;
        private ObservableCollection<UsuarioModel> usuariosRol;
        private ObservableCollection<UsuarioModel> usuariosNoRol;
        private Visibility esperar;
        private RolModel rolSelected;
        private UsuarioModel usuarioSelected;
        private UsuarioModel usuarioToRemoveSelected;

        public UsuariosRolController()
        {
            ObtenerRoles = new Commands.ObtenerRolesCommand();
            ObtenerUsuariosRol = new Commands.ObtenerUsuariosRolCommand();
            ObtenerUsuariosNoRol = new Commands.ObtenerUsuariosNoRolCommand();
            GuardarAsignacionUsuarioToRol = new Commands.GuardarAsignacionUsuarioToRolCommand();
            GuardarAsignacionUsuarioToRol.Executed += GuardarAsignacionUsuarioToRol_Executed;
            GuardarDesasignacionUsuarioToRol = new Commands.GuardarDesasignacionUsuarioToRolCommand();
            GuardarDesasignacionUsuarioToRol.Executed += GuardarDesasignacionUsuarioToRol_Executed;
        }

        private void GuardarDesasignacionUsuarioToRol_Executed(object sender, EventArgs e)
        {
            UsuariosRol = new ObservableCollection<UsuarioModel>();
            UsuariosNoRol = new ObservableCollection<UsuarioModel>();
            ObtenerUsuariosRol.Execute(this);
            ObtenerUsuariosNoRol.Execute(this);
        }

        private void GuardarAsignacionUsuarioToRol_Executed(object sender, EventArgs e)
        {
            UsuariosRol = new ObservableCollection<UsuarioModel>();
            UsuariosNoRol = new ObservableCollection<UsuarioModel>();
            ObtenerUsuariosRol.Execute(this);
            ObtenerUsuariosNoRol.Execute(this);
        }

        public void Dispose()
        {
            ObtenerRoles = null;
            ObtenerUsuariosRol = null;
            ObtenerUsuariosNoRol = null;
            GuardarAsignacionUsuarioToRol.Executed -= GuardarAsignacionUsuarioToRol_Executed;
            GuardarAsignacionUsuarioToRol = null;
            GuardarDesasignacionUsuarioToRol.Executed -= GuardarDesasignacionUsuarioToRol_Executed;
            GuardarDesasignacionUsuarioToRol = null;
        }

        #region Properties
        public ObservableCollection<RolModel> Roles
        {
            get { return roles; }
            set
            {
                roles = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Roles"));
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
        public RolModel RolSelected
        {
            get => rolSelected;
            set
            {
                UsuariosRol = new ObservableCollection<UsuarioModel>();
                UsuariosNoRol = new ObservableCollection<UsuarioModel>();
                rolSelected = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("RolSelected"));
                GuardarAsignacionUsuarioToRol.CanExecute(this);
                GuardarDesasignacionUsuarioToRol.CanExecute(this);
                if (rolSelected != null)
                {
                    ObtenerUsuariosRol.Execute(this);
                    ObtenerUsuariosNoRol.Execute(this);
                }
            }
        }
        public ObservableCollection<UsuarioModel> UsuariosRol
        {
            get { return usuariosRol; }
            set
            {
                usuariosRol = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("UsuariosRol"));
            }
        }
        public ObservableCollection<UsuarioModel> UsuariosNoRol
        {
            get { return usuariosNoRol; }
            set
            {
                usuariosNoRol = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("UsuariosNoRol"));
            }
        }
        public UsuarioModel UsuarioSelected 
        {
            get => usuarioSelected;
            set
            {
                usuarioSelected = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("UsuarioSelected"));
                GuardarAsignacionUsuarioToRol.CanExecute(this);
            }
        }
        public UsuarioModel UsuarioToRemoveSelected
        {
            get => usuarioToRemoveSelected;
            set
            {
                usuarioToRemoveSelected = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("UsuarioToRemoveSelected"));
                GuardarDesasignacionUsuarioToRol.CanExecute(this);
            }
        }
        #endregion

        #region Commands
        public ObtenerRolesCommand ObtenerRoles { get; set; }
        public ObtenerUsuariosRolCommand ObtenerUsuariosRol { get; set; }
        public ObtenerUsuariosNoRolCommand ObtenerUsuariosNoRol { get; set; }
        public GuardarAsignacionUsuarioToRolCommand GuardarAsignacionUsuarioToRol { get; set; }
        public GuardarDesasignacionUsuarioToRolCommand GuardarDesasignacionUsuarioToRol { get; set; }
        #endregion
    }
}
