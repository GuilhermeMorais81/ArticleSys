using ArticleSys.Data;

namespace ArticleSys.Repositories;

public class BaseRepository
{
    protected readonly DataContext _context;
    protected BaseRepository(DataContext context)
        => _context = context;
}