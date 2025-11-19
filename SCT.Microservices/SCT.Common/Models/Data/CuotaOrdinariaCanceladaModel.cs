namespace SCT.Common.Models.Data;

public class CuotaOrdinariaCanceladaModel
{
    public int CuotaId { get; set; }
    public string Numero { get; set; }
    public int PermisoId { get; set; }
    public int SocioId { get; set; }
    public short mes { get; set; }
    public short anio { get; set; }
}

