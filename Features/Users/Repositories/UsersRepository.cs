using JewelleryAPI.Data;
using JewelleryAPI.Features.Users.Interfaces;
using JewelleryAPI.Features.Users.Models;
using JewelleryAPI.Features.Users.RequestDTOs;
using Microsoft.EntityFrameworkCore;

namespace JewelleryAPI.Features.Users.Repositories;

public class UsersRepository: IUsersRepository
{
    private readonly ApplicationDbContext _dbContext;

    public UsersRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext??throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<bool> CheckUserExistAsync(string phoneNumber)
    {
        return await _dbContext.Users.AnyAsync(u=>u.PhoneNumber==phoneNumber);
    }

    public async Task<bool> CreateUserAsync(SignupRequest request)
    {
        var user = new User()
        {
            UserName = request.FullName,
            PhoneNumber = request.PhoneNumber,
            Email = request.Email,
            PasswordHash = request.Password,
            CreatedOn = DateTime.UtcNow
        };
        _dbContext.Users.AddAsync(user);
        return await _dbContext.SaveChangesAsync() > 0;
    }
}