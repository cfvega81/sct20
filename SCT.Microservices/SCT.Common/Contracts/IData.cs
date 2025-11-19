using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace SCT.Common.Contracts;

public interface IData
{
	T GetData<T>() where T : class;

	IData SetContext(IData data);

	void SetTransaction(DbTransaction transaction);

	void Begin();

	void Commit();

	void Rollback();

	Task RegisterAsync<T>(T info);

	Task RegisterAllAsync<T>(IEnumerable<T> infos);

	Task RegisterManyAsync<T>(IEnumerable<T> infos);

	Task UpdateAsync<T>(T info, params Expression<Func<T, object>>[] properties);

	Task UpdateManyAsync<T>(T[] info, params Expression<Func<T, object>>[] properties);

	IQueryable<T> Query<T>() where T : class;

	Task<bool> SaveAsync<T>(T info, object key) where T : class;

    void Untrack<T>(T info) where T: class;

    IQueryable<T> ExecuteQuery<T>(string sqlQuery) where T : class;
}
