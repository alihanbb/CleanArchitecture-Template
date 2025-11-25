using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Versioning;

namespace App.API.Extentions
{
    public static class ApiVersioningExtention
    {
        public static IServiceCollection AddApiVersioningSetup(this IServiceCollection services)
        {
            // API Versioning
            services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0); 
                options.AssumeDefaultVersionWhenUnspecified = true; 
                options.ReportApiVersions = true; 
                options.ApiVersionReader = ApiVersionReader.Combine(
                    new UrlSegmentApiVersionReader(),
                    new HeaderApiVersionReader("x-api-version"),
                    new QueryStringApiVersionReader("api-version")
                );
            });

            // Swagger/OpenAPI Explorer
            services.AddVersionedApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'V"; 
                options.SubstituteApiVersionInUrl = true; 
            });

            return services;
        }
    }
}
