using SCT.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SCT.Utility.Pass.Services
{
    internal class AuthServices
    {
        private readonly Models.Environment environment;
        private readonly string urlBase;

        public AuthServices(Models.Environment environment)
        {
            this.environment = environment;
            this.urlBase = environment.UrlTemplate
                .Replace("{port}", $"{environment.Apis.Auth.Port}")
                .Replace("{base}", $"{environment.Apis.Auth.Base}")
                ;
        }

        public async Task<GenericResponse<AuthenticateResponse>> Login(Common.Models.AuthenticateRequest request)
        {
            try
            {
                System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
                client.BaseAddress = new Uri(urlBase);
                var response = await client.PostAsync(environment.Apis.Auth.Login, JsonContent.Create(request));
                var jsonDoc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                return jsonDoc?.Deserialize<GenericResponse<AuthenticateResponse>>();
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
