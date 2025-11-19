using System;
using System.ComponentModel.DataAnnotations;

namespace SCT.Common.Models;

public class ActualizaPermisoModel
{
	[Required(ErrorMessage = "No se ha especificado la concesión.")]
	public int PermisoId { get; set; }

	[Required(ErrorMessage = "Debe especificar el nÃºmero de concesión.")]
	public string Numero { get; set; }

	public Estatus Estatus { get; set; }

	public DateTime CreatedOn { get; set; }

	public DateTime? SuspendedOn { get; set; }
}
