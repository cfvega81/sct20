using System.Collections.Generic;

namespace SCT.CFDI.Models.v4_0;

public class FENamespace4_0
{
    private static FENamespace4_0 instancia;
    public static FENamespace4_0 Instancia { get { instancia = instancia ?? new FENamespace4_0(); return instancia; } }
    public Dictionary<string, string> Namespaces { get; private set; }

    public FENamespace4_0()
    {
        Namespaces = new Dictionary<string, string>();
        Namespaces.Add("cfdi", "http://www.sat.gob.mx/cfd/4");
        Namespaces.Add("pfic", "http://www.sat.gob.mx/pfic");
        Namespaces.Add("tfd", "http://www.sat.gob.mx/TimbreFiscalDigital");
        Namespaces.Add("pago20", "http://www.sat.gob.mx/Pagos20");
        Namespaces.Add("cartaporte20", "http://www.sat.gob.mx/CartaPorte20");
        Namespaces.Add("cartaporte30", "http://www.sat.gob.mx/CartaPorte30");
        Namespaces.Add("cartaporte31", "http://www.sat.gob.mx/CartaPorte31");
        Namespaces.Add("nomina12", "http://www.sat.gob.mx/nomina12");
    }
}
