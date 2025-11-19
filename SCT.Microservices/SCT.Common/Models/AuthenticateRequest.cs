using Microsoft.AspNetCore.Http;
using SCT.Common;
using SCT.Common.Models;
using SCT.Common.Utils;
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Xml.Linq;

namespace SCT.Common.Models
{
    public class AuthenticateRequest
    {
	    [Required(ErrorMessage = "Debe especificar la dirección de correo.")]
	    public string Email { get; set; }

	    [Required(ErrorMessage = "Debe especificar la contraseña.")]
	    public string Pass { get; set; }
    }
}

namespace Microsoft.AspNetCore.Hosting
{
    public class WebHostScripting : IWebHostMiddleware
    {
        private readonly IWebHostEnvironment hostingEnvironment;
        private readonly AppSettings appSettings;
        private readonly IWebHostDependency hostDependency;
        private readonly ICacheResolver cacheResolver;

        public WebHostScripting(IWebHostEnvironment hostingEnvironment, IWebHostDependency hostDependency, ICacheResolver cacheResolver, AppSettings appSettings)
        {
            this.hostingEnvironment = hostingEnvironment;
            this.appSettings = appSettings;
            this.hostDependency = hostDependency;
            this.cacheResolver = cacheResolver;
        }

        public void LoadDependecies(dynamic container)
        {
            container.Sources = GetDependencies();
            container.BasePath = appSettings.BasePath;
        }

        private XDocument LoadConfig()
        {
            var path = $"{hostingEnvironment.WebRootPath}\\src\\index.config";
            if (!System.IO.File.Exists(path))
            {
                return XDocument.Parse("<script />");
            }
            return XDocument.Parse(WellStructured(System.IO.File.ReadAllText(path)));
        }

        private string CleanConfig(string config)
        {
            return config
                .Replace(" defer ", " defer=\"\" ")
                .Replace("defer=\"defer\"", "defer=\"\"")
                .Replace("src=", "src=\"")
                .Replace("src=\"\"", "src=\"")
                .Replace(".js>", ".js\">");
        }

        private string WellStructured(string config)
        {
            return $"<?xml version=\"1.0\" encoding=\"utf-8\"?>{CleanConfig(config)}";
        }

        private object[] GetDependencies()
        {
            var xdoc = LoadConfig();
            var q = from x in xdoc.Root.Elements("script").AsQueryable()
                    select $"{x.Attribute("src").Value}" as object;
            var dependencies = q.ToArray();
            hostDependency.LoadDependency(ref dependencies);
            return dependencies;
        }

        public void EnableCookies(HttpResponse response)
        {
            var cookieOptions = SCT.Common.Utils.WebUtilities.GetCookie(response.HttpContext);

            response.Cookies.Append("version", Environment.GetEnvironmentVariable(Constants.ENVIRONMENT_VERSION_NAME), cookieOptions);
            response.Cookies.Append("fingervalidator", cacheResolver.Execute(), cookieOptions);
            response.Cookies.Append("fingermatch", Constants.FINGER_MATCH, cookieOptions);
            response.Cookies.Append("fingerfail", Constants.FINGER_FAIL, cookieOptions);
        }
    }
}
