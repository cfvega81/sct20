using System.ComponentModel.DataAnnotations;

namespace SCT.Common.Models.Settings;

public class NCModel
{
    [Required(ErrorMessage = "Se debe especificar el tipo de relación para la nota de crédito.")]
    public string TipoRelacion { get; set; }
    public string ClaveProdServ { get; set; }
    public string ProdServ { get; set; }
    public string ClaveUnidad { get; set; }
    public string Unidad { get; set; }
    public string UsoCFDI { get; set; } 

}
