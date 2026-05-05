namespace Lab04_HenryVentura.Repositories;

public interface IUnitOfWork : IDisposable
{
    IClienteRepository Clientes { get; }
    IProductoRepository Productos { get; }
    ICategoriaRepository Categorias { get; }
    IDetallesordeneRepository Detalles { get; }
    IOrdeneRepository Ordenes { get; }
    IPagoRepository Pagos { get; }
    
    int SaveChanges();
}