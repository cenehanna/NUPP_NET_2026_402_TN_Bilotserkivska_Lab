FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["Zoo.REST/Zoo.REST.csproj", "Zoo.REST/"]
COPY ["Zoo.Common/Zoo.Common.csproj", "Zoo.Common/"]
COPY ["Zoo.Infrastructure/Zoo.Infrastructure.csproj", "Zoo.Infrastructure/"]
RUN dotnet restore "Zoo.REST/Zoo.REST.csproj"

COPY . .
RUN dotnet publish "Zoo.REST/Zoo.REST.csproj" --configuration Release --output /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
RUN mkdir -p /app/keys && chown -R app:app /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER app

ENTRYPOINT ["dotnet", "Zoo.REST.dll"]
