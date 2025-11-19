using System.ComponentModel.DataAnnotations;

namespace SCT.Common.Models;

public class RequestAuthorizeRequest
{
    [Required(ErrorMessage = "Debe especificar la url para autorizar.")]
    public string Url { get; set; }
    [Required(ErrorMessage = "Debe especificar el mensaje.")]
    public string Message { get; set; }
}
