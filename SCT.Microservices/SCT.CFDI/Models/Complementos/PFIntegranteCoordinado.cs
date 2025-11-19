using System.Xml.Serialization;
using SCT.Common.Contracts;

namespace SCT.CFDI.Models.Complementos;

public class PFIntegranteCoordinado : PFIntegranteCoordinadoAbstract
{
	[XmlAttribute(AttributeName = "version")]
	public string Version
	{
		get
		{
			return "1.0";
		}
		set
		{
		}
	}

	[XmlAttribute]
	public string ClaveVehicular { get; set; }

	[XmlAttribute]
	public string Placa { get; set; }

	[XmlAttribute]
	public string RFCPF { get; set; }
}
