# STEP 1: Use .NET SDK image to build the app
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copy everything into the container
COPY . .

# Build and publish the project to the 'out' folder
RUN dotnet publish -c Release -o out

# STEP 2: Use .NET ASP.NET Runtime image to run the app
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Copy the published output from the build step
COPY --from=build /app/out .

# Expose default port
EXPOSE 80

# Start the app using the generated DLL
ENTRYPOINT ["dotnet", "Crumbella.dll"]
