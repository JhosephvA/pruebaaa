using Lab04_HenryVentura.Models;
using Lab04_HenryVentura.Repositories;

namespace Lab04_HenryVentura.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly TiendaDBcontext _context;

    public ClienteRepository(TiendaDBcontext context)
    {
        _context = context;
    }

    public Cliente GetById(int id)
    {
        return _context.Clientes.Find(id);
    }

    public IEnumerable<Cliente> GetAll()
    {
        return _context.Clientes.ToList();
    }

    public void Add(Cliente cliente)
    {
        _context.Clientes.Add(cliente);
    }

    public void Update(Cliente cliente)
    {
        _context.Clientes.Update(cliente);
    }

    public void Delete(int id)
    {
        var cliente = _context.Clientes.Find(id);
        if (cliente != null)
        {
            _context.Clientes.Remove(cliente);
        }
    }
}