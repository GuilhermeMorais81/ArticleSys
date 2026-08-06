using ArticleSys.Data;
using ArticleSys.Dtos;
using ArticleSys.Models;
using ArticleSys.SharedContext;
using Microsoft.EntityFrameworkCore;

namespace ArticleSys.Repositories;

public class ArticleRepository : BaseRepository
{
    public ArticleRepository(DataContext context) : base(context) {}

    public Result Save(Article article)
    {
        _context.Articles.Add(article);
        _context.SaveChanges();
        return Result.Success();
    }
    public Result Delete(Guid id)
    {
        var article = _context.Articles.FirstOrDefault(x => x.Id == id);
        if(article is null) return Result.Failure("This article does not exist");
        _context.Articles.Remove(article);
        _context.SaveChanges();
        return Result.Success();
    }

    public Result<Article> Read(Guid id)
    {
        var article = _context.Articles.AsNoTracking().FirstOrDefault(x => x.Id == id);
        if(article is null) return Result<Article>.Failure("This article does not exist");
        return article is null 
            ? Result<Article>.Failure("This article does not exist") : Result<Article>.Success(article);
    }

    public Result UpdateTitle(Guid id, string title)
    {
        int rowsAffected = _context.Articles
            .Where(x => x.Id == id)
            .ExecuteUpdate(
                x => x
                .SetProperty(x => x.Title, title)
                .SetProperty(x => x.LastUpdate, DateTime.UtcNow)
            );
        return rowsAffected == 0 ? Result.Failure("This article does not exist.") : Result.Success();
    }

    public Result UpdateBody(Guid id, string body)
    {
        int rowsAffected = _context.Articles
            .Where(x => x.Id == id)
            .ExecuteUpdate(
                x => x
                .SetProperty(x => x.Body, body)
                .SetProperty(x => x.LastUpdate, DateTime.UtcNow)
            );
        return rowsAffected == 0 ? Result.Failure("This article does not exist.") : Result.Success();
    }

    public Result<IReadOnlyList<ArticleSummary>> ListArticles(int skip = 0, int take = 20)
    {
        if(skip < 0) return Result<IReadOnlyList<ArticleSummary>>.Failure("skip can not be lower than 0");
        if(take > 100) return Result<IReadOnlyList<ArticleSummary>>.Failure("take can not accept more than 100");

        var articles = _context.Articles
            .OrderByDescending(x => x.ReleaseDate)
            .Skip(skip)
            .Take(take)
            .Select(x => new ArticleSummary(x.Id, x.Title, x.ReleaseDate, x.Author.Name))
            .ToList();
        return Result<IReadOnlyList<ArticleSummary>>.Success(articles);
    }

    public Result<IReadOnlyList<ArticleSummary>> ListArticles(Guid authorId, int skip = 0, int take = 20)
    {
        if(skip < 0) return Result<IReadOnlyList<ArticleSummary>>.Failure("skip can not be lower than 0");
        if(take > 100) return Result<IReadOnlyList<ArticleSummary>>.Failure("take can not accept more than 100");

        if(!_context.Users.Any(x => x.Id == authorId)) 
            return Result<IReadOnlyList<ArticleSummary>>.Failure("Author not found");

        var articles = _context.Articles
            .Where(x => x.AuthorId == authorId)
            .OrderByDescending(x => x.ReleaseDate)
            .Skip(skip)
            .Take(take)
            .Select(x => new ArticleSummary(x.Id, x.Title, x.ReleaseDate, x.Author.Name))
            .ToList();
        return Result<IReadOnlyList<ArticleSummary>>.Success(articles);
    }

    public Result<IReadOnlyList<ArticleSummary>> ListArticles(string title, int skip = 0, int take = 20)
    {
        if(skip < 0) return Result<IReadOnlyList<ArticleSummary>>.Failure("skip can not be lower than 0");
        if(take > 100) return Result<IReadOnlyList<ArticleSummary>>.Failure("take can not accept more than 100");

        var articles = _context.Articles
            .Where(x => x.Title.Contains(title))
            .OrderByDescending(x => x.ReleaseDate)
            .Skip(skip)
            .Take(take)
            .Select(x => new ArticleSummary(x.Id, x.Title, x.ReleaseDate, x.Author.Name))
            .ToList();
        return Result<IReadOnlyList<ArticleSummary>>.Success(articles);
    }
}