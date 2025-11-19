using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Settings;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.MS.Controllers
{
    [EnableCors(Common.Constants.POLICY)]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class FEController : ControllerBase
    {
        private readonly IFELogic fe;
        private readonly IWebHostEnvironment environment;
        private readonly IAuthServices authServices;

        public FEController(IFELogic fe, IAuthServices authServices, IWebHostEnvironment environment)
        {
            this.fe = fe;
            this.environment = environment;
            this.authServices = authServices;
        }

        [HttpPost("load/general-catalogs/{ver}")]
        [Consumes("multipart/form-data")]
        [DisableRequestSizeLimit]
        public async Task<IActionResult> LoadGeneralCatalogsAsync(string ver, [FromForm] IFormFile file)
        {
            GenericResponse<string> response = new GenericResponse<string>();
            try
            {
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                var res = await fe.LoadGeneralCatalogs(file, ver, token, environment.WebRootPath);
                response = new GenericResponse<string>
                {
                    Data = file.FileName,
                    Message = "Archivo cargado satisfactoriamente",
                    Status = res
                };
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return Ok(response);
        }

        [HttpPost("load/product-catalogs/{ver}")]
        [Consumes("multipart/form-data")]
        [DisableRequestSizeLimit]
        public async Task<IActionResult> LoadProductCatalogsAsync(string ver, [FromForm] IFormFile file)
        {
            GenericResponse<string> response = new GenericResponse<string>();
            try
            {
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                var res = await fe.LoadProductsCatalog(file, ver, token, environment.WebRootPath);
                response = new GenericResponse<string>
                {
                    Data = file.FileName,
                    Message = "Archivo cargado satisfactoriamente",
                    Status = res
                };
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return Ok(response);
        }

        [HttpPost("load/porte-catalogs/{ver}")]
        [Consumes("multipart/form-data")]
        [DisableRequestSizeLimit]
        public async Task<IActionResult> LoadPorteCatalogsAsync(string ver, [FromForm] IFormFile file)
        {
            GenericResponse<string> response = new GenericResponse<string>();
            try
            {
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                var res = await fe.LoadPorteCatalogs(file, ver, token, environment.WebRootPath);
                response = new GenericResponse<string>
                {
                    Data = file.FileName,
                    Message = "Archivo cargado satisfactoriamente",
                    Status = res
                };
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return Ok(response);
        }

        [HttpPost("load/porte-product-catalogs/{ver}")]
        [Consumes("multipart/form-data")]
        [DisableRequestSizeLimit]
        public async Task<IActionResult> LoadPorteProductCatalogsAsync(string ver, [FromForm] IFormFile file)
        {
            GenericResponse<string> response = new GenericResponse<string>();
            try
            {
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                var res = await fe.LoadPorteProductsCatalog(file, ver, token, environment.WebRootPath);
                response = new GenericResponse<string>
                {
                    Data = file.FileName,
                    Message = "Archivo cargado satisfactoriamente",
                    Status = res
                };
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return Ok(response);
        }

        [HttpPost("paginated/{type}/{ver}/{stype}")]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IActionResult> GetPaginatedAsync(string type, string ver, string stype, [FromForm] PaginatedRequest request)
        {
            var res = await fe.GetPaginatedAsync<FECatalog>(type, ver, stype, request);
            return Ok(res);
        }

        [HttpPost("{type}/{ver}/{stype}/{code}")]
        public async Task<IActionResult> Get(string type, string ver, string stype, string code) 
        {
            var res = await fe.GetAsync(type, ver, stype, code);
            return Ok(res);
        }

        [HttpPost("{type}/{ver}/{stype}")]
        public async Task<IActionResult> GetAll(string type, string ver, string stype)
        {
            var res = await fe.GetAllAsync(type, ver, stype, null, null);
            return Ok(res);
        }

        [HttpPost("{type}/{ver}/{stype}/{prop}/{code}")]
        public async Task<IActionResult> GetAllFiltered(string type, string ver, string stype, string prop, string code)
        {
            var res = await fe.GetAllAsync(type, ver, stype, prop, code);
            return Ok(res);
        }

        [HttpPost("load/file/cer")]
        [Consumes("multipart/form-data")]
        [DisableRequestSizeLimit]
        public async Task<IActionResult> LoadFileCer([FromForm] IFormFile file)
        {
            GenericResponse<string> response = new GenericResponse<string>();
            try
            {
                string mensaje = "Se autoriza la carga del certificado público.";
                var resAuth = await authServices.ValidateAuthorizeAsync(HttpContext, mensaje);
                if (!resAuth.Status)
                    return Ok(resAuth);
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                var res = await fe.LoadFileCer(file, token, resAuth.Data, environment.WebRootPath);
                response = new GenericResponse<string>
                {
                    Data = file.FileName,
                    Message = "Archivo cargado satisfactoriamente",
                    Status = res
                };
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return Ok(response);
        }

        [HttpPost("load/file/key")]
        [Consumes("multipart/form-data")]
        [DisableRequestSizeLimit]
        public async Task<IActionResult> LoadFileKey([FromForm] IFormFile file)
        {
            GenericResponse<string> response = new GenericResponse<string>();
            try
            {
                string mensaje = "Se autoriza la carga de la llave privada.";
                var resAuth = await authServices.ValidateAuthorizeAsync(HttpContext, mensaje);
                if (!resAuth.Status)
                    return Ok(resAuth);
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                var res = await fe.LoadFileKey(file, token, resAuth.Data, environment.WebRootPath);
                response = new GenericResponse<string>
                {
                    Data = file.FileName,
                    Message = "Archivo cargado satisfactoriamente",
                    Status = res
                };
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return Ok(response);
        }

        [HttpPost("load/file/pfx")]
        [Consumes("multipart/form-data")]
        [DisableRequestSizeLimit]
        public async Task<IActionResult> LoadFilePfx([FromForm] IFormFile file)
        {
            GenericResponse<string> response = new GenericResponse<string>();
            try
            {
                string mensaje = "Se autoriza la carga del certificado de intercambio.";
                var resAuth = await authServices.ValidateAuthorizeAsync(HttpContext, mensaje);
                if (!resAuth.Status)
                    return Ok(resAuth);
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                var res = await fe.LoadFilePfx(file, token, resAuth.Data, environment.WebRootPath);
                response = new GenericResponse<string>
                {
                    Data = file.FileName,
                    Message = "Archivo cargado satisfactoriamente",
                    Status = res
                };
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return Ok(response);
        }

        [HttpPost("change/password/key")]
        public async Task<IActionResult> ChangeKeyPassword([FromBody] SetPasswordRequest request)
        {
            GenericResponse response = new GenericResponse();
            try
            {
                string mensaje = "Se autoriza el cambio de la contraseña de la llave privada.";
                var resAuth = await authServices.ValidateAuthorizeAsync(HttpContext, mensaje);
                if (!resAuth.Status)
                    return Ok(resAuth);
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                response = await fe.ChangeKeyPassword(request, token, resAuth.Data, environment.WebRootPath);
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return Ok(response);
        }

        [HttpPost("guardar/config/comprobante")]
        public async Task<IActionResult> GuardarConfigComprobante([FromBody] ConfiguracionComprobanteModel model)
        {
            GenericResponse response = new GenericResponse();
            try
            {
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                var res = await fe.GuardarConfigComprobanteAsync(model, token, environment.WebRootPath);
                response = res;
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return Ok(response);
        }

        [HttpPost("obtener/config/comprobante/{name}")]
        public async Task<IActionResult> ObtenerConfigComprobante(string name)
        {
            GenericResponse<Setting> response = new GenericResponse<Setting>();
            try
            {
                response = (GenericResponse<Setting>)await fe.ObtenerConfigComprobante(name);
                if (response.Data == null)
                {
                    return Ok(new GenericResponse<ConfiguracionComprobanteModel> { Data = new ConfiguracionComprobanteModel(), Message = "ok", Status = true });
                }
                var setting = System.Text.Json.JsonSerializer.Deserialize<ConfiguracionComprobanteModel>(response.Data.Data.RootElement.GetRawText());
                return Ok(new GenericResponse<ConfiguracionComprobanteModel> { Data = setting, Message = "ok", Status = true });
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return Ok(response);
        }

        [HttpPost("obtener/config/fe")]
        public async Task<IActionResult> ObtenerConfigFE()
        {
            GenericResponse<Setting> response = new GenericResponse<Setting>();
            try
            {
                response = (GenericResponse<Setting>)await fe.ObtenerConfigFE();
                if (response.Data == null)
                {
                    return Ok(new GenericResponse<KeyPassFEModel> { Data = new KeyPassFEModel(), Message = "ok", Status = true });
                }
                var setting = System.Text.Json.JsonSerializer.Deserialize<KeyPassFEModel>(response.Data.Data.RootElement.GetRawText());
                return Ok(new GenericResponse<KeyPassFEModel> { Data = setting, Message = "ok", Status = true });
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return Ok(response);
        }

        [HttpPost("guardar/config/fe")]
        public async Task<IActionResult> GuardarConfigFE([FromBody] KeyPassFEModel model)
        {
            GenericResponse response = new GenericResponse();
            try
            {
                string mensaje = "Se autoriza el guardado de la configuración de PAC's.";
                var resAuth = await authServices.ValidateAuthorizeAsync(HttpContext, mensaje);
                if (!resAuth.Status)
                    return Ok(resAuth);
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                var res = await fe.GuardarConfigFEAsync(model, token, resAuth.Data, environment.WebRootPath);
                response = res;
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return Ok(response);
        }
    }
}
