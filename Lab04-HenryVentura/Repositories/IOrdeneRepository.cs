using Lab04_HenryVentura.Models;

namespace Lab04_HenryVentura.Repositories;

public interface IOrdeneRepository
{
    Ordene GetById(int id);
    IEnumerable<Ordene> GetAll();
    void Add(Ordene orden);
    void Update(Ordene orden);
    void Delete(int id);
}