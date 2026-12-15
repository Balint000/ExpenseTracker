FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["expense-tracker-backend/expense-tracker-backend.csproj", "expense-tracker-backend/"]
RUN dotnet restore "expense-tracker-backend/expense-tracker-backend.csproj"
COPY . .
WORKDIR "/src/expense-tracker-backend"
RUN dotnet build "./expense-tracker-backend.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./expense-tracker-backend.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "expense-tracker-backend.dll"]
