# SolarFlow - Task Management Application

**SolarFlow** is a modern task management application featuring a high-performance **Angular frontend** connected to an auto-migrated **.NET 9 Web API backend** backed by **Microsoft SQL Server**.

---

## 1. Prerequisites

Before running the application, make sure you have the following installed on your machine:
*   **Docker Desktop** (with Rosetta emulation enabled for Apple Silicon M-series Macs)
*   **.NET 9.0 SDK** (ARM64 installer for M-series Macs)
*   **Node.js (v21.7.3)** (managed via NVM)

---

## 2. Command for Access NVM
To ensure you are using the correct Node.js version in your terminal, run:

```bash
. "$HOME/.nvm/nvm.sh"
nvm use 21.7.3
```

---

## 3. Database Setup (SQL Server via Docker)

Start the Microsoft SQL Server 2025 container by running this command in your Terminal:

```bash
docker run --name sql_server_container \
  -e "ACCEPT_EULA=Y" \
  -e "MSSQL_SA_PASSWORD=Makm922001@!" \
  -p 1433:1433 \
  --platform linux/amd64 \
  -d mcr.microsoft.com/mssql/server:2025-latest
```

### How to Connect via Azure Data Studio
To connect to your database using the **Azure Data Studio** connection dialog, enter the following values:

1.  **Server name**: Type `localhost`
2.  **Port**: Leave it as `1433`
3.  **Trust server certificate**: **Check this box** (it is currently unchecked; you must check it).
4.  **Authentication type**: Leave it as `SQL Login`
5.  **User name**: Type `sa`
6.  **Password**: Type `Makm922001@!`
7.  **Encrypt**: Leave it as `Mandatory` (or change to `Optional` if you have trouble, but checking *Trust server certificate* makes `Mandatory` work).
8.  **Save Password**: You can check this box so you don't have to type it again.

Once filled, click the **Connect** button at the bottom!

---

## 4. Run the Backend Project (.NET 9 Web API)

The backend features a 3-layer architecture (Controllers -> Services -> Repositories) using EF Core Code-First. On startup, it automatically applies database migrations and seeds mock tasks.

You can run the backend via the command line or open the solution file `BE/BE.sln` directly in your IDE (Visual Studio, Rider, or VS Code):

### A. Run via Command Line
1.  Navigate to the repository root directory.
2.  Execute the following command to run the backend API:

```bash
export PATH="/usr/local/share/dotnet:$PATH"
dotnet run --project BE/BE.csproj
```

### B. Run/Open in IDE
*   Open the solution file **`BE/BE.sln`** inside your IDE (e.g. Visual Studio, Rider, or VS Code).
*   You can run, build, or debug the project directly.

*   The backend will bootstrap, connect to the SQL Server container, run migrations, and start listening on: **`http://localhost:5198`**.
*   **Swagger API Documentation**: You can view the endpoint schema and test API requests directly at **`http://localhost:5198/swagger/index.html`**.

---

## 5. Run the Frontend Project (Angular 21)

The frontend features a responsive Kanban Board styled with a premium Solar Orange theme.

1.  Navigate to the Angular frontend directory:
    ```bash
    cd FE/ang21
    ```
2.  Load Node.js via NVM and launch the development server:
    ```bash
    . "$HOME/.nvm/nvm.sh"
    nvm use 21.7.3
    npm run start
    ```
*   The frontend will build and serve local files at: **`http://localhost:4200/`**.
*   It communicates dynamically with the running backend at `http://localhost:5198/api`.

---

## 6. Troubleshooting

### Port 5198 Already In Use
If the backend fails to start because port `5198` is locked by an orphaned background process, run this command in your terminal to free it:

```bash
kill -9 $(lsof -t -i:5198) 2>/dev/null || echo "No process found on port 5198"
```

---

## 7. Unified VS Code Debugging Guide
To learn how to run both the frontend and backend debuggers simultaneously inside VS Code (allowing you to place breakpoints in both your C# API controllers and Angular TypeScript components), refer to the detailed guide: **[vscode_setup.md](file:///Users/meet/Documents/Nilima/Angular_dotnet_demo/vscode_setup.md)**.