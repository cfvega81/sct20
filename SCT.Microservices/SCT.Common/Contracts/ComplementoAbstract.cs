using System.Xml.Serialization;

namespace SCT.Common.Contracts;

public abstract class ComplementoAbstract
{
    [XmlAttribute] public string Version { get; }
}

public abstract class ComplementosContainerAbstract
{
    public abstract T Instancia<T>() where T: ComplementosContainerAbstract;
}


public abstract class PFIntegranteCoordinadoAbstract : ComplementoAbstract { }
public abstract class PagosAbstract : ComplementoAbstract { }
public abstract class CartaPorteAbstract : ComplementoAbstract { }
