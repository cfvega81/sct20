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
    /// Interaction logic for Acciones.xaml
    /// </summary>
    public partial class Acciones : Page
    {
        public Acciones()
        {
            InitializeComponent();
            Loaded += Acciones_Loaded;
            Unloaded += Acciones_Unloaded;
        }

        private void Acciones_Unloaded(object sender, RoutedEventArgs e)
        {
            Controller.Dispose();
            Controller = null;
        }

        private void Acciones_Loaded(object sender, RoutedEventArgs e)
        {
            Controller = new Controllers.AccionesController();
            Controller.ObtenerAcciones.Execute(this.Controller);
        }

        public Controllers.AccionesController Controller
        {
            get
            {
                return DataContext as Controllers.AccionesController;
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
