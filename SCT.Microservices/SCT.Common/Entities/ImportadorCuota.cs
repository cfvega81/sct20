using System;

namespace SCT.Common.Entities;

public class ImportadorCuota
{
    public int ImportadorCuotaId { get; set; }
    public int CuotaId { get; set; }
    public int AlianzaCuotaId { get; set; }
    public int AlianzaSocioId { get; set; }
    public Cuota Cuota { get; set; }
    public DateTime CreatedOn { get; set; }
    public string TokenCreate { get; set; }
    public Session Creator { get; set; }
}
