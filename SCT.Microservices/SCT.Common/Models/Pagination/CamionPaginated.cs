namespace SCT.Common.Models.Pagination;

public class CamionPaginated
{
	public int CamionId { get; set; }

	public string Numero { get; set; }

	public string Placas { get; set; }

	public string ClaveVehicular { get; set; }

	public string Modelo { get; set; }

    public Estatus Estatus { get; set; }
}
