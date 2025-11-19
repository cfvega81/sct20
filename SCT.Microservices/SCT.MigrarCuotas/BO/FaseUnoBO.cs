using SCT.MigrarCuotas.DA;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SCT.MigrarCuotas.BO
{
    internal class FaseUnoBO
    {
        private readonly ObtenerCajasDA obtenerCajaDA;
        private readonly AgregarCajasDA agregarCajaDA;
        public FaseUnoBO(ObtenerCajasDA _obtenerCajaDA, AgregarCajasDA _agregarCajaDA) 
            => (obtenerCajaDA, agregarCajaDA) = (_obtenerCajaDA, _agregarCajaDA);

        public async Task Execute()
        {
            await foreach(var caja in obtenerCajaDA.Execute())
            {
                await agregarCajaDA.Execute(caja);
            }
        }
    }
}
