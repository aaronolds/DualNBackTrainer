#!/bin/bash

# Build script for Dual N-Back Trainer
# Builds both the Blazor WebAssembly frontend and ASP.NET Core backend

set -e  # Exit on any error

echo "🔨 Building Dual N-Back Trainer Projects..."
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

# Get the script directory
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

# Build the backend API
print_status "Building Backend API (ASP.NET Core)..."
cd "$SCRIPT_DIR/DualNBackTrainer.Server"

if dotnet build; then
    print_success "✅ Backend build completed successfully"
else
    print_error "❌ Backend build failed"
    exit 1
fi

echo ""

# Build the frontend
print_status "Building Frontend (Blazor WebAssembly)..."
cd "$SCRIPT_DIR/DualNBackTrainer"

if dotnet build; then
    print_success "✅ Frontend build completed successfully"
else
    print_error "❌ Frontend build failed"
    exit 1
fi

echo ""
print_success "🎉 All projects built successfully!"
print_status "Use './run.sh' to start both servers"