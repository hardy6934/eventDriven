# Этап сборки
FROM mcr.microsoft.com/dotnet/sdk:9.0.200 AS build

WORKDIR /src

# Копируем sln и csproj файлы
COPY AuthenticationService/AuthenticationService.sln ./ 
COPY AuthenticationService/AuthenticationService/AuthenticationService.csproj ./AuthenticationService/ 
COPY AuthenticationService/AuthenticationService.Buisness/AuthenticationService.Buisness.csproj ./AuthenticationService.Buisness/ 
COPY AuthenticationService/AuthenticationService.Core/AuthenticationService.Core.csproj ./AuthenticationService.Core/ 
COPY AuthenticationService/AuthenticationService.CQS/AuthenticationService.CQS.csproj ./AuthenticationService.CQS/ 
COPY AuthenticationService/AuthenticationService.DataBase/AuthenticationService.DataBase.csproj ./AuthenticationService.DataBase/ 
COPY SharedModels/ ../SharedModels/  

# Восстанавливаем зависимости
RUN dotnet restore  "AuthenticationService.sln"

# Копируем остальные файлы
COPY . .
 
# Публикуем релизную сборку
WORKDIR /src/AuthenticationService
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

ENTRYPOINT ["dotnet", "AuthenticationService.dll"]
