using System;

namespace SCT.Common.Entities;

public class Session
{
	public long Id { get; set; }
	public string Token { get; set; }
	public string FromToken { get; set; }
	public int UserId { get; set; }
	public DateTime CreatedOn { get; set; }
	public DateTime ExpirateOn { get; set; }
	public byte Status { get; set; }
	public DateTime? FinishedOn { get; set; }
	public byte FinishedAs { get; set; }
	public User User { get; set; }
	public Session PreviosSession { get; set; }
}
