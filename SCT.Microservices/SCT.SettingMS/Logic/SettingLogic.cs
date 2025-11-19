using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.SettingMS.Logic
{
    public interface ISettingLogic
    {
        Task<GenericResponse> GetAsync(string name);
    }

    public class SettingLogic : ISettingLogic
    {
        private readonly SettingData settingData;
        public SettingLogic(ISettingData settingData)
        {
            this.settingData = (SettingData)settingData;
        }

        public async Task<GenericResponse> GetAsync(string name)
        {
            Setting res = await settingData.GetAsync(name);

            if (res == null)
            {
                return new GenericResponse()
                {
                    Status = false,
                    Message = "Configuración no encontrada."
                };
            }

            return new GenericResponse<Setting>
            {
                Data = res,
                Message = "Configuración encontrada.",
                Status = true
            };
        }

        public async Task<GenericResponse> UpdateAsync(string name, dynamic data)
        {
            await settingData.UpdateAsync(name, data);
            return new GenericResponse
            {
                Message = "Configuración actualizada.",
                Status = true
            };
        }
    }
}
