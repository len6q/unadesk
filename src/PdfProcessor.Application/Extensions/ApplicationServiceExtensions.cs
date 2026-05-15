using Microsoft.Extensions.DependencyInjection;
using PdfProcessor.Application.Services;

namespace PdfProcessor.Application.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IPdfDocumentService, PdfDocumentService>();
        return services;
    }
}
