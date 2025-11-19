using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Npgsql.Bulk;
using SCT.Common.Contracts;

namespace SCT.Data;

public abstract class BaseData : IData, IDisposable
{
	protected SCTDataContext dc;

	protected IDbContextTransaction dbContextTransaction;

	protected IConfiguration configuration;

	public BaseData(IConfiguration configuration)
	{
		dc = new SCTDataContext(configuration);
		this.configuration = configuration;
	}

	public void Begin()
	{
		dbContextTransaction = dc.Database.BeginTransaction(IsolationLevel.ReadCommitted);
	}

	public void Commit()
	{
		if (dbContextTransaction != null)
		{
			dbContextTransaction.Commit();
		}
	}

	public void Rollback()
	{
		if (dbContextTransaction != null)
		{
			dbContextTransaction.Rollback();
		}
	}

	public void Dispose()
	{
		dc.Database.CloseConnection();
		dc.Dispose();
	}

	public IData SetContext(IData data)
	{
		if (data is BaseData)
		{
			return null;
		}
		Dispose();
		dc = (data as BaseData).dc;
		return this;
	}

	public void SetTransaction(DbTransaction transaction)
	{
		dc.Database.UseTransaction(transaction);
	}

	public T GetData<T>() where T : class
	{
		BaseData t = (BaseData)Activator.CreateInstance(typeof(T), configuration);
		t.dc = dc;
		return t as T;
	}

	public async Task RegisterAsync<T>(T info)
	{
		dc.ChangeTracker.AutoDetectChangesEnabled = true;
		dc.Entry((object)info).State = EntityState.Added;
		await dc.SaveChangesAsync();
		dc.ChangeTracker.AutoDetectChangesEnabled = false;
	}

	public async Task RegisterAllAsync<T>(IEnumerable<T> infos)
	{
		dc.ChangeTracker.AutoDetectChangesEnabled = true;
		foreach (T info in infos)
		{
			dc.Entry((object)info).State = EntityState.Added;
		}
		await dc.SaveChangesAsync();
		dc.ChangeTracker.AutoDetectChangesEnabled = false;
	}

	public async Task UpdateAsync<T>(T info, params Expression<Func<T, object>>[] properties)
	{
		await UpdateManyAsync(new T[1] { info }, properties);
	}

	public async Task UpdateManyAsync<T>(T[] infos, params Expression<Func<T, object>>[] properties)
	{
		NpgsqlBulkUploader uploader = new NpgsqlBulkUploader(dc);
		if (properties != null)
		{
			await uploader.UpdateAsync(infos, properties);
		}
		else
		{
			await uploader.UpdateAsync(infos);
		}
	}

	public async Task RegisterManyAsync<T>(IEnumerable<T> infos)
	{
		NpgsqlBulkUploader bulk = new NpgsqlBulkUploader(dc);
		await bulk.InsertAsync(infos);
	}

	public IQueryable<T> Query<T>() where T : class
	{
		dc.CanExecute();
		return dc.Set<T>();
	}

	public async Task<bool> SaveAsync<T>(T info, object key) where T : class
	{
		dc.ChangeTracker.AutoDetectChangesEnabled = true;
		DbSet<T> dbset = dc.Set<T>();
		T infodb = await dbset.FindAsync(key);
		EntityEntry<T> entry = dc.Entry(info);
		if (infodb == null)
		{
			entry.State = EntityState.Added;
		}
		else
		{
			entry.State = EntityState.Modified;
		}
		int res = await dc.SaveChangesAsync();
		dc.ChangeTracker.AutoDetectChangesEnabled = false;
		return res > 0;
	}

    public void Untrack<T>(T info) where T: class
    {
        dc.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
        dc.Entry(info).State = EntityState.Detached;

    }

    public IQueryable<T> ExecuteQuery<T>(string sqlQuery) where T: class
    {
        return dc.Set<T>().FromSqlRaw(sqlQuery);
    }
}
