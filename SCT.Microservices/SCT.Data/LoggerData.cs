using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Pagination;

namespace SCT.Data;

public class LoggerData : BaseData, ILoggerData, IData
{
	public LoggerData(IConfiguration config)
		: base(config)
	{
	}

	public async Task<PaginatedResponse<LoggerPaginated>> GetPaginatedAsync(PaginatedRequest request)
	{
		var q = from l in dc.Loggers
			join r in dc.Routes on l.RouteId equals r.RouteId
			join s in dc.Sessions on l.Token equals s.Token
			join u in dc.Users on s.UserId equals u.UserId
			where l.RouteId != 3
			select new
			{
				Token = l.Token.PadRight(15),
				LoggedOn = l.LoggedOn,
				Category = r.Category,
				Action = r.Action,
				Description = r.Description,
				Email = u.Email
			};
		Dictionary<string, string> aliases = new Dictionary<string, string>
		{
			{ "token", null },
			{ "email", null },
			{ "logged_on", null },
			{ "category", null },
			{ "action", null },
			{ "description", null }
		};
		Dictionary<string, string> operators = new Dictionary<string, string>
		{
			{ "token", "like" },
			{ "email", "like" },
			{ "logged_on", "between" },
			{ "category", "like" },
			{ "action", "like" },
			{ "description", "like" }
		};
		return await new PaginatedData().GetPaginatedAsync(q, request, aliases, operators, e => new LoggerPaginated
		{
			Email = e.Email,
			Description = e.Description,
			Category = e.Category,
			Action = e.Action,
			LoggedOn = e.LoggedOn,
			Token = e.Token
		});
	}

	public async Task<Logger> LogAsync(string token, string path)
	{
		int route_id = await (from e in dc.Routes
			where e.Path.ToLower() == path.ToLower()
			select e.RouteId).FirstOrDefaultAsync();
		Logger log = new Logger
		{
			Token = token,
			LoggedOn = DateTime.Now,
			RouteId = route_id,
			Result = "{}"
		};
		dc.Add(log);
		await dc.SaveChangesAsync();
		return log;
	}

	public async Task UpdateAsync(long logger_id, string result)
	{
		dc.ChangeTracker.AutoDetectChangesEnabled = true;
		Logger log = await dc.Loggers.FindAsync(logger_id);
		log.Result = result;
		dc.Entry(log);
		await dc.SaveChangesAsync();
		dc.ChangeTracker.AutoDetectChangesEnabled = false;
	}
}
