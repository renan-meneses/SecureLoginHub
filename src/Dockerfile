FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY . .

RUN dotnet restore "SecureLoginHub.Api/SecureLoginHub.Api.csproj"
RUN dotnet build "SecureLoginHub.Api/SecureLoginHub.Api.csproj" -c Release --no-restore
RUN dotnet publish "SecureLoginHub.Api/SecureLoginHub.Api.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

RUN adduser --disabled-password --gecos '' appuser && chown -R appuser /app
USER appuser

COPY --from=build /app/publish .

EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "SecureLoginHub.Api.dll"]
