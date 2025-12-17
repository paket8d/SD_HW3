FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["src/FileAnalysisService/FileAnalysisService.csproj", "src/FileAnalysisService/"]
COPY ["src/ApplicationContracts/ApplicationContracts.csproj", "src/ApplicationContracts/"]
RUN dotnet restore "src/FileAnalysisService/FileAnalysisService.csproj"
COPY . .
RUN dotnet publish "src/FileAnalysisService/FileAnalysisService.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "FileAnalysisService.dll"]

