using System;

namespace SCT.Common.Entities;

public class Authorization
{
	public int AuthorizationId { get; set; }
    public Models.AuthorizationType AuthorizationType { get; set; }
	public DateTime CreatedOn { get; set; }
	public DateTime ExpirateOn { get; set; }
    public AuthorizationStatus Status { get; set; }

	public string Token { get; set; }
	public int? AuthorizatorId { get; set; }
	public DateTime? AuthorizatedOn { get; set; }
	
    public string UserToken { get; set; }
	public int? RouteId { get; set; }
	public string Message { get; set; }
	public DateTime? UsedOn { get; set; }
	
    public User Authorizator { get; set; }
	public Route Route { get; set; }
}

public enum AuthorizationStatus
{
    Requested = 1,
    Used = 2
}




