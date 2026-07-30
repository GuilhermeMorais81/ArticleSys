using ArticleSys.SharedContext;

namespace ArticleSys.Models;

public class Article : Base
{
    public Article() {}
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
    public DateTime LastUpdate { get; private set; }
    public Guid AuthorId { get; set; }
    public User Author { get; set; } = null!;
    public List<Comment> Comments { get; set; } = [];

    public Result UpdateLastUpdate(DateTime newUpdateDate)
    {
        if(newUpdateDate > ReleaseDate)
        {
            LastUpdate = newUpdateDate;
            return Result.Success();
        }
        else return Result.Failure("UpdateDate can not be higher than ReleaseDate");
    }
}