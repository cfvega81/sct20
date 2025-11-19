using Microsoft.Extensions.Configuration;
using SCT.MigrarCuotas.BO;
using SCT.MigrarCuotas.DA;
using SCT.MigrarCuotas.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SCT.MigrarCuotas
{
    internal class MigrarCuotasService
    {
        private readonly FaseUnoBO funobo;
        public MigrarCuotasService(FaseUnoBO _funobo) => (funobo) = (_funobo);

        public async Task Execute()
        {
            await funobo.Execute();
        }
    }
}
