# Infrastructure as Code - DualNBackTrainer

This directory contains Azure Bicep templates and deployment scripts for the DualNBackTrainer application infrastructure.

## Architecture

The infrastructure deploys the following Azure resources:

- **Static Web App**: Hosts the Blazor WebAssembly frontend
- **App Service**: Runs the ASP.NET Core Web API backend
- **App Service Plan**: Provides compute resources for the App Service (Free tier for development)
- **Azure SQL Server**: Database server instance
- **Azure SQL Database**: Stores game statistics and user settings
- **Storage Account**: For potential future use with Static Web Apps

## Files

- `main.bicep`: Main Bicep template defining all Azure resources
- `dev.bicepparam`: Development environment parameters
- `deploy.sh`: Deployment script for infrastructure provisioning
- `deployment-info.json`: Generated file containing deployment outputs (created after deployment)

## Prerequisites

1. **Azure CLI**: Install from [Microsoft Docs](https://docs.microsoft.com/en-us/cli/azure/install-azure-cli)
2. **Bicep CLI**: Will be installed automatically by the deployment script
3. **Azure Subscription**: Active subscription with appropriate permissions
4. **jq**: JSON processor (install via `brew install jq` on macOS)

## Deployment

### Development Environment

1. Navigate to the infrastructure directory:
   ```bash
   cd infrastructure
   ```

2. Run the deployment script:
   ```bash
   ./deploy.sh
   ```

3. Follow the prompts:
   - Confirm the deployment details
   - Enter a strong SQL Server administrator password
   - Wait for deployment completion (5-10 minutes)

### Manual Deployment

Alternatively, you can deploy manually using Azure CLI:

```bash
# Create resource group
az group create --name "rg-dualnback-dev" --location "East US"

# Deploy infrastructure
az deployment group create \
  --resource-group "rg-dualnback-dev" \
  --template-file main.bicep \
  --parameters dev.bicepparam \
  --parameters sqlAdminPassword="YourStrongPassword123!"
```

## Configuration

### Environment Parameters

The `dev.bicepparam` file contains development-specific settings:

- **App Name**: `dualnback` (used as resource name prefix)
- **Environment**: `dev`
- **Location**: `East US`
- **App Service Plan SKU**: `F1` (Free tier)
- **SQL Database SKU**: `Basic`

### Resource Naming Convention

Resources follow the naming pattern: `{appName}-{environment}-{resourceType}`

Examples:
- Resource Group: `rg-dualnback-dev`
- App Service: `dualnback-dev-api`
- Static Web App: `dualnback-dev-web`
- SQL Server: `dualnback-dev-sql`

## Post-Deployment

After successful deployment, you'll receive:

1. **App Service URL**: Backend API endpoint
2. **Static Web App URL**: Frontend application URL
3. **SQL Server FQDN**: Database server connection string
4. **Deployment Token**: For GitHub Actions Static Web App deployment

## Security Considerations

### Development Environment

- Uses Free/Basic tiers for cost optimization
- SQL Server accessible from Azure services only
- HTTPS enforced on all web resources
- CORS configured for frontend-backend communication

### Production Considerations

For production deployment:
1. Update SKUs to appropriate production tiers
2. Configure custom domains and SSL certificates
3. Implement Azure Key Vault for secrets management
4. Set up Azure Monitor and Application Insights
5. Configure backup and disaster recovery
6. Implement network security groups and private endpoints

## Troubleshooting

### Common Issues

1. **Deployment Fails**: Check Azure CLI login status and subscription permissions
2. **SQL Password Requirements**: Must be 8+ characters with uppercase, lowercase, number, and special character
3. **Resource Name Conflicts**: Resource names must be globally unique (especially Storage Account)
4. **Quota Limits**: Free tier has limitations on number of resources per subscription

### Useful Commands

```bash
# Check deployment status
az deployment group show --resource-group "rg-dualnback-dev" --name "main"

# List deployed resources
az resource list --resource-group "rg-dualnback-dev" --output table

# Delete resource group (cleanup)
az group delete --name "rg-dualnback-dev" --yes
```

## Next Steps

1. **Configure GitHub Actions**: Use the deployment token for CI/CD
2. **Database Migration**: Run Entity Framework migrations against Azure SQL
3. **Application Configuration**: Update connection strings and API URLs
4. **Testing**: Verify end-to-end functionality on Azure

## Cost Optimization

The development configuration uses:
- **App Service Plan**: F1 (Free) - $0/month
- **Static Web App**: Free tier - $0/month
- **Azure SQL Database**: Basic tier - ~$5/month
- **Storage Account**: Standard LRS - ~$1/month

Total estimated cost: **~$6/month** for development environment.