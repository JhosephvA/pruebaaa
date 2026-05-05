namespace Lab04_HenryVentura.Repositories;

using Lab04_HenryVentura.Models;

public class UnitOfWork : IUnitOfWork
{
    private readonly TiendaDBcontext _context;

    public IClienteRepository Clientes { get; private set; }
    public IProductoRepository Productos { get; private set; }
    public ICategoriaRepository Categorias { get; private set; }
    public IDetallesordeneRepository  Detalles { get; private set; }
    public IOrdeneRepository Ordenes { get; private set; }
    public IPagoRepository Pagos { get; private set; }

    public UnitOfWork(TiendaDBcontext context)
    {
        _context = context;
        Clientes = new ClienteRepository(_context);
        Productos = new ProductoRepository(_context);
        Categorias = new CategoriaRepository(_context);
        Detalles = new DetallesordeneRepository(_context);
        Ordenes = new OrdeneRepository(_context);
        Pagos = new PagoRepository(_context);
    }

    public int SaveChanges()
    {
        return _context.SaveChanges();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}