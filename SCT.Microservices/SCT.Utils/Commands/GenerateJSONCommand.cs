using SCT.Utils.Contracts;
using System;
using System.Linq;
using System.Windows.Input;
using System.Threading.Tasks;
using System.Windows;

namespace SCT.Utils.Commands
{
    public class GenerateJSONCommand : ICommand
    {
        public event EventHandler CanExecuteChanged;
        bool canExecute;

        public bool CanExecute(object parameter)
        {
            return true;
        }

        public void Execute(object parameter)
        {
            object entity = parameter;
            if (entity == null)
                return;
            var options = new System.Text.Json.JsonSerializerOptions()
            {
                PropertyNamingPolicy = new Common.SnakeNamingPolicy(),
                WriteIndented = true
            };
            string json = System.Text.Json.JsonSerializer.Serialize(entity, entity.GetType(), options);
            Clipboard.SetText(json);
        }
    }
}
