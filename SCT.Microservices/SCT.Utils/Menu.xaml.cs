using System;
using System.Collections.Generic;
using System.ComponentModel;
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

namespace SCT.Utils
{
    /// <summary>
    /// Interaction logic for Menu.xaml
    /// </summary>
    public partial class Menu : UserControl
    {
        public static readonly RoutedEvent AccionesClickedEvent = EventManager.RegisterRoutedEvent("AccionesClicked", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(Menu));
        public static readonly RoutedEvent RutasClickedEvent = EventManager.RegisterRoutedEvent("RutasClicked", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(Menu));
        public static readonly RoutedEvent RutasRolClickedEvent = EventManager.RegisterRoutedEvent("RutasRolClicked", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(Menu));
        public static readonly RoutedEvent AccesosRolClickedEvent = EventManager.RegisterRoutedEvent("AccesosRolClicked", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(Menu));
        public static readonly RoutedEvent UsuariosRolClickedEvent = EventManager.RegisterRoutedEvent("UsuariosRolClicked", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(Menu));

        public event RoutedEventHandler AccionesClicked
        {
            add { AddHandler(AccionesClickedEvent, value); }
            remove { RemoveHandler(AccionesClickedEvent, value); }
        }

        public event RoutedEventHandler RutasClicked
        {
            add { AddHandler(RutasClickedEvent, value); }
            remove { RemoveHandler(RutasClickedEvent, value); }
        }

        public event RoutedEventHandler RutasRolClicked
        {
            add { AddHandler(RutasRolClickedEvent, value); }
            remove { RemoveHandler(RutasRolClickedEvent, value); }
        }

        public event RoutedEventHandler AccesosRolClicked
        {
            add { AddHandler(AccesosRolClickedEvent, value); }
            remove { RemoveHandler(AccesosRolClickedEvent, value); }
        }

        public event RoutedEventHandler UsuariosRolClicked
        {
            add { AddHandler(UsuariosRolClickedEvent, value); } 
            remove { RemoveHandler(UsuariosRolClickedEvent, value); }
        }

        public Menu()
        {
            InitializeComponent();
        }

        void RaiseAccionesClickedEvent()
        {
            RoutedEventArgs args = new RoutedEventArgs(Menu.AccionesClickedEvent);
            RaiseEvent(args);
        }

        void RaiseRutasClickedEvent()
        {
            RoutedEventArgs args = new RoutedEventArgs(Menu.RutasClickedEvent);
            RaiseEvent(args);
        }

        void RaiseRutasRolClickedEvent()
        {
            RoutedEventArgs args = new RoutedEventArgs(Menu.RutasRolClickedEvent);
            RaiseEvent(args);
        }

        void RaiseAccesosRolClickedEvent()
        {
            RoutedEventArgs args = new RoutedEventArgs(Menu.AccesosRolClickedEvent);
            RaiseEvent(args);
        }

        void RaiseUsuariosRolClickedEvent()
        {
            RoutedEventArgs args = new RoutedEventArgs(Menu.UsuariosRolClickedEvent);
            RaiseEvent(args);
        }

        private void Acciones_Click(object sender, RoutedEventArgs e)
        {
            RaiseAccionesClickedEvent();
            activateButton(e.Source as Button);
        }

        private void Rutas_Click(object sender, RoutedEventArgs e)
        {
            RaiseRutasClickedEvent();
            activateButton(e.Source as Button);
        }

        private void RutasRol_Click(object sender, RoutedEventArgs e)
        {
            RaiseRutasRolClickedEvent();
            activateButton(e.Source as Button);
        }

        private void AccesosRol_Click(object sender, RoutedEventArgs e)
        {
            RaiseAccesosRolClickedEvent();
            activateButton(e.Source as Button);
        }

        private void UsuariosRol_Click(object sender, RoutedEventArgs e)
        {
            RaiseUsuariosRolClickedEvent();
            activateButton(e.Source as Button);
        }

        private void activateButton(Button button)
        {
            var childrens = ((Content as Grid).Children[0] as StackPanel).Children;
            for (int i = 0; i < childrens.Count; i++)
                (childrens[i] as Button).Background = Brushes.WhiteSmoke;
            button.Background = Brushes.LightSteelBlue;
        }
    }
}
