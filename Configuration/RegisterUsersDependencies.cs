using JewelleryAPI.Features.Users.Interfaces;
using JewelleryAPI.Features.Users.Repositories;
using JewelleryAPI.Features.Users.Services;

namespace JewelleryAPI.Configuration;

public static class RegisterUsersDependencies
{
    public static IServiceCollection AddUserServices(this IServiceCollection services)
    {
        services.AddScoped<IUsersRepository, UsersRepository>();
        services.AddScoped<IUserServices, UserServices>();
         return services;
    }
}