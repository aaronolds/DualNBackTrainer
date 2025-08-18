#!/bin/bash

# Azure Bicep Deployment Script for DualNBackTrainer
# This script deploys the infrastructure for the development environment

set -e  # Exit on any error

# Configuration
RESOURCE_GROUP_NAME="rg-dualnback-dev"
LOCATION="East US"
BICEP_FILE="./main.bicep"
PARAMETERS_FILE="./dev.bicepparam"

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

# Function to print colored output
print_status() {
    echo -e "${GREEN}[INFO]${NC} $1"
}

print_warning() {
    echo -e "${YELLOW}[WARNING]${NC} $1"
}

print_error() {
    echo -e "${RED}[ERROR]${NC} $1"
}

# Check if Azure CLI is installed
if ! command -v az &> /dev/null; then
    print_error "Azure CLI is not installed. Please install it first."
    print_error "Visit: https://docs.microsoft.com/en-us/cli/azure/install-azure-cli"
    exit 1
fi

# Check if Bicep CLI is installed
if ! command -v az bicep &> /dev/null; then
    print_warning "Bicep CLI extension not found. Installing..."
    az bicep install
fi

# Login check
print_status "Checking Azure login status..."
if ! az account show &> /dev/null; then
    print_warning "Not logged into Azure. Please login..."
    az login
fi

# Display current subscription
CURRENT_SUBSCRIPTION=$(az account show --query "name" -o tsv)
print_status "Current subscription: $CURRENT_SUBSCRIPTION"

# Confirm deployment
echo
read -p "Do you want to proceed with deployment to '$RESOURCE_GROUP_NAME' in '$LOCATION'? (y/N): " -n 1 -r
echo
if [[ ! $REPLY =~ ^[Yy]$ ]]; then
    print_warning "Deployment cancelled by user."
    exit 0
fi

# Prompt for SQL Admin Password
echo
read -s -p "Enter SQL Server administrator password (min 8 chars, must include uppercase, lowercase, number, and special char): " SQL_PASSWORD
echo

if [ ${#SQL_PASSWORD} -lt 8 ]; then
    print_error "Password must be at least 8 characters long."
    exit 1
fi

# Create resource group if it doesn't exist
print_status "Creating/updating resource group '$RESOURCE_GROUP_NAME'..."
az group create \
    --name "$RESOURCE_GROUP_NAME" \
    --location "$LOCATION" \
    --output table

# Validate Bicep template
print_status "Validating Bicep template..."
az deployment group validate \
    --resource-group "$RESOURCE_GROUP_NAME" \
    --parameters "$PARAMETERS_FILE" \
    --parameters sqlAdminPassword="$SQL_PASSWORD" \
    --template-file "$BICEP_FILE"

if [ $? -ne 0 ]; then
    print_error "Template validation failed. Please check your Bicep template."
    exit 1
fi

print_status "Template validation successful!"

# Deploy infrastructure
print_status "Deploying infrastructure... This may take 5-10 minutes."
DEPLOYMENT_OUTPUT=$(az deployment group create \
    --resource-group "$RESOURCE_GROUP_NAME" \
    --parameters "$PARAMETERS_FILE" \
    --parameters sqlAdminPassword="$SQL_PASSWORD" \
    --template-file "$BICEP_FILE" \
    --output json)

if [ $? -ne 0 ]; then
    print_error "Deployment failed!"
    exit 1
fi

# Extract outputs
print_status "Deployment successful! Extracting outputs..."
APP_SERVICE_URL=$(echo $DEPLOYMENT_OUTPUT | jq -r '.properties.outputs.appServiceUrl.value')
STATIC_WEB_APP_URL=$(echo $DEPLOYMENT_OUTPUT | jq -r '.properties.outputs.staticWebAppUrl.value')
SQL_SERVER_FQDN=$(echo $DEPLOYMENT_OUTPUT | jq -r '.properties.outputs.sqlServerFqdn.value')
SQL_DATABASE_NAME=$(echo $DEPLOYMENT_OUTPUT | jq -r '.properties.outputs.sqlDatabaseName.value')
STATIC_WEB_APP_NAME=$(echo $DEPLOYMENT_OUTPUT | jq -r '.properties.outputs.staticWebAppName.value')
APP_SERVICE_NAME=$(echo $DEPLOYMENT_OUTPUT | jq -r '.properties.outputs.appServiceName.value')
DEPLOYMENT_TOKEN=$(echo $DEPLOYMENT_OUTPUT | jq -r '.properties.outputs.deploymentToken.value')

# Display deployment results
echo
print_status "🚀 Deployment Complete!"
echo "==============================================="
echo "App Service URL:      $APP_SERVICE_URL"
echo "Static Web App URL:   $STATIC_WEB_APP_URL"
echo "SQL Server FQDN:      $SQL_SERVER_FQDN"
echo "SQL Database Name:    $SQL_DATABASE_NAME"
echo "Static Web App Name:  $STATIC_WEB_APP_NAME"
echo "App Service Name:     $APP_SERVICE_NAME"
echo "==============================================="

# Save deployment information
DEPLOYMENT_INFO_FILE="deployment-info.json"
cat > "$DEPLOYMENT_INFO_FILE" << EOF
{
  "resourceGroup": "$RESOURCE_GROUP_NAME",
  "location": "$LOCATION",
  "appServiceUrl": "$APP_SERVICE_URL",
  "staticWebAppUrl": "$STATIC_WEB_APP_URL",
  "sqlServerFqdn": "$SQL_SERVER_FQDN",
  "sqlDatabaseName": "$SQL_DATABASE_NAME",
  "staticWebAppName": "$STATIC_WEB_APP_NAME",
  "appServiceName": "$APP_SERVICE_NAME",
  "deploymentToken": "$DEPLOYMENT_TOKEN",
  "deploymentDate": "$(date -u +%Y-%m-%dT%H:%M:%SZ)"
}
EOF

print_status "Deployment information saved to '$DEPLOYMENT_INFO_FILE'"

# Next steps
echo
print_status "Next Steps:"
echo "1. Configure GitHub Actions with the deployment token for Static Web App"
echo "2. Update your application configuration to use the new Azure resources"
echo "3. Run Entity Framework migrations against the Azure SQL Database"
echo "4. Deploy your application code to the Azure resources"

# Clear password from memory
unset SQL_PASSWORD

print_status "Script completed successfully!"