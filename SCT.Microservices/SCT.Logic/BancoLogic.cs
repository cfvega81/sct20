using Microsoft.Extensions.Logging;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Pagination;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace SCT.Logic
{
    public class BancoLogic : IBancoLogic
    {
        ILogger<BancoLogic> logger;
        ISCTData data;

        public BancoLogic(ILogger<BancoLogic> logger, ISCTData data)
        {
            this.logger = logger;
            this.data = data;
        }

        public async Task<GenericResponse> ActivateAsync(int id, string token)
        {
            Banco saved = await data.ObtenerBancoAsync(id);
            saved.Estatus = Estatus.Activa;
            saved.LastTokenUpdate = token;
            saved.SuspendedOn = null;
            await data.ActualizarBancoAsync(saved);
            return new GenericResponse
            {
                Status = true,
                Message = "Banco activado con éxito."
            };
        }

        public GenericResponse<IEnumerable<Banco>> GetAll()
        {
            return new GenericResponse<IEnumerable<Banco>>
            {
                Data = data.ObtenerBancos(),
                Message = "Bancos obtenidos.",
                Status = true
            };
        }

        public GenericResponse<IEnumerable<Banco>> GetFromEstatus(Estatus estatus)
        {
            return new GenericResponse<IEnumerable<Banco>>
            {
                Data = data.ObtenerBancos().Where(e=>e.Estatus == estatus),
                Message = "Bancos obtenidos.",
                Status = true
            };
        }

        public async Task<GenericResponse<Banco>> GetAsync(int id)
        {
            Banco data = await (from e in this.data.ObtenerBancos()
                                where e.BancoId == id
                                select e).FirstOrDefaultAsync();
            if (data == null)
            {
                return (GenericResponse<Banco>)new GenericResponse
                {
                    Status = false,
                    Message = "Banco no encontrado."
                };
            }
            return new GenericResponse<Banco>
            {
                Status = true,
                Message = "Banco encontrado.",
                Data = data
            };
        }

        public async Task<PaginatedResponse<BancoPaginated>> GetPaginatedAsync(PaginatedRequest request)
        {
            return await data.ObtenerBancosPaginadosAsync(request);
        }

        public async Task<GenericResponse> RegisterAsync(Banco info, string token)
        {
            info.TokenCreate = token;
            await data.GuardarBancoAsync(info);
            return new GenericResponse
            {
                Status = true,
                Message = "Banco registrado con éxito"
            };
        }

        public async Task<GenericResponse> SuspendAsync(int id, string token)
        {
            Banco saved = await data.ObtenerBancoAsync(id);
            saved.Estatus = Estatus.Inactiva;
            saved.LastTokenUpdate = token;
            saved.SuspendedOn = DateTime.Now;
            await data.ActualizarBancoAsync(saved);
            return new GenericResponse
            {
                Status = true,
                Message = "Camion suspendido con éxito."
            };
        }

        public async Task<GenericResponse> UpdateAsync(Banco info, string token)
        {
            info.LastTokenUpdate = token;
            await data.ActualizarBancoAsync(info);
            return new GenericResponse
            {
                Status = true,
                Message = "Banco actualizado con éxito."
            };
        }
    }
}
