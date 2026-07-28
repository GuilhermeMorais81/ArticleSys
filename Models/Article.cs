namespace ArticleSys.Models;

public class Article : Base
{
    public Article() {}
    public Article(string title, DateTime releaseDate, string body, Guid authorId)
    {
        Title = title;
        ReleaseDate = releaseDate;
        Body = body;
        AuthorId = authorId;
    }
    public string Title { get; set; } = null!;
    public DateTime ReleaseDate { get; set; } 
    public string Body { get; set; } = null!;
    public Guid AuthorId { get; set; }
    public User Author { get; set; } = null!;
    public List<Comment> Comments { get; set; } = [];


}