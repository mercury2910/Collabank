# First stage: build the application
FROM mcr.microsoft.com/dotnet/sdk:5.0 AS build
WORKDIR /source

# Copy the rest of the source files
COPY . .

# Publish the application
RUN dotnet publish src/GSOFTcore.gAMSPro.Web.Host/GSOFTcore.gAMSPro.Web.Host.csproj -c release -o /app

# Second stage: create the runtime image
FROM mcr.microsoft.com/dotnet/aspnet:5.0 AS runtime
WORKDIR /app/backend

# Copy the published application from the build stage
COPY --from=build /app .

# Set the ASPNETCORE environment variable
ENV ASPNETCORE_ENVIRONMENT=Staging

ENTRYPOINT ["dotnet", "GSOFTcore.gAMSPro.Web.Host.dll"]