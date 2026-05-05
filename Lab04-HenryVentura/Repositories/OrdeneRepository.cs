using Lab04_HenryVentura.Models;

namespace Lab04_HenryVentura.Repositories;

public class OrdeneRepository : IOrdeneRepository
{
    private readonly TiendaDBcontext _context;

    public OrdeneRepository(TiendaDBcontext context)
    {
        _context = context;
    }

    public Ordene GetById(int id) => _context.Ordenes.Find(id);

    public IEnumerable<Ordene> GetAll() => _context.Ordenes.ToList();

    public void Add(Ordene orden) => _context.Ordenes.Add(orden);

    public void Update(Ordene orden) => _context.Ordenes.Update(orden);

    public void Delete(int id)
    {
        var data = _context.Ordenes.Find(id);
        if (data != null) _context.Ordenes.Remove(data);
    }
}