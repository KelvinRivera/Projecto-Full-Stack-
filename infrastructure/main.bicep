// CEMS candidate infrastructure: Windows Free F1 App Service + Azure SQL free-offer database.
// Targets an existing, pre-approved resource group. Not yet validated against a real subscription:
// run `az deployment group validate` and `what-if` (cems-provision-azure.yml) before any apply.
//
// Deliberately omitted: paid monitoring, private endpoints, broad SQL firewall rules, and app settings.
// App settings (ASPNETCORE_ENVIRONMENT, ConnectionStrings__DefaultConnection) are set separately in
// App Service, because declaring siteConfig.appSettings here would overwrite them on every reapply.

param location string = resourceGroup().location
param appName string
param sqlServerName string
param sqlAdminName string
@secure()
param sqlAdminPassword string
param databaseName string = 'cemsdb'

@description('Windows .NET runtime for App Service, e.g. v8.0 for the current net8.0 target.')
param windowsRuntime string

resource plan 'Microsoft.Web/serverfarms@2023-12-01' = {
  name: '${appName}-plan'
  location: location
  sku: {
    name: 'F1'
    tier: 'Free'
  }
  properties: {
    reserved: false
  }
}

resource app 'Microsoft.Web/sites@2023-12-01' = {
  name: appName
  location: location
  properties: {
    serverFarmId: plan.id
    httpsOnly: true
    siteConfig: {
      netFrameworkVersion: windowsRuntime
      minTlsVersion: '1.2'
      ftpsState: 'Disabled'
      alwaysOn: false
      use32BitWorkerProcess: true
    }
  }
}

resource sql 'Microsoft.Sql/servers@2023-08-01' = {
  name: sqlServerName
  location: location
  properties: {
    administratorLogin: sqlAdminName
    administratorLoginPassword: sqlAdminPassword
    minimalTlsVersion: '1.2'
    publicNetworkAccess: 'Enabled'
  }
}

resource db 'Microsoft.Sql/servers/databases@2024-05-01-preview' = {
  parent: sql
  name: databaseName
  location: location
  sku: {
    name: 'GP_S_Gen5'
    tier: 'GeneralPurpose'
    capacity: 2
  }
  properties: {
    useFreeLimit: true
    freeLimitExhaustionBehavior: 'AutoPause'
    minCapacity: json('0.5')
    autoPauseDelay: 60
    maxSizeBytes: 34359738368
    requestedBackupStorageRedundancy: 'Local'
  }
}

output webAppName string = app.name
output sqlHost string = sql.properties.fullyQualifiedDomainName
output databaseNameResult string = db.name
