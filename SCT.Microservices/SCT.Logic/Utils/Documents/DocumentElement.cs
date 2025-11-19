using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Xml.Linq;
using Spire.Pdf.Graphics;
using Spire.Pdf.HtmlConverter;
using Spire.Pdf.HtmlConverter.Qt;

namespace SCT.Logic.Utils.Documents;

public class DocumentElement : BaseElement
{
	private readonly XDocument xmlLayout;

	public DocumentElement(XDocument xmlLayout)
		: base("document")
	{
		this.xmlLayout = xmlLayout;
		AddElement("document", this);
	}

	public override void Execute(XElement xElement, object data, Dictionary<string, object> dicParameters)
	{
		IEnumerable<XNode> nodes = xElement.Nodes();
		foreach (XNode node in nodes)
		{
			BaseElement element = ProcessElement((node as XElement)?.Name);
			if (node is XElement && (node as XElement).Name != "style" && element == null)
			{
				Execute(node as XElement, data, dicParameters);
			}
			else if (element != null)
			{
				element.Execute(node as XElement, data, dicParameters);
			}
			else if (node is XText)
			{
				WriteProperty(node as XText, data);
				WriteParameter(node as XText, dicParameters);
			}
		}
	}

	public byte[] Start(object data, Dictionary<string, object> dicParameters)
	{
		byte[] buffer = null;
		try
		{
			string html = StartHtml(data, dicParameters);
			using MemoryStream ms = new MemoryStream();
			PaperSize pSize = new PaperSize("Letter", 850, 1100);
			pSize.RawKind = 1;
			HtmlConverter.Convert(html, ms, enableJavaScript: false, 500, new SizeF(pSize.Width, pSize.Height), new PdfMargins(39f), LoadHtmlType.SourceCode);
			buffer = ms.ToArray();
		}
		catch (Exception)
		{
		}
		return buffer;
	}

	public string StartHtml(object data, Dictionary<string, object> dicParameters)
	{
		XElement xElement = xmlLayout.Element(element);
		try
		{
			Execute(xElement, data, dicParameters);
			return xElement.ToString().Replace("&amp;", "&");
		}
		catch (Exception)
		{
			throw;
		}
	}
}
