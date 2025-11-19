using SCT.Cancelacion.Contracts;
using System.Windows;

namespace SCT.Cancelacion
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public IMainModel Model
        {
            get { return DataContext as IMainModel; }
            set { DataContext = value; }
        }

        public MainWindow(IMainModel mainModel)
        {
            this.Model = mainModel;
            InitializeComponent();
        }
    }
}
