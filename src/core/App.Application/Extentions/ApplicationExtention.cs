using App.Application.Contracts.Auth;
using App.Application.Contracts.Caching;
using App.Application.Features.Auth;
using App.Application.Features.Categories;
using App.Application.Features.Products;
using App.Application.Options;
using App.Services.Products;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Reflection;


namespace App.Application.Extentions
{
    public static class ApplicationExtention
    {
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<ApiBehaviorOptions>(options => options.SuppressModelStateInvalidFilter = true);
            
            // Domain Services - Register the actual implementation first
            services.AddScoped<ProductService>();
            
            // Then register the decorator as the interface
            services.AddScoped<IProductService>(serviceProvider =>
            {
                var innerService = serviceProvider.GetRequiredService<ProductService>();
                var cacheService = serviceProvider.GetRequiredService<ICacheService>();
                var logger = serviceProvider.GetRequiredService<ILogger<ProductServiceCacheDecorator>>();
                var cacheOptions = serviceProvider.GetRequiredService<IOptions<CacheOptions>>();
                
                return new ProductServiceCacheDecorator(innerService, cacheService, logger, cacheOptions);
            });
            
            services.AddScoped<ICategoryService, CategoryService>();
            
            // Auth Services
            services.AddScoped<IAuthService, AuthService>();
            
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            services.AddAutoMapper(Assembly.GetExecutingAssembly());

            return services;
        }
    }
}
