using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection.Metadata;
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
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindowModel Model { get { return DataContext as MainWindowModel; } set { DataContext = value; } }

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
            Unloaded += MainWindow_Unloaded;
            Model = new MainWindowModel(this);
        }

        private void MainWindow_Unloaded(object sender, RoutedEventArgs e)
        {
            this.myFrame.Navigated -= MyFrame_Navigated;
        }
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            this.myFrame.Navigated += MyFrame_Navigated;
        }

        private void MyFrame_Navigated(object sender, NavigationEventArgs e)
        {
            (e.Content as Page).FontSize = this.FontSize;
        }

        private void Menu_AccionesClicked(object sender, RoutedEventArgs e)
        {
            navigate(new Uri("Views/Acciones.xaml", UriKind.Relative));
        }

        private void Menu_RutasClicked(object sender, RoutedEventArgs e)
        {
            navigate(new Uri("Views/Rutas.xaml", UriKind.Relative));
        }

        private void Menu_RutasRolClicked(object sender, RoutedEventArgs e)
        {
            navigate(new Uri("Views/RutasRol.xaml", UriKind.Relative));
        }

        private void Menu_AccesosRolClicked(object sender, RoutedEventArgs e)
        {
            navigate(new Uri("Views/AccesosRol.xaml", UriKind.Relative));
        }

        private void Menu_UsuariosRolClicked(object sender, RoutedEventArgs e)
        {
            navigate(new Uri("Views/UsuariosRol.xaml", UriKind.Relative));
        }

        private void navigate(Uri uri)
        {
            bool exists = false;
            bool goBack = false;
            bool goForw = false;
            if (myFrame.BackStack != null)
            {
                var x = from r in myFrame.BackStack?.Cast<JournalEntry>()
                        where r.Source == uri
                        select r;
                goBack = exists = x.Any();
            }
            if (!exists && myFrame.ForwardStack != null)
            {
                var x = from r in myFrame.ForwardStack?.Cast<JournalEntry>()
                        where r.Source == uri
                        select r;
                goForw = exists = x.Any();
            }

            if (!exists)
                myFrame.Navigate(uri);
            else if (goBack)
                myFrame.GoBack();
            else if (goForw)
                myFrame.GoForward();
        }
    }

    public class MainWindowModel
    {
        public MainWindowModel(MainWindow window)
        {
            ChangeFontSize = new ChangeFontSizeCommand();
            Window = window;
            FontSizeSmall = new ChangeFontSizeParameterCommand() { Size = 10, Model = Window };
            FontSizeNormal = new ChangeFontSizeParameterCommand() { Size = 14, Model = Window };
            FontSizeBig = new ChangeFontSizeParameterCommand() { Size = 18, Model = Window };
            FontSizeExtraBig = new ChangeFontSizeParameterCommand() { Size = 22, Model = Window };
        }

        public ChangeFontSizeCommand ChangeFontSize { get; set; }
        public MainWindow Window { get; set; }
        public ChangeFontSizeParameterCommand FontSizeSmall { get; set; }
        public ChangeFontSizeParameterCommand FontSizeNormal { get; set; }
        public ChangeFontSizeParameterCommand FontSizeBig { get; set; }
        public ChangeFontSizeParameterCommand FontSizeExtraBig { get; set; }
    }

    public class ChangeFontSizeCommand : ICommand
    {
        public event EventHandler CanExecuteChanged;

        public bool CanExecute(object parameter)
        {
            return true;
        }

        public void Execute(object parameter)
        {
            var model = parameter as ChangeFontSizeParameterCommand;
            if (model == null)
                return;
            model.Model.FontSize = model.Size;
            var frame = (model.Model.Content as Grid).Children[2] as Frame;
            var page = frame.NavigationService.Content as Page;
            if (page != null)
                page.FontSize = model.Size;
        }
    }

    public class ChangeFontSizeParameterCommand
    {
        public double Size { get; set; }
        public Window Model { get; set; }
    }
}
