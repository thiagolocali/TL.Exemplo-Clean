using Asp.Versioning;
using Microsoft.OpenApi.Models;
using System.Reflection;

namespace TL.Api.Extensions;

public static class SwaggerExtensions
{
    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        // No Asp.Versioning v8, AddVersionedApiExplorer foi incorporado como .AddApiExplorer()
        services
            .AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
            })
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            });

        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Version = "v1",
                Title = "TL.Exemplo-Clean API",
                Description = "API construída com Clean Architecture, MongoDB e Refit",
                Contact = new OpenApiContact
                {
                    Name = "Dev Team",
                    Email = "dev@cleanarch.com"
                }
            });

            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
                options.IncludeXmlComments(xmlPath);
        });

        return services;
    }

    public static IApplicationBuilder UseSwaggerDocumentation(this IApplicationBuilder app)
    {
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "TL.Exemplo-Clean API v1");
            options.RoutePrefix = string.Empty;
            options.DocumentTitle = "TL.Exemplo-Clean API";
        });

        return app;
    }
}
