using System;
using System.Collections.Generic;

namespace SCT.Common.Entities;

public class User
{
	public int UserId { get; set; }
	public string Email { get; set; }
	public byte Status { get; set; }
	public DateTime CreatedOn { get; set; }
	public DateTime? SuspendedOn { get; set; }
	public DateTime? LastLogin { get; set; }
	public List<Rol> Roles { get; set; }
	public List<Route> Routes { get; set; }
	public List<Access> Accesses { get; set; }
	public IList<UserRol> UsersRoles { get; set; }
	public IList<UserRoute> UsersRoutes { get; set; }
	public IList<AccessUser> AccessesUsers { get; set; }
}
