using SCT.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SCT.DashboardMS.Models;

namespace SCT.DashboardMS.Logic
{
    public interface IDashLogic
    {
        Task<GenericResponse<BillingModel>> GetBillingAsync();
        Task<GenericResponse<decimal>> GetQuotaBillingAsync(int anio, int mes);
        Task<GenericResponse<decimal>> GetTravelBillingAsync(int anio, int mes);
    }

    public class DashLogic : IDashLogic
    {
        Random random;
        public DashLogic()
        {
            random = new Random((int)DateTime.Now.Ticks);
        }

        public Task<GenericResponse<BillingModel>> GetBillingAsync()
        {
            var datas = new List<decimal>();

            for (int i = 0; i < 12; i++)
            {
                datas.Add((decimal)random.NextDouble() * 1000);
            }

            var model = new BillingModel
            {
                Labels = new List<string> { "Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic" },
                Datasets = new List<BillingDatasetModel>
                {
                    new BillingDatasetModel {
                     Label = "Facturación",
                     Data = datas
                    }
                }
            };

            return Task.Run(() => new GenericResponse<BillingModel>
            {
                Status = true,
                Message = "",
                Data = model
            });
        }

        public Task<GenericResponse<decimal>> GetQuotaBillingAsync(int anio, int mes)
        {
            return Task.Run(() => new GenericResponse<decimal>
            {
                Status = true,
                Message = "",
                Data = (decimal)random.NextDouble() * 100
            });
        }

        public Task<GenericResponse<decimal>> GetTravelBillingAsync(int anio, int mes)
        {
            return Task.Run(() => new GenericResponse<decimal>
            {
                Status = true,
                Message = "",
                Data = (decimal)random.NextDouble() * 200
            });
        }
    }
}
