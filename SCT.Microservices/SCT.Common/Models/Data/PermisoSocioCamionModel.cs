namespace SCT.Common.Models.Data;

public class PermisoSocioCamionModel
{
    public int PermisoId { get; set; }
    public int? CamionId { get; set; }
    public int? SocioId { get; set; }
    public string Numero { get; set; }
    public short Estatus { get; set; }
    public string RazonSocial { get; set; }
    public string NumeroCamion { get; set; }
}
