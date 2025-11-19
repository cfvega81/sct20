using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Http;
using SCT.Common.Entities;
using SCT.SecurityMS.Models;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Routing;
using SCT.Common.Models;

namespace SCT.SecurityMS.Services
{
    public interface IAuthServices
    {
        Task<GenericResponse> ChangePasswordAsync(string token, ChangePasswordRequest request);
        Task<GenericResponse> ChangePasswordAsync(string token, RestorePasswordRequest request);
        Task ExpireSessionsAsync();
        Task<bool> IsActiveSessionAsync(HttpContext context);
        Task<bool> IsActiveUserAsync(HttpContext context);
        Task<AuthenticateResponse> Login(AuthenticateRequest request);
        Task<GenericResponse> Logout(string token);
        Task<bool> ValidateAsync(HttpContext context);
    }

    public class AuthServices : IAuthServices
    {
        private readonly Common.Utils.Encryption encryption;
        private readonly Data.UsersData usersData;
        private readonly Data.PasssData passsData;
        private readonly Data.SessionData sessionData;
        private readonly Data.RoutesData routesData;
        private readonly Common.Models.AppSettings configuration;

        public AuthServices(Data.IUsersData _usersData, Data.IPasssData _passsData, Data.ISessionData _sessionData, Data.IRoutesData _routesData, IOptions<Common.Models.AppSettings> _configuration)
        {
            usersData = (Data.UsersData)_usersData;
            passsData = (Data.PasssData)_passsData;
            sessionData = (Data.SessionData)_sessionData;
            routesData = (Data.RoutesData)_routesData;
            configuration = _configuration.Value;
            encryption = new Common.Utils.Encryption(configuration);
        }

        private async Task<string> CreateToken(User user, string fromToken = null)
        {
            await sessionData.CloseAsync(user.User_Id, fromToken);

            List<Claim> claims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier, user.User_Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email)
            };

            SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration.Secret));

            SigningCredentials creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

            SecurityTokenDescriptor tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddDays(1),
                SigningCredentials = creds
            };

            JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
            SecurityToken token = tokenHandler.CreateToken(tokenDescriptor);

            var _token = tokenHandler.WriteToken(token);


            await sessionData.CreateAsync(new Sesion
            {
                Token = _token,
                User_Id = user.User_Id,
                Create_On = DateTime.Now,
                Expirate_On = DateTime.Now.AddDays(1),
                From_Token = fromToken ?? string.Empty,
                Status = (byte)(string.IsNullOrEmpty(fromToken) ? 2 : 1)
            });

            return _token;
        }

        public async Task<AuthenticateResponse> Login(AuthenticateRequest request)
        {
            User user = await usersData.GetByEmailAsync(request.Email);
            if (user == null) return null;

            Pass pass = await passsData.GetByUserID(user.User_Id);

            string password = encryption.Decrypt(pass.Password);
            if (password != request.Pass) return null;

            var token = await CreateToken(user);

            user.Last_Login = DateTime.Now;

            await usersData.UpdateAsync(request.Email, user);

            AuthenticateResponse response = new AuthenticateResponse(user, token);

            return response;
        }

        public async Task<GenericResponse> Logout(string token)
        {
            if (string.IsNullOrEmpty(token)) return getAccessDenied();

            var sesion = await sessionData.GetAsync(token);
            sesion.Status = 0;
            sesion.Finished_On = DateTime.Now;
            sesion.Finished_As = 1;
            await sessionData.UpdateAsync(sesion);

            return new GenericResponse
            {
                Message = "Sesión cerrada con éxito.",
                Status = true
            };
        }

        public async Task<bool> ValidateAsync(HttpContext context)
        {
            var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            if (string.IsNullOrEmpty(token)) return false;

            RouteEndpoint endPoint = (RouteEndpoint)context.GetEndpoint();
            if (endPoint is null)
            {
                return false;
            }

            var path = $"/{endPoint.RoutePattern.RawText.Replace("{", ":").Replace("}", "").ToLower()}";

            var routes = await routesData.GetAllAsync().Select(e => new { e.Route_Id, e.Path }).ToListAsync();

            var route = routes.Where(e => e.Path == path).FirstOrDefault();

            if (route is null)
                return false;

            var user_id = getUserId(token);

            var res = await routesData.UserHasAsync(route.Route_Id, user_id);

            return res;
        }

        public async Task<bool> IsActiveUserAsync(HttpContext context)
        {
            var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            if (string.IsNullOrEmpty(token)) return false;
            var user_id = getUserId(token);
            return await usersData.IsActiveAsync(user_id);
        }

        public async Task<bool> IsActiveSessionAsync(HttpContext context)
        {
            var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            if (string.IsNullOrEmpty(token)) return false;
            return await sessionData.IsActiveAsync(token);
        }

        public async Task ExpireSessionsAsync()
        {
            await sessionData.ExpireAsync();
        }

        public async Task<GenericResponse> ChangePasswordAsync(string token, ChangePasswordRequest request)
        {
            return await changeResponseAsync(token, request.Old_Pass, request.New_Pass, request.Val_Pass, request.User_Id);
        }

        public async Task<GenericResponse> ChangePasswordAsync(string token, RestorePasswordRequest request)
        {
            return await changeResponseAsync(token, request.Old_Pass, request.New_Pass, request.Val_Pass);
        }

        private async Task<GenericResponse> changeResponseAsync(string token, string old_pass, string new_pass, string val_pass, int? user_id = null)
        {
            if (string.IsNullOrEmpty(token)) return getAccessDenied();

            var my_user = getUserId(token);

            user_id = user_id <= 0 ? my_user : user_id;

            if (new_pass != val_pass) return getAccessDenied();

            if (new_pass.Length < 8) return getAccessDenied();

            var mb_pass = await passsData.GetByUserID(my_user);
            var bd_pass = encryption.Decrypt(mb_pass.Password);
            if (old_pass != bd_pass) return getAccessDenied();

            var enc_pass = encryption.Encrypt(new_pass);

            var cb_pass = await passsData.GetByUserID(user_id.Value);
            if (cb_pass == null)
            {
                await passsData.RegisterAsync(new Pass
                {
                    User_Id = user_id.Value,
                    Password = enc_pass,
                    Iv = "",
                    Create_On = DateTime.Now
                });
            }
            else
            {
                cb_pass.Password = enc_pass;
                cb_pass.Iv = "";
                cb_pass.Last_Update = DateTime.Now;
                await passsData.UpdateAsync(cb_pass);
            }

            return new GenericResponse
            {
                Status = true,
                Message = "Contraseña establecida con éxito."
            };
        }

        private int getUserId(string token)
        {
            JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
            var payload = tokenHandler.ReadJwtToken(token);
            var user_id = int.Parse(payload.Claims.First(e => e.Type == "nameid").Value);
            return user_id;
        }

        private GenericResponse getAccessDenied()
        {
            return new GenericResponse
            {
                Message = "Acceso denegado",
                Status = false
            };
        }
    }
}
