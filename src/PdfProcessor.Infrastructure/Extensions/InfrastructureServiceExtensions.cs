using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PdfProcessor.Application.Interfaces;
using PdfProcessor.Domain.Repositories;
using PdfProcessor.Infrastructure.Messaging;
using PdfProcessor.Infrastructure.Persistence;
using PdfProcessor.Infrastructure.Persistence.Repositories;
using PdfProcessor.Infrastructure.Storage;

namespace PdfProcessor.Infrastructure.Extensions;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.Configure<RabbitMqSettings>(configuration.GetSection("RabbitMq"));
        services.Configure<StorageSettings>(configuration.GetSection("Storage"));

        services.AddScoped<IPdfDocumentRepository, PdfDocumentRepository>();

        services.AddSingleton<IFileStorage, LocalFileStorage>();
        services.AddSingleton<IMessagePublisher, RabbitMqPublisher>();

        return services;
    }
}
