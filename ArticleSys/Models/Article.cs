using ArticleSys.SharedContext;

namespace ArticleSys.Models;

public class Article : Base
{
    private Article() {}
    public Article(string title, DateTime releaseDate, string body, DateTime lastUpdate, Guid authorId)
    {
        Title = title;
        ReleaseDate = releaseDate;
        Body = body;
        LastUpdate = lastUpdate;
        AuthorId = authorId;
    }
    public string Title { get; set; } = null!;
    public DateTime ReleaseDate { get; set; } 
    public string Body { get; set; } = null!;
    private DateTime _lastUpdate;
    public Guid AuthorId { get; set; }
    public User Author { get; set; } = null!;
    public List<Comment> Comments { get; set; } = [];

    public DateTime LastUpdate
    {
        get => _lastUpdate;
        set
        {
            if(value < ReleaseDate)
                throw new InvalidDataException("Last Update can not be earlier than release date");
            _lastUpdate = value;
        }
    }
}