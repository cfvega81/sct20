using Google.Apis.Auth.OAuth2;
using Google.Apis.Gmail.v1;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Settings;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SCT.Logic.Utils
{
    public class Cartero
    {
        private readonly AppSettings appSettings;
        private readonly ISCTData data;
        public Cartero(AppSettings appSettings, ISCTData data)
        {
            this.appSettings = appSettings;
            this.data = data;
        }
        
        async Task<EmailConfigModel> GetEmailConfigModelAsync()
        {
            Setting setting = await data.ObtenerConfiguracionAsync(Constants.Settings.EMAIL);
            return JsonSerializer.Deserialize<EmailConfigModel>(setting.Data.RootElement.GetRawText()) ?? new EmailConfigModel();
        }

        public async Task EnviarCorreo()
        {
            try
            {
                //UserCredential userCredential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
                    
            }
            catch (System.Exception)
            {

                throw;
            }

        }

    }
}
