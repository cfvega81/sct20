using Microsoft.AspNetCore.Hosting;
using System.Text.Json;
using System;
using SCT.Common;

namespace SCT.Common.Models
{
    public class AuthorizeResponse : GenericResponse
    {
        public string Token { get; set; }
    }
}

namespace Microsoft.AspNetCore.Hosting
{
    public class CacheResolver : ICacheResolver
    {
        public string Execute()
        {
            return Encoding();
        }

        private string Encoding()
        {
            return CreateCache().GetBytes().ToBase64();
        }

        private string CreateCache()
        {
            return string.Format(GetTemplateCache(), GetTimeStamp());
        }

        private string GetTimeStamp()
        {
            return JsonSerializer.Serialize(DateTime.Now);
        }

        private string GetTemplateCache()
        {
            return Constants.TMP.FromBase64().GetString();
        }
    }
}
