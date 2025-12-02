using JewelleryAPI.Features.Users.Interfaces;
using JewelleryAPI.Features.Users.RequestDTOs;

namespace JewelleryAPI.Features.Users.Services;

public class UserServices: IUserServices
{
    private IUsersRepository _usersRepository;

    public UserServices(IUsersRepository usersRepository)
    {
        _usersRepository = usersRepository??throw new ArgumentNullException(nameof(usersRepository));
    }

    public async Task<bool> CheckUserExists(string phoneNumber)
    {
        return await _usersRepository.CheckUserExistAsync(phoneNumber);
    }

    public async Task<bool> CreateUser(SignupRequest user)
    {
        return await _usersRepository.CreateUserAsync(user);
    }
}