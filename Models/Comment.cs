namespace ArticleSys.Models;

public class Comment(string body, DateTime postDate) : Base
{
    public string Body { get; set; } = body;
    public DateTime PostDate { get; set; } = postDate;
}