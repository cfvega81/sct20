using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Mappings;
using SCT.Common.Models;
using SCT.MS.Filters;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace SCT.MS.Controllers
{
    [EnableCors(Common.Constants.POLICY)]
    [ApiController]
    [Route("api/v1/[controller]")]
    public class SocioController : ControllerBase
    {
        private readonly ILogger<SocioController> logger;
        private readonly ISocioLogic logic;
        private readonly IAuthServices authServices;
        private readonly IPermisoLogic permisoLogic;
        private readonly ICamionLogic camionLogic;
        private readonly IWebHostEnvironment environment;

        public SocioController(ILogger<SocioController> logger, ISocioLogic logic, IAuthServices authServices, IPermisoLogic permisoLogic, ICamionLogic camionLogic, IWebHostEnvironment environment)
        {
            this.logger = logger;
            this.logic = logic;
            this.authServices = authServices;
            this.permisoLogic = permisoLogic;
            this.camionLogic = camionLogic;
            this.environment = environment;
        }

        [HttpPost("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var res = await logic.GetAsync(id);
            return Ok(res);
        }

        [HttpPost("paginated")]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IActionResult> GetPaginatedAsync([FromForm] PaginatedRequest request)
        {
            var res = await logic.GetPaginatedAsync(request);
            return Ok(res);
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterAsync([FromBody] RegistraSocioModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var res = await logic.RegisterAsync(model.Map(), token);
            return Ok(res);
        }

        [HttpPost("update")]
        public async Task<IActionResult> UpdateAsync([FromBody] ActualizaSocioModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var res = await logic.UpdateAsync(model.Map(), token);
            return Ok(res);
        }

        [HttpPost("suspend")]
        public async Task<IActionResult> SuspendAsync([FromBody] int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var res = await logic.SuspendAsync(id, token);
            return Ok(res);
        }

        [HttpPost("activate")]
        public async Task<IActionResult> ActivateAsync([FromBody] int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var res = await logic.ActivateAsync(id, token);
            return Ok(res);
        }

        [HttpPost("")]
        public async Task<IActionResult> GetAll()
        {
            Func<GenericResponse<IEnumerable<Socio>>> fn = () => logic.GetAll();
            var res = await Task.Run(fn);
            return Ok(res);
        }

        [HttpPost("{id}/concessions")]
        public async Task<IActionResult> GetConsessions(int id)
        {
            var res = await permisoLogic.GetAssigned(id);
            return Ok(res);
        }

        [HttpPost("{id}/trucks")]
        public async Task<IActionResult> GetTrucks(int id)
        {
            try
            {
                var res = await camionLogic.GetAssigned(id);
                
                return Ok(res);
            }
            catch (Exception ex)
            {
                return Ok(new GenericResponse
                {
                    Status = false,
                    Message = ex.Message
                });
            }
        }

        [HttpPost("{id}/concessions/save")]
        [ValidateRequestAuthorize]
        public async Task<IActionResult> SaveConcessions(int id, [FromBody] SaveConcessionsRequest request)
        {
            try
            {
                var auth = authServices.GetValidateRequestAuthorize(HttpContext);
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                var res = await permisoLogic.SaveAsync(id, request.Permisos, token, auth);
                return Ok(res);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al guardar movimientos de permisos.");
                return Ok(ex.ToResponse());
            }
        }

        [HttpPost("{id}/trucks/save")]
        public async Task<IActionResult> SaveTrucks(int id, [FromBody] SaveTrucksRequest request)
        {
            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var res = await camionLogic.SaveAsync(id, request.Camiones, token);
            return Ok(res);
        }

        [EnableCors(Common.Constants.DOWNLOADPOLICY)]
        [HttpGet("{id}/document/letter")]
        public async Task<IActionResult> GetDocumentLetter(int id)
        {
            var buffer = await logic.Letter(id, environment.WebRootPath);
            var fileContent = new FileContentResult(buffer, "application/pdf");
            fileContent.FileDownloadName = $"Carta_Coordinado_{id}_{DateTime.Now.ToString("yyyyMMddHHmmss")}.pdf";
            return fileContent;
        }

        [HttpPost("{id}/document/letter/load")]
        [Consumes("multipart/form-data")]
        [DisableRequestSizeLimit]
        public async Task<IActionResult> LoadLetterAsync(int id, [FromForm] IFormFile file)
        {
            GenericResponse response = new GenericResponse();
            try
            {
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                await logic.LoadLetter(id, file, token, environment.WebRootPath);
                response = new GenericResponse
                {
                    Message = "Archivo cargado satisfactoriamente",
                    Status = true
                };
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return Ok(response);
        }

        [HttpPost("{id}/tasks")]
        public async Task<IActionResult> GetTasksAsync(int id)
        {
            GenericResponse response = new GenericResponse();
            try
            {
                var data = await logic.GetTasks(id);
                response = new GenericResponse<SocioTarea[]>
                {
                    Data = data,
                    Message = "Tareas obtenidas",
                    Status = true
                };
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return Ok(response);
        }

        [HttpPost("selection")]
        public async Task<IActionResult> GetSelectionAsync([FromBody] int[] ids)
        {
            var res = await logic.GetManyAsync(ids);
            return Ok(res);
        }

        [HttpPost("load")]
        [Consumes("multipart/form-data")]
        [DisableRequestSizeLimit]
        public async Task<IActionResult> LoadAsync([FromForm] IFormFile file)
        {
            GenericResponse response = new GenericResponse();
            try
            {
                var mensaje = $"Se realizó la carga de los socios";
                var resAuth = await authServices.ValidateAuthorizeAsync(HttpContext, mensaje);
                if (!resAuth.Status)
                    return Ok(resAuth);
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                response = await logic.LoadPartners(file, token, resAuth.Data.Item1, environment.WebRootPath);
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
             return Ok(response);
        }

        [HttpPost("update/{id}/rfc")]
        public async Task<IActionResult> ChangeRfcAsync(int id, [FromBody] CambiarRFCModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var resAuth = await authServices.ValidateRequestAuthorizeAsync(HttpContext);
            if (!resAuth.Status)
                return Ok(resAuth);

            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var res = await logic.ChangeRfcAsync(id, model, token, resAuth.Data);
            return Ok(res);
        }

        [HttpPost("find")]
        public async Task<IActionResult> FindAsync(FindSocioModel request)
        {
            GenericResponse response = null;
            try
            {
                if (!ModelState.IsValid)
                    return null;
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                response = await logic.FindAsync(request);
            }
            catch (System.Exception ex)
            {
                response = new GenericResponse();
                response.Status = false;
                response.Message = ex.Message;
            }
            return Ok(response);
        }

        [HttpPost("rfc/download/all")]
        public async Task<IActionResult> GetRFCsAsync()
        {
            GenericResponse response = null;
            try
            {
                var buffer = await logic.GetRFCsAsync(environment.WebRootPath);
                var fileContent = new FileContentResult(buffer, "text/plain");
                fileContent.FileDownloadName = $"RFCs_{DateTime.Now.ToString("yyyyMMddHHmmss")}.txt";
                return fileContent;
            }
            catch (Exception ex)
            {
                response = new GenericResponse();
                response.Status = false;
                response.Message = ex.Message;
            }
            return Ok(response);
        }
    }
}
