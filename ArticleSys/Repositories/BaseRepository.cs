using ArticleSys.Data;

namespace ArticleSys.Repositories;

public abstract class BaseRepository
{
    protected readonly DataContext _context;
    protected BaseRepository(DataContext context)
        => _context = context;
}