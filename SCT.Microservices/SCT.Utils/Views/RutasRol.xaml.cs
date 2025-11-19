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
    /// Lógica de interacción para RutasRol.xaml
    /// </summary>
    public partial class RutasRol : Page
    {
        public RutasRol()
        {
            InitializeComponent();
            Loaded += RutasRol_Loaded;
            Unloaded += RutasRol_Unloaded;
        }

        private void RutasRol_Unloaded(object sender, RoutedEventArgs e)
        {
            Controller.Dispose();
            Controller = null;
        }

        private void RutasRol_Loaded(object sender, RoutedEventArgs e)
        {
            Controller = new Controllers.RutasRolController();
            Controller.ObtenerRoles.Execute(Controller);
        }

        public Controllers.RutasRolController Controller 
        {
            get
            {
                return DataContext as Controllers.RutasRolController; 
            }
            set
            {
                DataContext = value;
            }
        }

        private void Page_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (Keyboard.Modifiers != ModifierKeys.Control)
                return;
            if ((e.Delta > 0 ? FontSize + 2 : e.Delta < 0 ? FontSize - 2 : FontSize) <= 0)
                return;
            FontSize = e.Delta > 0 ? FontSize += 2 : e.Delta < 0 ? FontSize -= 2 : FontSize;
        }
    }
}
