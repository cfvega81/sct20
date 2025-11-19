using System;

namespace SCT.Common.Entities;

public class Pass
{
	public int Id { get; set; }
	public int UserId { get; set; }
	public string Password { get; set; }
	public string Iv { get; set; }
	public DateTime CreatedOn { get; set; }
	public DateTime? LastUpdate { get; set; }
	public User User { get; set; }
}
