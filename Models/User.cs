namespace ArticleSys.Models;

public class User(string name, string email, string passwordHash, List<Article> articles) : Base
{
    public string Name { get; set; } = name;
    public string Email { get; set; } = email;
    public string PasswordHash { get; set; } = passwordHash;
    public List<Article> Articles { get; set; } = articles;
}