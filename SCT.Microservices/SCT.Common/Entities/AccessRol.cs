namespace SCT.Common.Entities;

public class AccessRol
{
	public int RolId { get; set; }

	public int AccessId { get; set; }

	public Rol Rol { get; set; }

	public Access Access { get; set; }
}
