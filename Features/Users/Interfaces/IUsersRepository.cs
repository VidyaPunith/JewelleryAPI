using JewelleryAPI.Features.Users.RequestDTOs;

namespace JewelleryAPI.Features.Users.Interfaces;

public interface IUsersRepository
{
    Task<bool> CheckUserExistAsync(string phoneNumber);
    Task<bool> CreateUserAsync(SignupRequest request);
}