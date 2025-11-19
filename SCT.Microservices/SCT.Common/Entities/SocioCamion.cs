namespace SCT.Common.Entities;

public class SocioCamion
{
	public int SocioId { get; set; }

	public int CamionId { get; set; }

	public Socio Socio { get; set; }

	public Camion Camion { get; set; }
}
