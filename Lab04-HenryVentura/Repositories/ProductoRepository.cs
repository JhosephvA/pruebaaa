namespace Lab04_HenryVentura.Repositories;

using Lab04_HenryVentura.Models;

public class ProductoRepository : IProductoRepository
{
    private readonly TiendaDBcontext _context;

    public ProductoRepository(TiendaDBcontext context)
    {
        _context = context;
    }

    public Producto GetById(int id)
    {
        return _context.Productos.Find(id);
    }

    public IEnumerable<Producto> GetAll()
    {
        return _context.Productos.ToList();
    }

    public void Add(Producto producto)
    {
        _context.Productos.Add(producto);
    }

    public void Update(Producto producto)
    {
        _context.Productos.Update(producto);
    }

    public void Delete(int id)
    {
        var producto = _context.Productos.Find(id);
        if (producto != null)
        {
            _context.Productos.Remove(producto);
        }
    }
}