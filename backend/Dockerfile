FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY dotnet-tools.json ./
COPY TodoList.Api/TodoList.Api.csproj TodoList.Api/
RUN dotnet tool restore && dotnet restore TodoList.Api
COPY TodoList.Api TodoList.Api
RUN dotnet build TodoList.Api -c Release --no-restore

# Aplica as migrations e termina.
FROM build AS migracoes
CMD ["dotnet", "ef", "database", "update", "--project", "TodoList.Api", "--configuration", "Release", "--no-build"]

FROM build AS publicacao
RUN dotnet publish TodoList.Api -c Release --no-build -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS api
WORKDIR /app
COPY --from=publicacao /app .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "TodoList.Api.dll"]
