using SCT.Common.Contracts;
using SCT.Common.Models;
using System.Collections.Generic;
using System.Linq;

namespace SCT.Common.Collections
{
    public class Municipios :  List<CodeNameItem>
    {
        private readonly ISCTData data;
        public Municipios(ISCTData data)
        {
            this.data = data;
        }

        public CodeNameItem this[string code, string version]
        {
            get
            {
                var q = this.Where(e => e.Code == code);
                if (!q.Any())
                {
                    var result = data.ObtenerCatalogoFE("code", "city", "cfdi", "cop", version)
                        .Where(e => e.Code == code)
                        .FirstOrDefault();
                    if (result == null)
                    {
                        return null;
                    }
                    this.Add(result);
                }
                return q.FirstOrDefault();
            }
        }
    }
}
