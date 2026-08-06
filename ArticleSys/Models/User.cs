namespace ArticleSys.Models;

public class User : Base
{
    public User() {}
    public User(string name, string email, string passwordHash)
    {
        Name = name;
        Email = email;
        PasswordHash = passwordHash;
    }

    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public List<Article> Articles { get; set; } = [];
    public List<Comment> Comments { get; set; } = [];

    public override string ToString()
    {
        return $"{Name} | {Email} | {PasswordHash}";
    }
}