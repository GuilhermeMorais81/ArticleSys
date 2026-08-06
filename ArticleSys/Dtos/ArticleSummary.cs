namespace ArticleSys.Dtos;

public record ArticleSummary {
    public ArticleSummary(Guid id, string title, DateTime releaseDate, string authorName)
    {
        Id = id;
        Title = title;
        ReleaseDate = releaseDate;
        AuthorName = authorName;
    }

    public Guid Id { get; set; }
    public string Title { get; set; }
    public DateTime ReleaseDate { get; set; }
    public string AuthorName { get; set; }

    public override string ToString()
    {
        return $"{Id} | {Title} | {ReleaseDate} | {AuthorName}";
    }
}