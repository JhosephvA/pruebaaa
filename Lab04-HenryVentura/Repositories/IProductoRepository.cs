using Lab04_HenryVentura.Models;

namespace Lab04_HenryVentura.Repositories;

public interface IProductoRepository
{
    Producto GetById(int id);
    IEnumerable<Producto> GetAll();
    void Add(Producto producto);
    void Update(Producto producto);
    void Delete(int id);
}