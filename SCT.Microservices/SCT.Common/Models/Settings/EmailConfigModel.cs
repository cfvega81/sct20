using System.ComponentModel.DataAnnotations;

namespace SCT.Common.Models.Settings;

public class EmailConfigModel
{
	[Required(ErrorMessage = "Se debe especificar el servidor de conexión (SMTP).")]
	public string Server { get; set; }

	[Required(ErrorMessage = "Se debe especificar el puerto de conexión.")]
	public int Port { get; set; }

	public bool Auth { get; set; }

	public bool SetPass { get; set; }
	public bool SetToken { get; set; }

    [Required(ErrorMessage = "Se debe especificar la cuenta de correo.")]
	public string User { get; set; }

	public string Pass { get; set; }
    public bool IsGmail { get; set; }
    public string Token { get; set; }
}
