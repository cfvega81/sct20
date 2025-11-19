namespace SCT.Common.Entities;

public class UserRoute
{
	public int UserId { get; set; }

	public int RouteId { get; set; }

	public User User { get; set; }

	public Route Route { get; set; }
}
