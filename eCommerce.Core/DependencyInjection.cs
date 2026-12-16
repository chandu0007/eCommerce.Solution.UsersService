using eCommerce.Core.ServiceContracts;
using eCommerce.Core.Services;
using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using eCommerce.Core.Validators;
namespace eCommerce.Core;
public static class DependencyInjection
{
    public static IServiceCollection AddCore(this IServiceCollection services)
    {
        services.AddTransient<IUsersService, UsersService>();
        // Yet To create
        services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();
        //Core services often include data access,caching and other low level components
        return services;
    }
}

