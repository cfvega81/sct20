using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SCT.Utils.Views
{
    /// <summary>
    /// Lógica de interacción para UsuariosRol.xaml
    /// </summary>
    public partial class UsuariosRol : Page
    {
        public UsuariosRol()
        {
            InitializeComponent();
            Loaded += UsuariosRol_Loaded;
            Unloaded += UsuariosRol_Unloaded;
        }

        private void UsuariosRol_Unloaded(object sender, RoutedEventArgs e)
        {
            Controller.Dispose();
            Controller = null;
        }

        private void UsuariosRol_Loaded(object sender, RoutedEventArgs e)
        {
            Controller = new Controllers.UsuariosRolController();
            Controller.ObtenerRoles.Execute(Controller);
        }

        public Controllers.UsuariosRolController Controller {
            get { return DataContext as Controllers.UsuariosRolController; }
            set { DataContext = value; }
        }
    }
}
