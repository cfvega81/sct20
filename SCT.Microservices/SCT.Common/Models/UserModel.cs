using System;
using System.ComponentModel.DataAnnotations;

namespace SCT.Common.Models;

public class UserModel
{
	[Range(1, int.MaxValue)]
	public int UserId { get; set; }

	[Required]
	public string Email { get; set; }

	[Range(1, 255)]
	public byte Status { get; set; }

	[Required]
	public DateTime CreateOn { get; set; }

	public DateTime? SuspendedOn { get; set; }

	public DateTime? LastLogin { get; set; }
}
