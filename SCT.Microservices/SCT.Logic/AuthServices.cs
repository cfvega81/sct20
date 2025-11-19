using System;
using System.Linq;
using System.Security.Authentication.ExtendedProtection;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Utils;
using SCT.Logic.Utils;

namespace SCT.Logic
{
    public class AuthServices : IAuthServices
    {
        private readonly ILogger<AuthServices> logger;
        private readonly Encryption encryption;
        private readonly IUsersData usersData;
        private readonly IPasssData passsData;
        private readonly ISessionData sessionData;
        private readonly IRoutesData routesData;
        private readonly IAuthorizeData authorizeData;
        private readonly AppSettings configuration;
        private readonly AppSecureSettings secure;

        public AuthServices(ILogger<AuthServices> logger, IUsersData _usersData, IPasssData _passsData, ISessionData _sessionData, IRoutesData _routesData, IAuthorizeData _authorizeData, IOptions<AppSettings> _configuration, AppSecureSettings secure)
        {
            this.logger = logger;
            usersData = _usersData;
            passsData = _passsData;
            sessionData = _sessionData;
            routesData = _routesData;
            configuration = _configuration.Value;
            authorizeData = _authorizeData;
            this.secure = secure;
            encryption = new Encryption(configuration, secure);
        }

        public async Task<AuthenticateResponse> Login(AuthenticateRequest request)
        {
            try
            {
                if (request.Email.Trim().ToLower() == Constants.EMAIL_SERVICES)
                {
                    return null;
                }

                User user = await usersData.GetByEmailAsync(request.Email);
                if (user == null)
                {
                    return null;
                }

                Pass pass = await passsData.GetByUserID(user.UserId);
                string password = encryption.Decrypt(pass.Password);
                if (password != request.Pass)
                {
                    return null;
                }

                string token = await CreateToken(user);
                user.LastLogin = DateTime.Now;
                await usersData.UpdateAsync(request.Email, user);
                return new AuthenticateResponse(user, token);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al iniciar sesión");
                //return null;
                throw;
            }
        }

        public async Task<AuthenticateResponse> LoginService(string serviceName)
        {
            User user = await usersData.GetByEmailAsync(Constants.EMAIL_SERVICES);
            lock (user)
            {
                var createTokenTask = CreateToken(user, serviceName: serviceName, expires: DateTime.Now.AddSeconds(1));
                createTokenTask.Wait();
                string token = createTokenTask.Result;
                user.LastLogin = DateTime.Now;

                var updateTask = usersData.UpdateAsync(user.Email, user);
                updateTask.Wait();
                return new AuthenticateResponse(user, token);
            }
        }

        public async Task<AuthenticateResponse> LoginMigration()
        {
            User user = await usersData.GetByEmailAsync(Constants.EMAIL_MIGRATIONS);
            lock (user)
            {
                var createTokenTask = CreateToken(user, expires: DateTime.Now.AddMinutes(30));
                createTokenTask.Wait();
                string token = createTokenTask.Result;
                user.LastLogin = DateTime.Now;

                var updateTask = usersData.UpdateAsync(user.Email, user);
                updateTask.Wait();
                return new AuthenticateResponse(user, token);
            }
        }

        public async Task<GenericResponse> Logout(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return new GenericResponse
                {
                    Status = true,
                    Message = "No existe sesión que cerrar."
                };
            }

            Session sesion = await sessionData.GetAsync(token);
            sesion.Status = 0;
            sesion.FinishedOn = DateTime.Now;
            sesion.FinishedAs = 1;
            await sessionData.UpdateAsync(sesion);
            return new GenericResponse
            {
                Message = "Sesión cerrada con éxito.",
                Status = true
            };
        }

        public async Task<bool> ValidateAsync(HttpContext context)
        {
            string token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            if (string.IsNullOrEmpty(token))
            {
                return false;
            }

            SCT.Common.Entities.Route route = await getRouteAsync(context);
            if (route == null)
            {
                return false;
            }

            int user_id = TokenUtils.GetUserId(token);
            return await routesData.UserHasAsync(route.RouteId, user_id);
        }

