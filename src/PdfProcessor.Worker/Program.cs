using PdfProcessor.Infrastructure.Extensions;
using PdfProcessor.Worker.Messaging;
using PdfProcessor.Worker.Pdf;
using PdfProcessor.Worker.Processing;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddSingleton<IPdfTextExtractor, PdfTextExtractor>();
builder.Services.AddScoped<IDocumentProcessor, DocumentProcessor>();
builder.Services.AddHostedService<RabbitMqConsumer>();

var host = builder.Build();
host.Run();
