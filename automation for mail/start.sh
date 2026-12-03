#!/bin/bash
# ==============================================================
# MailFlow Automator - Start Script for Backend & Frontend
# ==============================================================

echo "=========================================================="
echo " Starting MailFlow Email Automation System"
echo " Backend: ASP.NET Core Web API (http://localhost:5210)"
echo " Frontend: Angular 17+ (http://localhost:4200)"
echo "=========================================================="

# Check and kill any leftover processes on ports 5210 or 4200
lsof -ti:5210 | xargs kill -9 2>/dev/null
lsof -ti:4200 | xargs kill -9 2>/dev/null

# 1. Start Backend in background
echo "-> Starting .NET Backend API on http://localhost:5210..."
cd backend
dotnet run --urls "http://localhost:5210" &
BACKEND_PID=$!
cd ..

# 2. Wait for backend to be ready
echo "-> Waiting for backend to initialize..."
sleep 3

# 3. Start Frontend
echo "-> Starting Angular Frontend on http://localhost:4200..."
cd frontend
npm start &
FRONTEND_PID=$!
cd ..

echo ""
echo "=========================================================="
echo " Application is running!"
echo " - Web UI:  http://localhost:4200"
echo " - API:     http://localhost:5210/api/health"
echo " Press Ctrl+C in this terminal to stop both servers."
echo "=========================================================="

trap "kill $BACKEND_PID $FRONTEND_PID 2>/dev/null; exit" SIGINT SIGTERM EXIT
wait
