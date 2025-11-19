using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace SCT.Utility.Pass
{
    /// <summary>
    /// Lógica de interacción para Login.xaml
    /// </summary>
    public partial class Login : Window
    {
        public Login()
        {
            //InitializeComponent();
            Model = new LoginModel(); 
        }

        public LoginModel Model
        {
            get { return DataContext as LoginModel; }
            set
            {
                DataContext = value;
            }
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (Model != null)
            {
                Model.Password = ((PasswordBox)sender).Password;
            }
        }
    }

    public interface IAuthenticate
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class LoginModel : INotifyPropertyChanged, IAuthenticate
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public LoginModel()
        {
            Authenticate = new AuthenticateCommand();
        }

        string email;
        string password;

        public string Email
        {
            get { return email; }
            set
            {
                if (email != value)
                {
                    email = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Email"));
                    Authenticate.CanExecute(this);
                }
            }
        }
        public string Password
        {
            get { return password; }
            set
            {
                if (password != value)
                {
                    password = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Password"));
                    Authenticate.CanExecute(this);
                }
            }
        }

        public AuthenticateCommand Authenticate { get; set; }
    }

    public class AuthenticateCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;
        bool _canExecute;

        public bool CanExecute(object? parameter)
        {
            var model = parameter as IAuthenticate;
            var __canExecute = model != null && !string.IsNullOrWhiteSpace(model.Email) && !string.IsNullOrWhiteSpace(model.Password);
            if (__canExecute != _canExecute)
            {
                _canExecute = __canExecute;
                CanExecuteChanged?.Invoke(this, EventArgs.Empty);
            }
            return _canExecute;
        }

        public void Execute(object? parameter)
        {
            
        }
    }
}
