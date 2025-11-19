using System.ComponentModel.DataAnnotations;

namespace SCT.Common.Models.Settings
{
    public class PrintSettingsModel
    {
        [Required(ErrorMessage = "Debe especificar el nombre del equipo")]
        public string HostName { get; set; }
        [Required(ErrorMessage = "Debe especificar el nombre de la impresora")]
        public string PrinterName { get; set; }
    }
}
