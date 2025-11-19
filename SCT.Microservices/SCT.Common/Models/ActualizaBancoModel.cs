using System;
using System.ComponentModel.DataAnnotations;

namespace SCT.Common.Models;

public class ActualizaBancoModel
{
    [Required(ErrorMessage = "Debe especificar el banco")]
    public int BancoId { get; set; }

    [Required(ErrorMessage = "Debe especificar el nombre")]
    public string Nombre { get; set; }

    [Required(ErrorMessage = "Debe especificar la cuenta bancaria")]
    public string Cuenta { get; set; }

    public Estatus Estatus { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateTime? SuspendedOn { get; set; }
}
