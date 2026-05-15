FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["PdfProcessor.slnx", "./"]
COPY ["src/PdfProcessor.Domain/PdfProcessor.Domain.csproj", "src/PdfProcessor.Domain/"]
COPY ["src/PdfProcessor.Application/PdfProcessor.Application.csproj", "src/PdfProcessor.Application/"]
COPY ["src/PdfProcessor.Infrastructure/PdfProcessor.Infrastructure.csproj", "src/PdfProcessor.Infrastructure/"]
COPY ["src/PdfProcessor.ApiGateway/PdfProcessor.ApiGateway.csproj", "src/PdfProcessor.ApiGateway/"]
COPY ["src/PdfProcessor.Worker/PdfProcessor.Worker.csproj", "src/PdfProcessor.Worker/"]
RUN dotnet restore "PdfProcessor.slnx"
COPY . .
WORKDIR "/src/src/PdfProcessor.ApiGateway"
RUN dotnet publish "PdfProcessor.ApiGateway.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "PdfProcessor.ApiGateway.dll"]
