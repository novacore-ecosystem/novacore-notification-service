# Build from the repository root:
#   docker build -f src/NovaCore.Notifications.API/Dockerfile --secret id=nuget_token,env=NUGET_TOKEN .
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

COPY ["Directory.Build.props", "Directory.Packages.props", "global.json", "nuget.config", "./"]
COPY ["src/NovaCore.Notifications.API/NovaCore.Notifications.API.csproj", "src/NovaCore.Notifications.API/"]
COPY ["src/NovaCore.Notifications.Application/NovaCore.Notifications.Application.csproj", "src/NovaCore.Notifications.Application/"]
COPY ["src/NovaCore.Notifications.Domain/NovaCore.Notifications.Domain.csproj", "src/NovaCore.Notifications.Domain/"]
COPY ["src/NovaCore.Notifications.Infrastructure/NovaCore.Notifications.Infrastructure.csproj", "src/NovaCore.Notifications.Infrastructure/"]
COPY ["src/NovaCore.Notifications.Persistence/NovaCore.Notifications.Persistence.csproj", "src/NovaCore.Notifications.Persistence/"]

# The feed credential only exists during this step and is never stored in a layer
RUN --mount=type=secret,id=nuget_token \
    env "NuGetPackageSourceCredentials_github-nova=Username=docker;Password=$(cat /run/secrets/nuget_token)" \
    dotnet restore "src/NovaCore.Notifications.API/NovaCore.Notifications.API.csproj"

COPY src/ src/

RUN dotnet publish "src/NovaCore.Notifications.API/NovaCore.Notifications.API.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

USER $APP_UID

EXPOSE 8080

ENTRYPOINT ["dotnet", "NovaCore.Notifications.API.dll"]
