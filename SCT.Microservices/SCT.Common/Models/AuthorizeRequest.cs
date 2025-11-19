using System.ComponentModel.DataAnnotations;

namespace SCT.Common.Models;

public class AuthorizeRequest : AuthenticateRequest
{
	[Required(ErrorMessage = "Debe especificar la url para autorizar.")]
	public string Url { get; set; }
}
