using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.IdentityModel.Tokens;
using SCT.Common.Entities;
using SCT.Common.Models;

namespace SCT.Logic.Utils;

public class TokenUtils
{
	public static int GetUserId(string token)
	{
		JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
		JwtSecurityToken payload = tokenHandler.ReadJwtToken(token);
		return int.Parse(payload.Claims.First((Claim e) => e.Type == "nameid").Value);
	}

	public static string GenerateToken(User user, AppSettings appSettings, AppSecureSettings secure, string idType = null, DateTime? expires = null)
	{
		expires = expires ?? DateTime.UtcNow.AddDays(1.0);
        List <Claim> claims = new List<Claim>
		{
			new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier", user.UserId.ToString()),
			new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress", user.Email),
			new Claim("idtyp", idType ?? "SCT20")
        };
		SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secure.Secret));
		SigningCredentials creds = new SigningCredentials(key, "http://www.w3.org/2001/04/xmldsig-more#hmac-sha512");
		SecurityTokenDescriptor tokenDescriptor = new SecurityTokenDescriptor
		{
			Subject = new ClaimsIdentity(claims),
			NotBefore = DateTime.UtcNow,
			Expires = expires,
			SigningCredentials = creds
		};
		JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
		SecurityToken token = tokenHandler.CreateToken(tokenDescriptor);
		return tokenHandler.WriteToken(token);
	}

	public static bool ValidateToken(string token, AppSecureSettings secure)
	{
		SecurityToken validatedToken = null;
		TokenValidationParameters parameters2 = new TokenValidationParameters
        {
			IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secure.Secret)),
			RequireAudience = false,
			ValidateAudience = false,
			ValidateIssuer = false,
			ValidateActor = false,
			ValidateLifetime = true,
			ValidateIssuerSigningKey = true,
			RequireExpirationTime = true,
			LifetimeValidator = delegate(DateTime? notBefore, DateTime? expires, SecurityToken securityToken, TokenValidationParameters parameters)
			{
				DateTime utcNow = DateTime.UtcNow;
				return utcNow >= securityToken.ValidFrom && securityToken.ValidTo >= utcNow;
			}
		};
		JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
		try
		{
			tokenHandler.ValidateToken(token, parameters2, out validatedToken);
		}
		catch (SecurityTokenException ex)
		{
            throw;
		}
		catch (Exception)
		{
			throw;
		}
		return validatedToken != null;
	}
}
