namespace SCT.Common.Entities;

public class AccessUser
{
	public int UserId { get; set; }

	public int AccessId { get; set; }

	public User User { get; set; }

	public Access Access { get; set; }
}
