using Lab04_HenryVentura.Models;

namespace Lab04_HenryVentura.Repositories;

public interface IDetallesordeneRepository
{
    Detallesorden GetById(int id);
    IEnumerable<Detallesorden> GetAll();
    void Add(Detallesorden detalle);
    void Update(Detallesorden detalle);
    void Delete(int id);
}