# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy file csproj và restore dependencies
COPY ["StudentManagementAPI.csproj", "./"]
RUN dotnet restore "StudentManagementAPI.csproj"

# Copy toàn bộ source code còn lại
COPY . .
RUN dotnet publish "StudentManagementAPI.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime (Chạy thật)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "StudentManagementAPI.dll"]