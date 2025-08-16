#!/bin/bash

# Run script for Dual N-Back Trainer
# Starts both the Blazor WebAssembly frontend and ASP.NET Core backend

set -e  # Exit on any error

echo "🚀 Starting Dual N-Back Trainer..."
echo ""

# Function to print colored output
print_status() {
    echo -e "\033[1;34m$1\033[0m"
}

print_success() {
    echo -e "\033[1;32m$1\033[0m"
}

print_error() {
    echo -e "\033[1;31m$1\033[0m"
}

print_warning() {
    echo -e "\033[1;33m$1\033[0m"
}

# Get the script directory
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

# Function to cleanup background processes on exit
cleanup() {
    print_warning "🛑 Shutting down servers..."
    if [[ -n $BACKEND_PID ]]; then
        kill $BACKEND_PID 2>/dev/null || true
        print_status "Backend server stopped"
    fi
    if [[ -n $FRONTEND_PID ]]; then
        kill $FRONTEND_PID 2>/dev/null || true
        print_status "Frontend server stopped"
    fi
    exit 0
}

# Set up signal handlers
trap cleanup SIGINT SIGTERM

print_status "Starting Backend API server..."
cd "$SCRIPT_DIR/DualNBackTrainer.Server"

# Start backend in background
dotnet run --urls "http://localhost:5000" > backend.log 2>&1 &
BACKEND_PID=$!

# Wait a moment for backend to start
sleep 3

# Check if backend started successfully
if kill -0 $BACKEND_PID 2>/dev/null; then
    print_success "✅ Backend API running on http://localhost:5000"
else
    print_error "❌ Failed to start backend API"
    exit 1
fi

echo ""
print_status "Starting Frontend server..."
cd "$SCRIPT_DIR/DualNBackTrainer"

# Start frontend in background
dotnet run --urls "http://localhost:5112" > frontend.log 2>&1 &
FRONTEND_PID=$!

# Wait a moment for frontend to start
sleep 3

# Check if frontend started successfully
if kill -0 $FRONTEND_PID 2>/dev/null; then
    print_success "✅ Frontend running on http://localhost:5112"
else
    print_error "❌ Failed to start frontend"
    kill $BACKEND_PID 2>/dev/null || true
    exit 1
fi

echo ""
print_success "🎉 Both servers are running!"
echo ""
print_status "📱 Frontend:  http://localhost:5112"
print_status "🔧 Backend:   http://localhost:5000"
print_status "📚 API Docs:  http://localhost:5000/swagger"
echo ""
print_warning "Press Ctrl+C to stop both servers"
echo ""

# Wait for both processes
wait $BACKEND_PID $FRONTEND_PID