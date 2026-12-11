#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
BACKEND_DIR="$ROOT_DIR/backend"
FRONTEND_DIR="$ROOT_DIR/frontend"
PIDS=()

cleanup() {
  echo ""
  echo "Stopping all FinDavos services..."
  for pid in "${PIDS[@]:-}"; do
    if kill -0 "$pid" 2>/dev/null; then
      kill "$pid" 2>/dev/null || true
    fi
  done
  wait 2>/dev/null || true
  echo "All services stopped."
}

trap cleanup EXIT INT TERM

echo "Starting FinDavos backend microservices..."

dotnet run --no-build --project "$BACKEND_DIR/services/Identity/FinDavos.Identity.API" --urls "http://localhost:5101" &
PIDS+=($!)

dotnet run --no-build --project "$BACKEND_DIR/services/Reporting/FinDavos.Reporting.API" --urls "http://localhost:5102" &
PIDS+=($!)

dotnet run --no-build --project "$BACKEND_DIR/services/Data/FinDavos.Data.API" --urls "http://localhost:5103" &
PIDS+=($!)

dotnet run --no-build --project "$BACKEND_DIR/services/AI/FinDavos.AI.API" --urls "http://localhost:5104" &
PIDS+=($!)

dotnet run --no-build --project "$BACKEND_DIR/gateway/FinDavos.Gateway" --urls "http://localhost:5100" &
PIDS+=($!)

if [[ "${1:-}" == "--with-frontend" ]]; then
  echo "Starting Angular frontend on http://localhost:4200..."
  if [ -d "$HOME/.nvm/versions/node/v24.18.1/bin" ]; then
    export PATH="$HOME/.nvm/versions/node/v24.18.1/bin:$PATH"
  fi
  (cd "$FRONTEND_DIR" && npm start) &
  PIDS+=($!)
fi

echo ""
echo "FinDavos services are running:"
echo "  - API Gateway:       http://localhost:5100"
echo "  - Identity Service:  http://localhost:5101/swagger"
echo "  - Reporting Service: http://localhost:5102/swagger"
echo "  - Data Service:      http://localhost:5103/swagger"
echo "  - AI Service:        http://localhost:5104/swagger"
if [[ "${1:-}" == "--with-frontend" ]]; then
  echo "  - Angular Frontend:  http://localhost:4200"
fi
echo ""
echo "Press Ctrl+C to stop all services."

wait
