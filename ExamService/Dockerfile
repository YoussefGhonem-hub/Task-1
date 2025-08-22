# ---------- Build stage ----------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj files first (context MUST be the solution root)
COPY ExamService/ExamService.csproj ExamService/
COPY ExamService.Application/ExamService.Application.csproj ExamService.Application/
COPY ExamService.Domain/ExamService.Domain.csproj ExamService.Domain/
COPY ExamService.Infrastructure/ExamService.Infrastructure.csproj ExamService.Infrastructure/

# Restore
RUN dotnet restore ./ExamService/ExamService.csproj

# Copy the rest of the source
COPY . .

# Publish the web project
WORKDIR /src/ExamService
RUN dotnet publish -c Release -o /app /p:UseAppHost=false

# ---------- Runtime stage ----------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
# Enable Swagger by default in the container
ENV ASPNETCORE_URLS=http://+:8080 \
    Swagger__Enabled=true
COPY --from=build /app ./
ENTRYPOINT ["dotnet", "ExamService.dll"]
