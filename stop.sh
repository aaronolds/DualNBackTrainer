#!/bin/bash

# Stop script for Dual N-Back Trainer
# Stops any running instances of the frontend and backend servers

echo "🛑 Stopping Dual N-Back Trainer servers..."

# Function to print colored output
print_status() {
    echo -e "\033[1;34m$1\033[0m"
}

print_success() {
    echo -e "\033[1;32m$1\033[0m"
}

# Kill any dotnet processes running on our ports
echo "Checking for running servers..."

# Find and kill processes on port 5000 (backend)
BACKEND_PID=$(lsof -ti:5000 2>/dev/null)
if [[ -n $BACKEND_PID ]]; then
    kill $BACKEND_PID
    print_success "✅ Backend server stopped (port 5000)"
else
    print_status "ℹ️  No backend server running on port 5000"
fi

# Find and kill processes on port 5112 (frontend)
FRONTEND_PID=$(lsof -ti:5112 2>/dev/null)
if [[ -n $FRONTEND_PID ]]; then
    kill $FRONTEND_PID
    print_success "✅ Frontend server stopped (port 5112)"
else
    print_status "ℹ️  No frontend server running on port 5112"
fi

# Also kill any dotnet run processes in our directories
pkill -f "dotnet run.*DualNBackTrainer" 2>/dev/null || true

echo ""
print_success "🎉 All servers stopped!"