        public async Task<bool> IsActiveUserAsync(HttpContext context)
        {
            string token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            if (string.IsNullOrEmpty(token))
            {
                return false;
            }
            int user_id = TokenUtils.GetUserId(token);
            return await usersData.IsActiveAsync(user_id);
        }

        public async Task<bool> IsActiveSessionAsync(HttpContext context)
        {
            string token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            if (string.IsNullOrEmpty(token))
            {
                return false;
            }
            return await sessionData.IsActiveAsync(token);
        }

        public async Task ExpireSessionsAsync()
        {
            await sessionData.ExpireAsync();
        }

        public async Task<GenericResponse> ChangePasswordAsync(string token, ChangePasswordRequest request)
        {
            return await changeResponseAsync(token, request.OldPass, request.NewPass, request.ValPass);
        }

        public async Task<GenericResponse> RestorePasswordAsync(string token, RestorePasswordRequest request)
        {
            return await restoreResponseAsync(token, request.NewPass, request.ValPass, request.Email);
        }

        public async Task<AuthorizeResponse> AuthorizeAsync(AuthorizeRequest request)
        {
            User user = await usersData.GetByEmailAsync(request.Email);
            if (user == null)
            {
                return getInvalidCredentials();
            }
            Pass pass = await passsData.GetByUserID(user.UserId);
            string password = encryption.Decrypt(pass.Password);
            if (password != request.Pass)
            {
                return getInvalidCredentials();
            }
            if (await (from e in routesData.GetAsync(user.UserId)
                       where e.Path == request.Url
                       select e).FirstOrDefaultAsync() == null)
            {
                return getUnauthorized();
            }
            DateTime expires = DateTime.UtcNow.AddSeconds(15.0);
            string token = TokenUtils.GenerateToken(user, configuration, secure, expires: expires);
            AuthorizeResponse response = new AuthorizeResponse
            {
                Token = token,
                Status = true,
                Message = "Operación authorizada"
            };
            Authorization authorization = new Authorization
            {
                AuthorizatorId = user.UserId,
                CreatedOn = DateTime.UtcNow,
                AuthorizatedOn = DateTime.UtcNow,
                ExpirateOn = expires,
                Status = AuthorizationStatus.Requested,
                AuthorizationType = AuthorizationType.OnDemand,
                Token = token
            };
            await authorizeData.RegisterAsync(authorization);
            return response;
        }

        public async Task<GenericResponse<(int, string)>> ValidateAuthorizeAsync(HttpContext context, string mensaje)
        {
            string token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            if (string.IsNullOrEmpty(token))
            {
                return getAccessDenied() as GenericResponse<(int, string)>;
            }
            string tokenAuth = context.Request.Headers["Authorization-Operation"].FirstOrDefault()?.Split(" ").Last();
            if (string.IsNullOrEmpty(tokenAuth))
            {
                return getAccessDenied() as GenericResponse<(int, string)>;
            }
            if (!TokenUtils.ValidateToken(tokenAuth, secure))
            {
                return getAccessDenied() as GenericResponse<(int, string)>;
            }
            Authorization authorization = await authorizeData.GetAsync(tokenAuth);
            if (authorization == null)
            {
                return getAccessDenied() as GenericResponse<(int, string)>;
            }
            SCT.Common.Entities.Route route = await getRouteAsync(context);
            if (route == null)
            {
                return getAccessDenied() as GenericResponse<(int, string)>;
            }
            authorization.UsedOn = DateTime.Now;
            authorization.RouteId = route.RouteId;
            authorization.Status = AuthorizationStatus.Used;
            authorization.UserToken = token;
            authorization.Message = mensaje;
            await authorizeData.UpdateAsync(authorization);
            return new GenericResponse<(int, string)>
            {
                Data = (authorization.AuthorizationId, tokenAuth),
                Message = "Authorización validada",
                Status = true
            };
        }

