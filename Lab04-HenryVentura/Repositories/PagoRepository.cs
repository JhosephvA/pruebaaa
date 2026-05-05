using Lab04_HenryVentura.Models;

namespace Lab04_HenryVentura.Repositories;

public class PagoRepository : IPagoRepository
{
    private readonly TiendaDBcontext _context;

    public PagoRepository(TiendaDBcontext context)
    {
        _context = context;
    }

    public Pago GetById(int id) => _context.Pagos.Find(id);

    public IEnumerable<Pago> GetAll() => _context.Pagos.ToList();

    public void Add(Pago pago) => _context.Pagos.Add(pago);

    public void Update(Pago pago) => _context.Pagos.Update(pago);

    public void Delete(int id)
    {
        var data = _context.Pagos.Find(id);
        if (data != null) _context.Pagos.Remove(data);
    }
}