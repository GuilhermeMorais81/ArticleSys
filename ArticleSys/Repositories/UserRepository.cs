using ArticleSys.Data;
using ArticleSys.Models;
using ArticleSys.SharedContext;
using Microsoft.EntityFrameworkCore;

namespace ArticleSys.Repositories;

public class UserRepository : BaseRepository
{
    private readonly Guid GhostId = Guid.Parse("00000000-0000-0000-0000-000000000001");

    public UserRepository(DataContext context) : base(context) {}

    public Result Save(User user)
    {
        
        if(_context.Users.Any(x => x.Email == user.Email)) 
            return Result.Failure("The Email is already being used by someone");
        _context.Users.Add(user);
        _context.SaveChanges();
        return Result.Success();
    }

    public Result Autenticate(string email, string passwd)
    {
        
        var foundUser = _context.Users.AsNoTracking().FirstOrDefault(x => x.Email == email);
        if(foundUser is null || !BCrypt.Net.BCrypt.Verify(passwd, foundUser.PasswordHash))
            return Result.Failure("The password or email is incorrect");
        return Result.Success();
    }

    public Result Update(User newUser)
    {
        if(_context.Users.Any(x => x.Id != newUser.Id && x.Email == newUser.Email))
            return Result.Failure("Email is already being used by other user");

        int rowsAffected = _context.Users
            .Where(x => x.Id == newUser.Id)
            .ExecuteUpdate(x => x
                .SetProperty(x => x.Name, newUser.Name)
                .SetProperty(x => x.Email, newUser.Email)
                .SetProperty(x => x.PasswordHash, newUser.PasswordHash)
            );

        return rowsAffected == 0 ? Result.Failure("This user does not exist.") : Result.Success();
    }

    public Result UpdateName(Guid id, string newName)
    {
        int rowsAffected = _context.Users
            .Where(x => x.Id == id)
            .ExecuteUpdate(x => x.SetProperty(x => x.Name, newName));
        return rowsAffected == 0 ? Result.Failure("This user does not exist.") : Result.Success();
    }

    public Result UpdateEmail(Guid id, string newEmail)
    {
        if(_context.Users.Any(x => x.Id != id && x.Email == newEmail))
            return Result.Failure("Email is already being used by other user");
        int rowsAffected = _context.Users
            .Where(x => x.Id == id)
            .ExecuteUpdate(x => x.SetProperty(x => x.Email, newEmail));
        return rowsAffected == 0 ? Result.Failure("This user does not exist.") : Result.Success();
    }

    public Result UpdatePasswd(Guid id, string newPasswdHash)
    {
        int rowsAffected = _context.Users
            .Where(x => x.Id == id)
            .ExecuteUpdate(x => x.SetProperty(x => x.PasswordHash, newPasswdHash));
        return rowsAffected == 0 ? Result.Failure("This user does not exist.") : Result.Success();
    }

    public Result Delete(Guid id)
    {
        if(id == GhostId) return Result.Failure("The Ghost can not be deleted");
        var user = _context.Users.FirstOrDefault(x => x.Id == id);
        if(user is null) return Result.Failure("This user does not exist");

        _context
            .Comments.Where(x => x.UserId == id)
            .ExecuteUpdate(x => x.SetProperty(x => x.UserId, GhostId));
        
        _context
            .Articles.Where(x => x.AuthorId == id)
            .ExecuteUpdate(x => x.SetProperty(x => x.AuthorId, GhostId));

        _context.Users.Remove(user);
        _context.SaveChanges();
        return Result.Success();
    }

    public Result<User> Read(Guid id)
    {
        
        var user = _context.Users.AsNoTracking().FirstOrDefault(x => x.Id == id);
        return user is null ? Result<User>.Failure("User not found") : Result<User>.Success(user);
 
    }
}