using Microsoft.EntityFrameworkCore;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using System.Collections.Generic;
using System.Linq;

namespace SCT.Common.Collections
{
    public class ProductosServicios : List<CodeNameItem>
    {
        private readonly ISCTData data;
        public ProductosServicios(ISCTData data)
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
                    var result = data.ObtenerCatalogoFE("code", "name", "cfdi", "pro", version)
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
