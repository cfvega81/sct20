using System.ComponentModel;

namespace SCT.Utils.Models
{
    public class RolModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public RolModel()
        {
            GenerateJSON = new Commands.GenerateJSONCommand();
        }

        [System.Text.Json.Serialization.JsonIgnore]
        public Commands.GenerateJSONCommand GenerateJSON { get; set; }

        private int id;
        public int Id
        {
            get { return id; }
            set
            {
                id = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Id"));
            }
        }

        private string nombre;
        public string Nombre
        {
            get { return nombre; }
            set
            {
                nombre = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Nombre"));
            }
        }
    }
}
