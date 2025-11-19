using System.Threading.Tasks;

namespace SCT.Common.Contracts;

public interface IOperation<T> where T : class
{
	Task<T> Execute();

    Task<T> ExecuteAsync(T model);
}
