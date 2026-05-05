using Microsoft.EntityFrameworkCore;
using Lab04_HenryVentura.Models;
using Lab04_HenryVentura.Repositories;

public class Repository<T> where T : class
{
    private readonly TiendaDBcontext _context;

    public Repository(TiendaDBcontext context)
    {
        _context = context;
    }
    
    public async Task<IEnumerable<T>> GetAll() => await _context.Set<T>().ToListAsync();
    
    public async Task<T?> GetById(int id) => await _context.Set<T>().FindAsync(id);
    
    public async Task Add(T entity)
    {
        await _context.Set<T>().AddAsync(entity);
        await _context.SaveChangesAsync();
    }
    
    public async Task Update(T entity)
    {
        _context.Set<T>().Update(entity);
        await _context.SaveChangesAsync();
    }
    
    public async Task Delete(int id)
    {
        var entity = await _context.Set<T>().FindAsync(id);
        if (entity != null)
        {
            _context.Set<T>().Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}