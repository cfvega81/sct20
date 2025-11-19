using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using Microsoft.AspNetCore.Http;
using SCT.Common.Entities;
using SCT.Common.Models;

namespace SCT.Common.Contracts
{
public interface IAuthorizeData : IData
{
	Task RegisterAsync(Authorization info);
	Task UpdateAsync(Authorization info);
    Task<Authorization> GetAsync(string token);
    Task<Authorization> GetAsync(int id);
	IQueryable<Authorization> QueryAsync(Expression<Func<Authorization, bool>> expression);
}
}

namespace Microsoft.AspNetCore.Hosting
{
    public interface IWebHostMiddleware
    {
        void EnableCookies(HttpResponse response);
        void LoadDependecies(dynamic container);
    }

    public interface IWebHostDependency
    {
        void LoadDependency(ref object[] dependencies);
    }

    public interface ICacheResolver
    {
        string Execute();
    }

}
