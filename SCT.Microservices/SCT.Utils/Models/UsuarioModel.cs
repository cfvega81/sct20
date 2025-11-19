using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace SCT.Utils.Models
{
    public class UsuarioModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public UsuarioModel()
        {

        }

        private string email;
        public string Email
        {
            get { return email; }
            set
            {
                email = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Email"));
            }
        }
    }
}
