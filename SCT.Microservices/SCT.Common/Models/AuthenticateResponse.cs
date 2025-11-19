using System;
using SCT.Common.Entities;

namespace SCT.Common.Models;

public class AuthenticateResponse
{
	public int UserId { get; set; }

	public string Email { get; set; }

	public byte Status { get; set; }

	public DateTime CreateOn { get; set; }

	public DateTime? SuspendedOn { get; set; }

	public DateTime? LastLogin { get; set; }

	public string Token { get; set; }

	public AuthenticateResponse(User user, string token)
	{
		UserId = user.UserId;
		Email = user.Email;
		Status = user.Status;
		CreateOn = user.CreatedOn;
		SuspendedOn = user.SuspendedOn;
		LastLogin = user.LastLogin;
		Token = token;
	}
}
