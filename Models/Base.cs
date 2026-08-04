namespace ArticleSys.Models;

public abstract class Base
{
    public Guid Id { get; init; } = Guid.NewGuid();
}