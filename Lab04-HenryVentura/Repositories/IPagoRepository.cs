using Lab04_HenryVentura.Models;

namespace Lab04_HenryVentura.Repositories;

public interface IPagoRepository
{
    Pago GetById(int id);
    IEnumerable<Pago> GetAll();
    void Add(Pago pago);
    void Update(Pago pago);
    void Delete(int id);
}