namespace SCT.Common.Entities;

public class SocioPermiso
{
	public int SocioId { get; set; }
	public int PermisoId { get; set; }
	public string Token { get; set; }
    public int AuthorizationId { get; set; }
    public Socio Socio { get; set; }
	public Permiso Permiso { get; set; }
	public Session Sesion { get; set; }
	public Authorization Authorization { get; set; }
}
