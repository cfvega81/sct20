namespace SCT.Common.Models.Pagination;

public class ViajePaginated
{
	public string Rfc { get; set; }
	public string RazonSocial { get; set; }
	public int ClienteId { get; set; }
	public int NoViajes { get; set; } = 0;
	public decimal Importe { get; set; } = default(decimal);

}
