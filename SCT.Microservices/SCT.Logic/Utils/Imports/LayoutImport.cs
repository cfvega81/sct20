using System.Threading.Tasks;
using System.Xml.Linq;
using OfficeOpenXml;
using SCT.Common.Contracts;

namespace SCT.Logic.Utils.Imports;

public class LayoutImport : BaseLayoutImport
{
	public LayoutImport(string fileName, IData data)
		: base(fileName, data)
	{
	}

	public override async Task ProcessData(ExcelPackage package)
	{
		XDocument xDoc = XDocument.Load(fileName);
		ImportsElement imports = new ImportsElement(xDoc.Root, data);
		imports.SetParameters(parameters);
		await imports.GetData(package, null);
	}
}
