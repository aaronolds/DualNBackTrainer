#!/bin/bash

# Bicep Template Validation Script
# This script validates the Bicep template without deploying resources

set -e

# Configuration
BICEP_FILE="./main.bicep"
PARAMETERS_FILE="./dev.bicepparam"
TEMP_RG_NAME="temp-validation-rg-$(date +%s)"

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m'

print_status() {
    echo -e "${GREEN}[INFO]${NC} $1"
}

print_warning() {
    echo -e "${YELLOW}[WARNING]${NC} $1"
}

print_error() {
    echo -e "${RED}[ERROR]${NC} $1"
}

# Check prerequisites
print_status "Checking prerequisites..."

if ! command -v az &> /dev/null; then
    print_error "Azure CLI is not installed."
    exit 1
fi

if ! az account show &> /dev/null; then
    print_error "Not logged into Azure. Run 'az login' first."
    exit 1
fi

# Install Bicep if needed
if ! az bicep version &> /dev/null; then
    print_warning "Installing Bicep CLI..."
    az bicep install
fi

print_status "Prerequisites check completed."

# Validate Bicep syntax
print_status "Validating Bicep syntax..."
az bicep build --file "$BICEP_FILE" --stdout > /dev/null

if [ $? -eq 0 ]; then
    print_status "✅ Bicep syntax validation passed."
else
    print_error "❌ Bicep syntax validation failed."
    exit 1
fi

# Create temporary resource group for validation
print_status "Creating temporary resource group for validation..."
az group create --name "$TEMP_RG_NAME" --location "East US" --output none

# Validate deployment (what-if analysis)
print_status "Running deployment validation (what-if analysis)..."
az deployment group validate \
    --resource-group "$TEMP_RG_NAME" \
    --template-file "$BICEP_FILE" \
    --parameters "$PARAMETERS_FILE" \
    --parameters sqlAdminPassword="TempPassword123!" \
    --output table

VALIDATION_RESULT=$?

# What-if analysis
print_status "Running what-if analysis..."
az deployment group what-if \
    --resource-group "$TEMP_RG_NAME" \
    --template-file "$BICEP_FILE" \
    --parameters "$PARAMETERS_FILE" \
    --parameters sqlAdminPassword="TempPassword123!"

# Cleanup temporary resource group
print_status "Cleaning up temporary resource group..."
az group delete --name "$TEMP_RG_NAME" --yes --no-wait

# Results
if [ $VALIDATION_RESULT -eq 0 ]; then
    print_status "✅ Template validation completed successfully!"
    print_status "The template is ready for deployment."
    echo
    print_status "To deploy the infrastructure, run:"
    echo "  ./deploy.sh"
else
    print_error "❌ Template validation failed!"
    print_error "Please fix the issues before deploying."
    exit 1
fi