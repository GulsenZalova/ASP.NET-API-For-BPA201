using System.Linq.Expressions;

namespace BPAApi.Repositories
{
    public interface IRepository<T>
    {
       IQueryable<T> GetAll(
        Expression<Func<T, bool>>? expression=null,
        Expression<Func<T,object>>? orderExpression=null,
         bool isDescending=false
        );
       Task<T> GetById(int id);
       Task AddSync (T entity);
       void Delete(T entity);
       void Update(T entity);
       Task<int> SaveChangeAsync();
    }
}