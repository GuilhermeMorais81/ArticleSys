namespace ArticleSys.Models;

public class Comment : Base
{
    private Comment() {}
    public Comment(string body, DateTime postDate, Guid articleId, Guid userId)
    {
        Body = body;
        PostDate = postDate;
        ArticleId = articleId;
        UserId = userId;
    }

    public string Body { get; set; } = null!;
    public DateTime PostDate { get; set; } 
    public Guid ArticleId { get; set; } 
    public Article Article { get; set; } = null!;

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
}