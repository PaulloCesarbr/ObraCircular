using Microsoft.EntityFrameworkCore;
using ObraCircular.Data;

namespace ObraCircular.Repositories;
public class Repository<T>(ApplicationDbContext context) : IRepository<T> where T : class
{
    public IQueryable<T> Query() => context.Set<T>();
    public Task<T?> GetByIdAsync(int id) => context.Set<T>().FindAsync(id).AsTask();
    public async Task AddAsync(T entity) => await context.Set<T>().AddAsync(entity);
    public void Update(T entity) => context.Set<T>().Update(entity);
    public void Delete(T entity) => context.Set<T>().Remove(entity);
    public async Task SaveChangesAsync() => await context.SaveChangesAsync();
}