        /// <summary>
        /// Genera una solicitud de autorizacion de movimiento PostAutorizacion.
        /// </summary>
        /// <param name="request">Request con la información a registrar de la autorización</param>
        /// <param name="token">Token del usuario que hace la solicitud</param>
        /// <returns></returns>
        public async Task<GenericResponse> RequestAuthorizeAsync(RequestAuthorizeRequest request, string token)
        {
            try
            {
                var user_id = TokenUtils.GetUserId(token);
                User user = await usersData.GetAsync(user_id);
                if (user == null)
                {
                    return getInvalidCredentials();
                }
                var qRoute = from e in routesData.GetAsync(user.UserId)
                             where e.Path == request.Url
                             select e;
                if (!await qRoute.AnyAsync())
                {
                    return getUnauthorized();
                }
                var route = qRoute.First();
                Authorization authorization = new Authorization
                {
                    CreatedOn = DateTime.UtcNow,
                    ExpirateOn = DateTime.UtcNow.AddSeconds(15),
                    Status = AuthorizationStatus.Requested,
                    AuthorizationType = AuthorizationType.PostAuthorization,
                    UserToken = token,
                    Message = request.Message
                };
                await authorizeData.RegisterAsync(authorization);
                return authorization.AuthorizationId.ToResponse("Se ha generado la solicitud de autorización.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ocurrio error al solicitar la autorización del movimiento.");
                return ex.ToResponse();
            }
        }

        /// <summary>
        /// Valida una solicitud de autorizacion de movimiento PostAutorizacion.
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public async Task<GenericResponse<(int, string)>> ValidateRequestAuthorizeAsync(HttpContext context)
        {
            string token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            if (string.IsNullOrEmpty(token))
            {
                return getAccessDenied() as GenericResponse<(int, string)>;
            }
            string tokenAuth = context.Request.Headers["Authorization-Operation"].FirstOrDefault()?.Split(" ").Last();
            if (string.IsNullOrEmpty(tokenAuth))
            {
                return getAccessDenied() as GenericResponse<(int, string)>;
            }

            int.TryParse(tokenAuth, out int authId);
            if (!await validateAuthId(authId, token))
            {
                return getAccessDenied() as GenericResponse<(int, string)>;
            }
            Authorization authorization = await authorizeData.GetAsync(authId);
            if (authorization == null)
            {
                return getAccessDenied() as GenericResponse<(int, string)>;
            }
            SCT.Common.Entities.Route route = await getRouteAsync(context);
            if (route == null)
            {
                return getAccessDenied() as GenericResponse<(int, string)>;
            }
            tokenAuth = authorization.Token;
            authorization.UsedOn = DateTime.UtcNow;
            authorization.RouteId = route.RouteId;
            authorization.Status = AuthorizationStatus.Used;
            await authorizeData.UpdateAsync(authorization);
            return new GenericResponse<(int, string)>
            {
                Data = (authId, tokenAuth),
                Message = "Authorización verificada",
                Status = true
            };
        }

        /// <summary>
        /// Obteniene los valores del token de authorización
        /// </summary>
        /// <param name="httpContext"></param>
        /// <returns></returns>
        public (int, string) GetValidateRequestAuthorize(HttpContext httpContext)
        {
            int.TryParse(httpContext.Request.Headers["Auth-Id"].FirstOrDefault()?.Split(" ").Last(), out int authId);
            var authToken = httpContext.Request.Headers["Auth-Token"].FirstOrDefault()?.Split(" ").Last();
            return (authId, authToken);
        }

