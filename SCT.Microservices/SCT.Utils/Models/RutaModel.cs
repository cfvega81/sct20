using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace SCT.Utils.Models
{
    public class RutaModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public RutaModel()
        {
            GenerateJSON = new Commands.GenerateJSONCommand();
        }

        private string path;
        public string Path
        {
            get { return path; }
            set
            {
                path = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Path"));
            }
        }

        private string category;
        public string Category
        {
            get { return category; }
            set
            {
                category = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Category"));
            }
        }

        private string action;
        public string Action
        {
            get { return action; }
            set
            {
                action = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Action"));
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
