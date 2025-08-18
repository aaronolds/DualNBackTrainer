using './main.bicep'

// Application Configuration
param appName = 'dualnback'
param environment = 'dev'
param location = 'East US'

// App Service Configuration
param appServicePlanSku = 'F1' // Free tier for development

// SQL Database Configuration
param sqlDatabaseSku = 'Basic'
param sqlAdminLogin = 'dualnbackadmin'
param sqlAdminPassword = '' // Will be provided via secure parameter during deployment