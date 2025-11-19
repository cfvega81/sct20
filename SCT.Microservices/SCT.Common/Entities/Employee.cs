namespace SCT.Common.Entities;

public class Employee
{
	public int EmployeeId { get; set; }

	public int UserId { get; set; }

	public string Firstname { get; set; }

	public string LastnameF { get; set; }

	public string LastnameM { get; set; }

	public string Phone { get; set; }

	public string Mobile { get; set; }

	public User User { get; set; }
}
