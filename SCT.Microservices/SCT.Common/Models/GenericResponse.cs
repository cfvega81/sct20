namespace SCT.Common.Models;

public class GenericResponse<T> : GenericResponse
{
	public T Data { get; set; }
}
public class GenericResponse
{
	public bool Status { get; set; }

	public string Message { get; set; }
}
