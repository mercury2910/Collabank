# Collateral Backend

This repository contains the backend code for the Collateral project. Here are the steps to set up the project for development, set up the database, and deploy the project.

## Setting Up the Repository for Development

1. **Adjust Connection Strings:** Update the `ConnectionStrings` in the `appsettings.json` file to match your database settings.

2. **Set Environment Variable:** Modify the `ASPNETCORE_ENVIRONMENT` variable to match your development stage. This could be `Development`, `Staging`, or `Production`.

## Setting Up the Database

1. **Connect to SQL Server Management Studio:** Use the following credentials to connect to your local SQL Server Management Studio:
    - Server Name: `localhost`
    - User: `sa`
    - Password: `123654` (This can be changed according to your setup)

2. **Import Data Layer:** Import the data layer from the provided `.bac` file.

3. **Alternative Setup with TablePlus:** You can also set up the database using TablePlus. The host in this case would be your IP address.

## Deploying the Project

1. **Install Docker:** If not already installed, download and install Docker from the official website.

2. **Run Docker Compose:** Navigate to the project directory in your terminal and run the following command to start the project:
    ```
    docker-compose --env-file ../.env -f docker-compose.yml up
    ```

Please refer to the official documentation for each tool if you encounter any issues during the setup process.
