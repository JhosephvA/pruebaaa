using Lab04_HenryVentura.Models;

namespace Lab04_HenryVentura.Repositories;

public class CategoriaRepository : Repository<Categoria>, ICategoriaRepository
{
    private readonly TiendaDBcontext _context;

    public CategoriaRepository(TiendaDBcontext context) : base(context)
    {
        _context = context;
    }
}