using Microsoft.Extensions.DependencyInjection;
using StudentApp.Application.Features.Users.Commands.Login;
using System.Reflection;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Registro de MediatR
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(typeof(LoginCommand).Assembly));
        // Registro de FluentValidation y otros servicios de aplicación...

        return services;
    }
}