using System.Reflection;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi;
using Asp.Versioning.ApiExplorer;
using Microsoft.Extensions.Options;
using Swashbuckle.AspNetCore.SwaggerGen;
using Microsoft.OpenApi.Models;

namespace Web.Api.Extensions;

internal static class ServiceCollectionExtensions
{
    internal static IServiceCollection AddSwaggerGenWithAuth(this IServiceCollection services)
    {
        services.AddTransient<IConfigureOptions<SwaggerGenOptions>, ConfigureSwaggerOptions>();
        services.AddSwaggerGen(o =>
        {
            o.CustomSchemaIds(GetSchemaId);
            o.OperationFilter<ApiVersionParameterDefaultsOperationFilter>();

            string xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            string xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            o.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);

            o.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "JWT Authorization header using the Bearer scheme."
            });

            o.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = JwtBearerDefaults.AuthenticationScheme
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });

        return services;
    }

    private static string GetSchemaId(Type type)
    {
        if (type.IsArray)
        {
            return $"{GetSchemaId(type.GetElementType()!)}Array";
        }

        if (!type.IsGenericType)
        {
            if (type.IsNested)
            {
                return $"{GetNestedTypePrefix(type)}{type.Name}";
            }

            return $"{GetNamespacePrefix(type)}{type.Name}";
        }

        string genericTypeName = type.Name[..type.Name.IndexOf('`')];
        string genericArguments = string.Join(string.Empty, type.GetGenericArguments().Select(GetSchemaId));

        if (type.IsNested)
        {
            return $"{GetNestedTypePrefix(type)}{genericTypeName}{genericArguments}";
        }

        return $"{GetNamespacePrefix(type)}{genericTypeName}{genericArguments}";
    }

    private static string GetNestedTypePrefix(Type type)
    {
        List<string> containers = [];
        Type? current = type.DeclaringType;

        while (current is not null)
        {
            containers.Insert(0, current.Name.Split('`')[0]);
            current = current.DeclaringType;
        }

        return string.Join(string.Empty, containers);
    }

    private static string GetNamespacePrefix(Type type)
    {
        if (string.IsNullOrWhiteSpace(type.Namespace))
        {
            return string.Empty;
        }

        string[] segments = type.Namespace
            .Split('.', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (segments.Length == 0 || segments[0] is "System" or "Microsoft")
        {
            return string.Empty;
        }

        if (segments[^1].Equals("Dtos", StringComparison.OrdinalIgnoreCase) ||
            segments[^1].Equals("Requests", StringComparison.OrdinalIgnoreCase) ||
            segments[^1].Equals("Responses", StringComparison.OrdinalIgnoreCase))
        {
            return string.Empty;
        }

        int start = Math.Max(1, segments.Length - 2);
        return string.Join(string.Empty, segments[start..]);
    }
}

internal sealed class ApiVersionParameterDefaultsOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        bool hasVersionInPath = context.ApiDescription.RelativePath?.Contains("{version}", StringComparison.OrdinalIgnoreCase) == true;
        if (!hasVersionInPath)
        {
            return;
        }

        operation.Parameters ??= [];

        int versionParameterIndex = -1;
        for (int i = 0; i < operation.Parameters.Count; i++)
        {
            if (operation.Parameters[i]?.Name?.Equals("version", StringComparison.OrdinalIgnoreCase) ?? false)
            {
                versionParameterIndex = i;
                break;
            }
        }

        string defaultVersion = context.ApiDescription.GroupName ?? "v1";

        if (versionParameterIndex >= 0)
        {
            OpenApiParameter versionParameter = operation.Parameters[versionParameterIndex];
            string description = string.IsNullOrWhiteSpace(versionParameter.Description)
                ? $"API version path parameter. Default: {defaultVersion}"
                : $"{versionParameter.Description} Default: {defaultVersion}";

            operation.Parameters[versionParameterIndex] = new OpenApiParameter
            {
                Name = versionParameter.Name,
                In = versionParameter.In,
                Description = description,
                Required = true,
                Schema = versionParameter.Schema
            };
            return;
        }

        operation.Parameters.Insert(0, new OpenApiParameter
        {
            Name = "version",
            In = ParameterLocation.Path,
            Required = true,
            Description = $"API version path parameter. Default: {defaultVersion}",
            Schema = new OpenApiSchema
            {
                Type = "string"
            }
        });
    }
}

internal sealed class ConfigureSwaggerOptions : IConfigureOptions<SwaggerGenOptions>
{
    private readonly IApiVersionDescriptionProvider _provider;

    public ConfigureSwaggerOptions(IApiVersionDescriptionProvider provider)
    {
        _provider = provider;
    }

    public void Configure(SwaggerGenOptions options)
    {
        foreach (ApiVersionDescription description in _provider.ApiVersionDescriptions)
        {
            string docDescription = description.IsDeprecated
                ? "This API version has been deprecated."
                : "API for Clean Architecture API System with JWT and API Key Authentication. See <a href=\"/api/v1/documentation/response-codes\" target=\"_blank\">Response Codes Documentation</a> for detailed information about API response codes.";
            options.SwaggerDoc(description.GroupName, new OpenApiInfo
            {
                Title = $"Clean Architecture API {description.ApiVersion}",
                Version = description.ApiVersion.ToString(),
                Description = docDescription
            });
        }
        
        // Filter endpoints to only include those for the specific version
        options.DocInclusionPredicate((docName, apiDesc) =>
        {
            if (string.IsNullOrWhiteSpace(apiDesc.GroupName))
            {
                return true;
            }

            return string.Equals(apiDesc.GroupName, docName, StringComparison.OrdinalIgnoreCase);
        });
    }
}

