using Microsoft.AspNetCore.Http;
using System;

namespace SCT.Common.Utils
{
    public static class WebUtilities
    {
        public static CookieOptions GetCookie(HttpContext context)
        {
            var cookieOptios = new CookieOptions
            {
                HttpOnly = false,
                Expires = DateTime.Now.AddHours(12),
                SameSite = SameSiteMode.Lax,

            };

            if (context.Request.Headers["Origin"].Count > 0) {
               // cookieOptios.Domain = context.Request.Headers["Origin"];
            }

            return cookieOptios;
        }
    }
}
