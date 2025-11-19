namespace SCT.Common.Models;

public class OperacionResponse<T> : GenericResponse
{
	public T Modelo { get; set; }
}
