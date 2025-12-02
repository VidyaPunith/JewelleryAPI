namespace JewelleryAPI.Configuration;

public static class DependencyConfiguration
{
   public static IServiceCollection AddApplicationServices(this IServiceCollection services)
   {
      services.AddUserServices();
      return services;
   }
}