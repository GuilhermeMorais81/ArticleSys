namespace ArticleSys.Models;

public class Article(string title, DateTime releaseDate, string body, User author, List<Comment> comments) : Base
{
    public string Title { get; set; } = title;
    public DateTime ReleaseDate { get; set; } = releaseDate;
    public string Body { get; set; } = body;
    public User Author { get; set; } = author;
    public List<Comment> Comments { get; set; } = comments;
}