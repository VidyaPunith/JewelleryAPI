using JewelleryAPI.Features.Users.RequestDTOs;

namespace JewelleryAPI.Features.Users.Interfaces;

public interface IUserServices
{
    Task<bool> CheckUserExists(string phoneNumber);
    Task<bool> CreateUser(SignupRequest user);
}