# Imagen para desplegar Brigada.Api (por ejemplo en Railway).
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY global.json ./
COPY Brigada.Domain/Brigada.Domain.csproj Brigada.Domain/
COPY Brigada.Application/Brigada.Application.csproj Brigada.Application/
COPY Brigada.Infrastructure/Brigada.Infrastructure.csproj Brigada.Infrastructure/
COPY Brigada.Api/Brigada.Api.csproj Brigada.Api/
RUN dotnet restore Brigada.Api/Brigada.Api.csproj
COPY Brigada.Domain/ Brigada.Domain/
COPY Brigada.Application/ Brigada.Application/
COPY Brigada.Infrastructure/ Brigada.Infrastructure/
COPY Brigada.Api/ Brigada.Api/
RUN dotnet publish Brigada.Api/Brigada.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app ./
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080
ENTRYPOINT ["dotnet", "Brigada.Api.dll"]
