using System.ComponentModel.DataAnnotations;

namespace SCT.Common.Models;

public class RegistrarBancoModel
{
    [Required(ErrorMessage = "Debe especificar el nombre")]
    public string Nombre { get; set; }

    [Required(ErrorMessage = "Debe especificar la cuenta bancaria")]
    public string Cuenta { get; set; }
}
