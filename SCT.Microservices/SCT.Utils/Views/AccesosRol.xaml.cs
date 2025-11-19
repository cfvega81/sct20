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
    /// Lógica de interacción para AccesosRol.xaml
    /// </summary>
    public partial class AccesosRol : Page
    {
        public AccesosRol()
        {
            InitializeComponent();
            Loaded += AccesosRol_Loaded;
            Unloaded += AccesosRol_Unloaded;
        }

        private void AccesosRol_Unloaded(object sender, RoutedEventArgs e)
        {
            Controller.Dispose();
            Controller = null;
        }

        private void AccesosRol_Loaded(object sender, RoutedEventArgs e)
        {
            Controller = new Controllers.AccionesRolController();
            Controller.ObtenerRoles.Execute(Controller);
        }

        public Controllers.AccionesRolController Controller
        {
            get
            {
                return DataContext as Controllers.AccionesRolController;
            }
            set
            {
                DataContext = value;
            }
        }
    }
}
