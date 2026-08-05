# Zwigy - Food Delivery & Wine Dining Platform

Welcome to **Zwigy**, a Zomato/Swiggy-style multi-portal food delivery application built using a premium **Crimson/Wine Red** theme.

The application features a **.NET 9 Web API** backend connected to a local SQL Server, secured via **JWT Access/Refresh Tokens**, and an **Angular 21** frontend containing distinct dashboards for four user roles: **Admins**, **Hotels**, **Customers**, and **Delivery Partners**.

---

## 1. Seeded Test Credentials

During database initialization, Zwigy automatically seeds test accounts:

| Role | Username (Email) | Password | Portal Capabilities |
| :--- | :--- | :--- | :--- |
| **Admin** | `admin@zwigy.com` | `ZwigyAdmin99!` | Approves/rejects hotel registrations, views global restaurant lists. |
| **Hotel (Owner)** | `owner@bistro.com` | `BistroOwner99!` | Manages menus, adds/deletes dishes, accepts and prepares customer orders. |
| **User (Customer)** | `customer@gmail.com` | `Customer99!` | Browses approved restaurants, adds dishes to cart, places orders. |
| **Delivery Partner** | `rider@delivery.com` | `Rider99!` | Toggles online availability, claims pending orders, ships/completes deliveries. |

---

## 2. Prerequisites & Database Setup

### A. Run SQL Server in Docker
On your local machine, run the SQL Server container (M-series Mac supported via Rosetta virtualization):

```bash
docker run --hostname=a5ab51a5a378 \
  --user=mssql \
  --env=ACCEPT_EULA=Y \
  --env=SA_PASSWORD=Makm922001@! \
  --network=bridge \
  -p 1433:1433 \
  -d mcr.microsoft.com/mssql/server:2025-latest
```

### B. Database Connection Details
To connect to the database manually using **Azure Data Studio**:
*   **Server name**: `localhost`
*   **Port**: `1433`
*   **Authentication type**: `SQL Login`
*   **User name**: `sa`
*   **Password**: `Makm922001@!`
*   **Database name**: `ZwigyDb` (created automatically on backend start)
*   **Trust server certificate**: Checked / Enabled

---

## 3. Run the Backend (.NET 9)

The backend features a clean **3-layer architecture** (Controllers, Services, Repositories) utilizing **EF Core Code-First**.

1.  Navigate to the `BE/` directory:
    ```bash
    cd BE
    ```
2.  Start the Web API:
    ```bash
    export PATH="/usr/local/share/dotnet:$PATH"
    dotnet run
    ```
3.  **API URL**: `http://localhost:5198`
4.  **Swagger UI**: Test endpoints and authorization tokens at `http://localhost:5198/swagger/index.html`.

---

## 4. Run the Frontend (Angular 21)

The frontend features a responsive wine-red layout, dynamic route guarding, a functional JWT auto-refresh interceptor (5-minute expiry), and a reusable data table grid component.

1.  Navigate to the `FE/ang21/` directory:
    ```bash
    cd FE/ang21
    ```
2.  Select Node.js 21 and start the development server:
    ```bash
    . "$HOME/.nvm/nvm.sh"
    nvm use 21.7.3
    npm run start
    ```
3.  **Frontend URL**: Navigate your browser to `http://localhost:4200/` to open the Zwigy login screen.

---

## 5. Unified Debugging in VS Code

A pre-configured workspace debug setup is included under `.vscode/`.

1.  Open the root folder `Angular_dotnet_demo` in VS Code.
2.  Set breakpoints in your C# controller files (e.g. `BE/Controllers/AuthController.cs`) and Angular TypeScript files (e.g. `FE/ang21/src/app/components/login/login.component.ts`).
3.  Start your Angular server (`npm run start`) in your terminal.
4.  Open the **Run and Debug** panel in VS Code (`Cmd + Shift + D` on Mac), select **`Debug Both (FE + BE)`**, and press **`F5`**.

Detailed debug configurations can be viewed in **[vscode_setup.md](file:///Users/meet/Documents/Nilima/Angular_dotnet_demo/vscode_setup.md)**.

---

## 6. Troubleshooting

### Port 5198 Already In Use
If the backend fails to start because port `5198` is locked by a lingering background process, run this command in your terminal to free it:

```bash
kill -9 $(lsof -t -i:5198) 2>/dev/null || echo "No process found on port 5198"
```