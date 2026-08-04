# VS Code Unified Debugging Guide (Frontend & Backend)

This guide details how to configure **VS Code** to debug both the **Angular Frontend** and the **.NET 9 Backend** simultaneously. 

By setting up these configurations, you can debug C# code (with breakpoints in controllers/services) and TypeScript code (with breakpoints inside Angular components) directly within VS Code.

---

## 1. VS Code Configuration Files

These files are located in the **`.vscode/`** folder at the root of your workspace:

### A. Launch Configuration: `.vscode/launch.json`
This file defines the debugging profiles. It includes:
1.  **`.NET Core Launch (web)`**: Compiles and launches the C# backend.
2.  **`Angular Debug (Chrome)`**: Launches a Google Chrome instance attached to your Angular dev server for UI debugging.
3.  **`Debug Both (FE + BE)`**: A compound task that starts both debuggers simultaneously.

```json
{
    "version": "0.2.0",
    "configurations": [
        {
            "name": ".NET Core Launch (web)",
            "type": "coreclr",
            "request": "launch",
            "preLaunchTask": "build-backend",
            "program": "${workspaceFolder}/BE/bin/Debug/net9.0/BE.dll",
            "args": [],
            "cwd": "${workspaceFolder}/BE",
            "stopAtEntry": false,
            "serverReadyAction": {
                "action": "openExternally",
                "pattern": "\\bNow listening on:\\s+(https?://\\S+)"
            },
            "env": {
                "ASPNETCORE_ENVIRONMENT": "Development"
            }
        },
        {
            "name": "Angular Debug (Chrome)",
            "type": "chrome",
            "request": "launch",
            "url": "http://localhost:4200",
            "webRoot": "${workspaceFolder}/FE/ang21"
        }
    ],
    "compounds": [
        {
            "name": "Debug Both (FE + BE)",
            "configurations": [
                ".NET Core Launch (web)",
                "Angular Debug (Chrome)"
            ]
        }
    ]
}
```

### B. Tasks Definition: `.vscode/tasks.json`
This file defines automated build tasks. It includes a `build-backend` task that compiles your C# files before starting the backend debugger.

```json
{
    "version": "2.0.0",
    "tasks": [
        {
            "label": "build-backend",
            "command": "dotnet",
            "type": "process",
            "args": [
                "build",
                "${workspaceFolder}/BE/BE.csproj",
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
1.  Click the **Run and Debug** icon on the left sidebar (or press `Cmd + Shift + D` on macOS).
2.  In the dropdown menu at the top of the side panel, select **`Debug Both (FE + BE)`**.
3.  Click the **Green Play Button** (or press **`F5`**).
4.  VS Code will:
    *   Build the .NET 9 backend and start it on `http://localhost:5198`.
    *   Open a new Chrome window showing your Angular app (`http://localhost:4200`).

Now, you can step through C# controller actions and Angular TypeScript components in the same workspace!
