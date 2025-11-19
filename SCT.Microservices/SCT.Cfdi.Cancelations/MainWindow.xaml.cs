using Microsoft.Extensions.Hosting;
using SCT.Cfdi.Cancelations.Models;
using System;
using System.Windows;

namespace SCT.Cfdi.Cancelations
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow(MainWindowModel model, HostBuilderContext context)
        {
            InitializeComponent();
            Model = model;
            Model.Dispatcher += Model_Dispatcher;
            this.Title += $" - ({context.HostingEnvironment.EnvironmentName})";
        }

        private void Model_Dispatcher(object? sender, bool e)
        {
            Dispatcher.BeginInvoke(new Action(() => { 
                Model.IsWaiting = e ? Visibility.Visible : Visibility.Collapsed;
            }));
        }

        public MainWindowModel Model
        {
            get { return DataContext as MainWindowModel; }
            set { DataContext = value; }
        }
    }
}
