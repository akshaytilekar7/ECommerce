FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["NotificationService/EC.NotificationService/EC.NotificationService/EC.NotificationService.csproj", "NotificationService/EC.NotificationService/EC.NotificationService/"]
COPY ["CoreApplication/EC.Message/EC.Message.csproj", "CoreApplication/EC.Message/"]
RUN dotnet restore "NotificationService/EC.NotificationService/EC.NotificationService/EC.NotificationService.csproj"

COPY ["NotificationService/EC.NotificationService/EC.NotificationService/", "NotificationService/EC.NotificationService/EC.NotificationService/"]
COPY ["CoreApplication/EC.Message/", "CoreApplication/EC.Message/"]

WORKDIR "/src/NotificationService/EC.NotificationService/EC.NotificationService"
RUN dotnet build "EC.NotificationService.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "EC.NotificationService.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EC.NotificationService.dll"]