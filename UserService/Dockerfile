# Этап сборки
FROM mcr.microsoft.com/dotnet/sdk:9.0.200 AS build

WORKDIR /src

# Копируем sln и csproj файлы
COPY UserService/UserService.sln ./
COPY UserService/UserService/UserService.csproj ./UserService/
COPY UserService/UserService.Abstractions/UserService.Abstractions.csproj ./UserService.Abstractions/
COPY UserService/UserService.Buisness/UserService.Buisness.csproj ./UserService.Buisness/
COPY UserService/UserService.Core/UserService.Core.csproj ./UserService.Core/
COPY UserService/UserService.DataBase/UserService.DataBase.csproj ./UserService.DataBase/
COPY UserService/UserService.Repositories/UserService.Repositories.csproj ./UserService.Repositories/
COPY SharedModels/ ../SharedModels/    


# Восстанавливаем зависимости
RUN dotnet restore "UserService.sln"

# Копируем остальные файлы
COPY . .
 
# Публикуем релизную сборку
WORKDIR /src/UserService
RUN dotnet publish -c Release -o /app/publish

# Этап рантайма
FROM mcr.microsoft.com/dotnet/aspnet:9.0.2 AS final
WORKDIR /app
COPY --from=build /app/publish ./

# Документируем порты
EXPOSE 8080
EXPOSE 8081

# Указываем, на каких портах слушать
ENV ASPNETCORE_URLS=http://+:8080;

ENTRYPOINT ["dotnet", "UserService.dll"]
