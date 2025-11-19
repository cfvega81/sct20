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
    /// Interaction logic for Rutas.xaml
    /// </summary>
    public partial class Rutas : Page
    {
        public Rutas()
        {
            InitializeComponent();
            Loaded += Rutas_Loaded;
            Unloaded += Rutas_Unloaded;
        }

        private void Rutas_Unloaded(object sender, RoutedEventArgs e)
        {
            Controller.Dispose();
            Controller = null;
        }

        private void Rutas_Loaded(object sender, RoutedEventArgs e)
        {
            Controller = new Controllers.RutasController();
            Controller.ObtenerRutas.Execute(this.Controller);
        }

        public Controllers.RutasController Controller
        {
            get
            {
                return DataContext as Controllers.RutasController;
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
