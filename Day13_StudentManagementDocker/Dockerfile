FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["StudentManagement.slnx", "./"]
COPY ["StudentManagement.Domain/StudentManagement.Domain.csproj", "StudentManagement.Domain/"]
COPY ["StudentManagement.Application/StudentManagement.Application.csproj", "StudentManagement.Application/"]
COPY ["StudentManagement.Infrastructure/StudentManagement.Infrastructure.csproj", "StudentManagement.Infrastructure/"]
COPY ["StudentManagement.Api/StudentManagement.Api.csproj", "StudentManagement.Api/"]
COPY ["StudentManagement.UnitTests/StudentManagement.UnitTests.csproj", "StudentManagement.UnitTests/"]

RUN dotnet restore "StudentManagement.Api/StudentManagement.Api.csproj"

COPY . .
WORKDIR "/src/StudentManagement.Api"
RUN dotnet publish "StudentManagement.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

USER $APP_UID

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "StudentManagement.Api.dll"]
