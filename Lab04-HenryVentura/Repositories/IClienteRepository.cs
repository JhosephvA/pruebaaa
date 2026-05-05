using Lab04_HenryVentura.Models;
using Lab04_HenryVentura.Repositories;

namespace Lab04_HenryVentura.Repositories;

public interface IClienteRepository
{
    Cliente GetById(int id);
    IEnumerable<Cliente> GetAll();
    void Add(Cliente cliente);
    void Update(Cliente cliente);
    void Delete(int id);
}