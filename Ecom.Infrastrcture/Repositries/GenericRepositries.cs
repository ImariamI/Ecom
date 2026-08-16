using System;
using System.Collections.Generic;
using Ecom.Core.Interfaces;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Ecom.infrastructure.Data;

namespace Ecom.infrastructure.Repositries
{
    public class GenericRepositries<T>:IGenericRepositry<T> where T : class
    {
        private readonly AppDbcontext _context;
      
        public GenericRepositries(AppDbcontext context)
        {
            _context = context;
        }
        public async Task AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
           
            await _context.SaveChangesAsync();
        }
        public async Task<IReadOnlyList<T>> GetAllAsync()
            => await _context.Set<T>().AsNoTracking().ToListAsync();
          public async Task<T> GetByIdAsync(int id)
        {
            var entity = await _context.Set<T>().FindAsync(id);
     
          
            return entity;
        }
        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Set<T>().FindAsync(id);
            _context.Set<T>().Remove(entity);
            await _context.SaveChangesAsync();
        }
        public async Task<IReadOnlyList<T>> GetAllAsync(params Expression<Func<T, object>>[] includes)
        {
            var query = _context.Set<T>().AsQueryable();
            foreach (var include in includes)
            {
                query= query.Include(include);
            }
            return await query.ToListAsync();
        }
      
        public async Task<T> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes)
        {
            var query = _context.Set<T>().AsQueryable();
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
            var entity = await query.FirstOrDefaultAsync(x=>EF.Property<int>(x,"Id")==id);
            return entity;

        }
        public async Task UpdateAsync(T entity)
        {
            _context.Entry(entity).State=EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task<int> CountNumberOfProuductsAsync()=>await _context.Set<T>().CountAsync();
       
    }
}
