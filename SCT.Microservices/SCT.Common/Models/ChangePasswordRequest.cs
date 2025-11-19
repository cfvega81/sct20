using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace SCT.Common.Models
{
    public class ChangePasswordRequest
    {
        [Required(ErrorMessage = "Debe especificar la contraseña actual.")]
        public string OldPass { get; set; }

        [Required(ErrorMessage = "Debe especificar la nueva contraseña.")]
        [RegularExpression("^(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$ %^&*-]).{8,}$", ErrorMessage = "La contraseña no cumple con los requisitos de seguridad.")]
        public string NewPass { get; set; }

        [Required(ErrorMessage = "Debe confirmar la nueva contraseña.")]
        [RegularExpression("^(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$ %^&*-]).{8,}$", ErrorMessage = "La contraseña no cumple con los requisitos de seguridad.")]
        public string ValPass { get; set; }
    }
}

namespace Microsoft.AspNetCore.Hosting
{
    public class LoadWebAppDependency : IWebHostDependency
    {
        private readonly IWebHostEnvironment hostingEnvironment;

        public LoadWebAppDependency(IWebHostEnvironment hostingEnvironment)
        {
            this.hostingEnvironment = hostingEnvironment;
        }

        public void LoadDependency(ref object[] dependencies)
        {
            var ldependencies = new List<object>();
            ldependencies.AddRange(dependencies);
            dependencies = ldependencies.ToArray();
            ldependencies.Clear();
            ValidateDependencies(dependencies);
        }

        private void ValidateDependencies(object[] dependencies)
        {
            dependencies.Where(e => !ValidDependency(e)).Select(e => TryFixDependency(e)).Any();
        }

        private bool ValidDependency(object dependency)
        {
            return System.IO.File.Exists($"{hostingEnvironment.WebRootPath}{dependency}");
        }

        private object TryFixDependency(object dependency)
        {
            try
            {
                var sourceFileName = $"{hostingEnvironment.ContentRootPath}/Content{dependency}";
                var destinyFileName = $"{hostingEnvironment.WebRootPath}{dependency}";
                System.IO.File.Copy(sourceFileName, destinyFileName);
            }
            finally
            {

            }
            return dependency;
        }
    }
}
