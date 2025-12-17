FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["src/FileStoringService/FileStoringService.csproj", "src/FileStoringService/"]
COPY ["src/ApplicationContracts/ApplicationContracts.csproj", "src/ApplicationContracts/"]
RUN dotnet restore "src/FileStoringService/FileStoringService.csproj"
COPY . .
RUN dotnet publish "src/FileStoringService/FileStoringService.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "FileStoringService.dll"]
