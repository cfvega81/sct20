using System.Collections.Generic;

namespace SCT.CFDI.Models.v3_3;

public class FENamespace3_3
{
    private static FENamespace3_3 instancia;
    public static FENamespace3_3 Instancia { get { instancia = instancia ?? new FENamespace3_3(); return instancia; } }
    public Dictionary<string, string> Namespaces { get; private set; }

    public FENamespace3_3()
    {
        Namespaces = new Dictionary<string, string>();
        Namespaces.Add("cfdi", "http://www.sat.gob.mx/cfd/3");
        Namespaces.Add("pfic", "http://www.sat.gob.mx/pfic");
        Namespaces.Add("tfd", "http://www.sat.gob.mx/TimbreFiscalDigital");
        Namespaces.Add("pago10", "http://www.sat.gob.mx/Pagos");
    }
}
