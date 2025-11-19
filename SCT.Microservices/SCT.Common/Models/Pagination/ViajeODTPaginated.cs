namespace SCT.Common.Models.Pagination;

public class ViajeODTPaginated
{
	public string Rfc { get; set; }
	public string RazonSocial { get; set; }
	public int ClienteId { get; set; }
	public int NoOdts { get; set; } = 0;
	public int NoViajes { get; set; } = 0;
	public decimal Importe { get; set; } = default(decimal);

}
