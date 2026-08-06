using System.Security.Cryptography.X509Certificates;
using ArticleSys.Data;
using ArticleSys.Models;
using ArticleSys.SharedContext;
using Microsoft.EntityFrameworkCore;

namespace ArticleSys.Repositories;

public class CommentRepository : BaseRepository
{
    public CommentRepository(DataContext context) : base(context) {}

    public Result Add(Guid articleId, Comment comment)
    {
        if(!_context.Articles.Any(x => x.Id == articleId)) return Result.Failure("Article not found");
        _context.Comments.Add(comment);
        _context.SaveChanges();
        return Result.Success();
    }

    public Result Remove(Guid userId, Guid commentId)
    {
        Guid? commentOwnerId = _context.Comments
            .Where(x => x.Id == commentId)
            .Select(x => (Guid?)x.UserId)
            .FirstOrDefault();

        if(commentOwnerId is null) return Result.Failure("The comment was not found");
        if(userId != commentOwnerId) return Result.Failure("User can just delete their own comments");
        _context.Comments
            .Where(x => x.Id == commentId)
            .ExecuteDelete();
        return Result.Success();
    }
}