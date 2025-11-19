namespace SCT.Common.Entities;

public class PermisoCamion
{
    public int PermisoId { get; set; }
    public int CamionId { get; set; }
    public Permiso Permiso { get; set; }
    public Camion Camion { get; set; }
}
