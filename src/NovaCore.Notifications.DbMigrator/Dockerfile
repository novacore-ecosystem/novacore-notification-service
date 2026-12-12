# Build from the repository root:
#   docker build -f src/NovaCore.Notifications.DbMigrator/Dockerfile --secret id=nuget_token,env=NUGET_TOKEN .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

COPY ["Directory.Build.props", "Directory.Packages.props", "global.json", "nuget.config", "./"]
COPY ["src/NovaCore.Notifications.Application/NovaCore.Notifications.Application.csproj", "src/NovaCore.Notifications.Application/"]
COPY ["src/NovaCore.Notifications.Domain/NovaCore.Notifications.Domain.csproj", "src/NovaCore.Notifications.Domain/"]
COPY ["src/NovaCore.Notifications.Infrastructure/NovaCore.Notifications.Infrastructure.csproj", "src/NovaCore.Notifications.Infrastructure/"]
COPY ["src/NovaCore.Notifications.Persistence/NovaCore.Notifications.Persistence.csproj", "src/NovaCore.Notifications.Persistence/"]
COPY ["src/NovaCore.Notifications.DbMigrator/NovaCore.Notifications.DbMigrator.csproj", "src/NovaCore.Notifications.DbMigrator/"]

# The feed credential only exists during this step and is never stored in a layer
RUN --mount=type=secret,id=nuget_token     env "NuGetPackageSourceCredentials_github-nova=Username=docker;Password=$(cat /run/secrets/nuget_token)"     dotnet restore "src/NovaCore.Notifications.DbMigrator/NovaCore.Notifications.DbMigrator.csproj"

COPY src/ src/

RUN dotnet publish "src/NovaCore.Notifications.DbMigrator/NovaCore.Notifications.DbMigrator.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

USER $APP_UID

ENTRYPOINT ["dotnet", "NovaCore.Notifications.DbMigrator.dll"]