        private async Task<GenericResponse> changeResponseAsync(string token, string old_pass, string new_pass, string val_pass)
        {
            if (string.IsNullOrEmpty(token))
            {
                return getAccessDenied();
            }

            int my_user = TokenUtils.GetUserId(token);

            if (new_pass != val_pass)
            {
                return getAccessDenied();
            }

            if (new_pass.Length < 8)
            {
                return getAccessDenied();
            }

            Pass mb_pass = await passsData.GetByUserID(my_user);
            string bd_pass = encryption.Decrypt(mb_pass.Password);
            if (old_pass != bd_pass)
            {
                return getAccessDenied();
            }

            string enc_pass = encryption.Encrypt(new_pass);

            Pass cb_pass = await passsData.GetByUserID(my_user);
            if (cb_pass == null)
            {
                await passsData.RegisterAsync(new Pass
                {
                    UserId = my_user,
                    Password = enc_pass,
                    Iv = "",
                    CreatedOn = DateTime.Now
                });
            }
            else
            {
                cb_pass.Password = enc_pass;
                cb_pass.Iv = "";
                cb_pass.LastUpdate = DateTime.Now;
                await passsData.UpdateAsync(cb_pass);
            }
            return new GenericResponse
            {
                Status = true,
                Message = "Contraseña establecida con éxito."
            };
        }

        private async Task<GenericResponse> restoreResponseAsync(string token, string new_pass, string val_pass, string email)
        {
            if (string.IsNullOrEmpty(token))
            {
                return getAccessDenied();
            }

            int my_user = TokenUtils.GetUserId(token);

            var user = await usersData.GetByEmailAsync(email);

            if (new_pass != val_pass)
            {
                return getAccessDenied();
            }

            if (new_pass.Length < 8)
            {
                return getAccessDenied();
            }

            string enc_pass = encryption.Encrypt(new_pass);

            Pass cb_pass = await passsData.GetByUserID(user.UserId);
            if (cb_pass == null)
            {
                await passsData.RegisterAsync(new Pass
                {
                    UserId = user.UserId,
                    Password = enc_pass,
                    Iv = "",
                    CreatedOn = DateTime.Now
                });
            }
            else
            {
                cb_pass.Password = enc_pass;
                cb_pass.Iv = "";
                cb_pass.LastUpdate = DateTime.Now;
                await passsData.UpdateAsync(cb_pass);
            }
            return new GenericResponse
            {
                Status = true,
                Message = "Contraseña reestablecida con éxito."
            };
        }

        private GenericResponse getAccessDenied()
        {
            return new GenericResponse
            {
                Message = "Acceso denegado",
                Status = false
            };
        }
        private AuthorizeResponse getInvalidCredentials()
        {
            return new AuthorizeResponse
            {
                Message = "Usuario o contraseña incorrectos.",
                Status = false,
                Token = string.Empty
            };
        }
        private AuthorizeResponse getUnauthorized()
        {
            return new AuthorizeResponse
            {
                Message = "Acceso no autorizado.",
                Status = false,
                Token = string.Empty
            };
        }
        private async Task<string> CreateToken(User user, string fromToken = null, string serviceName = null, DateTime? expires = null)
        {
            await sessionData.CloseAsync(user.UserId, fromToken);
            string token = TokenUtils.GenerateToken(user, configuration, secure, serviceName, expires: expires);
            await sessionData.CreateAsync(new Session
            {
                Token = token,
                UserId = user.UserId,
                CreatedOn = DateTime.Now,
                ExpirateOn = DateTime.Now.AddDays(1.0),
                FromToken = fromToken,
                Status = (byte)((!string.IsNullOrEmpty(fromToken)) ? 1u : 2u)
            });
            return token;
        }
        private async Task<SCT.Common.Entities.Route> getRouteAsync(HttpContext context)
        {
            RouteEndpoint routeEndPoint = (RouteEndpoint)context.GetEndpoint();
            if (routeEndPoint == null)
            {
                return null;
            }
            string path = "/" + routeEndPoint.RoutePattern.RawText.Replace("{", ":").Replace("}", "").ToLower();
            path = path.Replace(":guid", "");
            IQueryable<SCT.Common.Entities.Route> routes = from e in routesData.GetAllAsync()
                                                           where e.Path == path
                                                           select (e);
            return await routes.FirstOrDefaultAsync();
        }
        private async Task<bool> validateAuthId(int authId, string token)
        {
            var q = authorizeData.Query<Authorization>().Where(e => e.AuthorizationId == authId && e.UserToken == token);
            return await q.AnyAsync();
        }
    }
}
