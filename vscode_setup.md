# VS Code Unified Debugging Guide (Frontend & Backend)

This guide details how to configure **VS Code** to debug both the **Angular Frontend** and the **.NET 9 Backend** simultaneously. 

By setting up these configurations, you can debug C# code (with breakpoints in controllers/services) and TypeScript code (with breakpoints inside Angular components) directly within VS Code.

---

## 1. VS Code Configuration Files

These files are located in the **`BE/.vscode/`** folder and are used when you open the **`BE`** folder directly in VS Code:

### A. Launch Configuration: `BE/.vscode/launch.json`
This file defines the debugging profiles. It only configures the backend debugging:
1.  **`.NET Core Launch (web)`**: Compiles and launches the C# backend.

```json
{
    "version": "0.2.0",
    "configurations": [
        {
            "name": ".NET Core Launch (web)",
            "type": "coreclr",
            "request": "launch",
            "preLaunchTask": "build",
            "program": "${workspaceFolder}/bin/Debug/net9.0/BE.dll",
            "args": [],
            "cwd": "${workspaceFolder}",
            "stopAtEntry": false,
            "serverReadyAction": {
                "action": "openExternally",
                "pattern": "\\bNow listening on:\\s+(https?://\\S+)"
            },
            "env": {
                "ASPNETCORE_ENVIRONMENT": "Development"
            }
        }
    ]
}
```

### B. Tasks Definition: `BE/.vscode/tasks.json`
This file defines automated build tasks. It includes a `build` task that compiles your C# project before starting the backend debugger.

```json
{
    "version": "2.0.0",
    "tasks": [
        {
            "label": "build",
            "command": "/usr/local/share/dotnet/dotnet",
            "type": "shell",
            "args": [
                "build",
                "${workspaceFolder}/BE.csproj",
                "/property:GenerateFullPaths=true",
                "/consoleloggerparameters:NoSummary"
            ],
            "problemMatcher": "$msCompile"
        }
    ]
}
```


---

## 2. Prerequisites in VS Code
To use these debugging tools, install the following extensions inside VS Code:
1.  **C# Dev Kit** (by Microsoft) — Enables .NET 9 compilation and debugging.
2.  **Debugger for Chrome** (built into modern VS Code) — Allows attaching breakpoints to TypeScript files.

---

## 3. How to Debug Step-by-Step

### Step 1: Start the Angular Dev Server manually
Since the Chrome debugger attaches to the running Angular server, you must start the frontend first:
1.  Open your terminal in `FE/ang21`.
2.  Run:
    ```bash
    npm run start
    ```
3.  Ensure the server starts up on **`http://localhost:4200`**.

### Step 2: Set your Breakpoints in VS Code
*   **For the Backend (C#)**: Open `BE/Controllers/TasksController.cs` and click in the margin to the left of the line numbers to set a red dot.
*   **For the Frontend (TypeScript)**: Open `FE/ang21/src/app/components/task-board/task-board.component.ts` and set a breakpoint inside `onEdit` or `changeStatus`.

### Step 3: Run the Debugger
1.  Open the **`BE`** folder directly in VS Code.
2.  Click the **Run and Debug** icon on the left sidebar (or press `Cmd + Shift + D` on macOS).
3.  In the dropdown menu at the top of the side panel, select **`.NET Core Launch (web)`**.
4.  Click the **Green Play Button** (or press **`F5`**).
5.  VS Code will build the .NET 9 backend and start it on `http://localhost:5198`.

Now, you can debug your C# controller actions and services while running the Angular application separately!

---

## 4. Troubleshooting

### A. Error: `The terminal process failed to launch: Path to shell executable "dotnet" does not exist`
This happens when VS Code cannot locate the `dotnet` CLI command in its default environment paths.

**Solutions:**
1. **Verify `tasks.json` uses the absolute path:**
   In `BE/.vscode/tasks.json`, verify that the `"command"` field points to the absolute path:
   ```json
   "command": "/usr/local/share/dotnet/dotnet"
   ```
2. **Add .NET to your shell's profile:**
   Add `/usr/local/share/dotnet` to your system `PATH` in your `~/.zshrc` or `~/.bash_profile`:
   ```bash
   export PATH="/usr/local/share/dotnet:$PATH"
   ```

### B. Error: `System.IO.IOException: Failed to bind to address http://127.0.0.1:5198: address already in use`
This happens when a previously run backend process didn't terminate correctly and is still listening on port `5198`.

**Solutions:**
1. **Find and kill the process using the port:**
   Run the following command in your terminal to find the Process ID (PID) using port `5198`:
   ```bash
   lsof -i :5198
   ```
   This will output a line similar to:
   ```text
   COMMAND   PID USER   FD   TYPE             DEVICE SIZE/OFF NODE NAME
   BE      26745 meet  314u  IPv4  0xe810137258f7485      0t0  TCP localhost:5198 (LISTEN)
   ```
2. **Terminate the process:**
   Use the `PID` from the output above (e.g., `26745`) and run:
   ```bash
   kill -9 <PID>
   ```
   After running this, the port will be freed and you can run or debug the backend again.
