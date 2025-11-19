using System.ComponentModel;

namespace SCT.Utils.Models
{
    public class AccionModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public AccionModel()
        {
            GenerateJSON = new Commands.GenerateJSONCommand();
        }

        private string name;
        public string Name
        {
            get { return name; }
            set
            {
                name = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Name"));
            }
        }

        private string description;
        public string Description
        {
            get { return description; }
            set
            {
                description = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Description"));
            }
        }

        [System.Text.Json.Serialization.JsonIgnore]
        public Commands.GenerateJSONCommand GenerateJSON { get; set; }
    }
}
