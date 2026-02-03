

using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace BPAApi.Repositories
{
    public class Repository : IRepository
    {
        public readonly AppDbContext _context;

        public Repository(AppDbContext context)
        {
            _context = context;
        }

        public IQueryable<Category> GetAll(
            Expression<Func<Category, bool>>? expression=null,
            Expression<Func<Category,object>>? orderExpression=null,
            bool isDescending=false
            )
        {
           
            IQueryable<Category> query = _context.Categories;

            if(expression != null)
            {
                return query.Where(expression);
            }

            if(orderExpression != null)
            {
                if (isDescending)
                {
                    return query.OrderByDescending(orderExpression);
                }
                else
                {
                    return query.OrderBy(orderExpression);
                }
            }
            return query;
           
        }

        public async Task<Category> GetById(int id)
        {
            return await _context.Categories.FirstOrDefaultAsync(c=>c.Id==id);
        }


        public async Task AddSync(Category category)
        {
           await _context.Categories.AddAsync(category);
         
        }

        public void Delete(Category category)
        {
            _context.Categories.Remove(category);
            
        }

        public void Update(Category category)
        {
           _context.Categories.Update(category);
           
        }

        public async Task<int> SaveChangeAsync()
        {
           return await _context.SaveChangesAsync();
        }
    }
}