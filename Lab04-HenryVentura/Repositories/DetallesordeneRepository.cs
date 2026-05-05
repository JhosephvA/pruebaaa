using Lab04_HenryVentura.Models;

namespace Lab04_HenryVentura.Repositories;

public class DetallesordeneRepository : IDetallesordeneRepository
{
    private readonly TiendaDBcontext _context;

    public DetallesordeneRepository(TiendaDBcontext context)
    {
        _context = context;
    }

    public Detallesorden GetById(int id) => _context.Detallesordens.Find(id);

    public IEnumerable<Detallesorden> GetAll() => _context.Detallesordens.ToList();

    public void Add(Detallesorden detalle) => _context.Detallesordens.Add(detalle);

    public void Update(Detallesorden detalle) => _context.Detallesordens.Update(detalle);

    public void Delete(int id)
    {
        var data = _context.Detallesordens.Find(id);
        if (data != null) _context.Detallesordens.Remove(data);
    }
}