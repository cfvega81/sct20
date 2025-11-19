using System;

namespace SCT.Common.Models.CFDI;

public class ResultadoCancelacion
{
    public Guid UUID { get; set; }  
    public int Status { get; set; }
    public string Mensaje { get; set; }
    public byte[] AcuseSAT { get; set; }
}
