targetScope = 'resourceGroup'

@description('Azure region for deployed resources.')
param location string = resourceGroup().location

@description('Name of the Azure Container Registry.')
param acrName string

@description('Name of the container image inside ACR.')
param imageName string = 'paymentscrud'

@description('Image tag to deploy.')
param imageTag string = 'latest'

@description('Container App name.')
param containerAppName string = 'paymentscrud-app'

@description('Container Apps Environment name.')
param containerAppEnvironmentName string = 'paymentscrud-env'

@description('Log Analytics workspace name.')
param logAnalyticsName string = 'paymentscrud-law'

@description('The SQL Server connection string to use at runtime.')
@secure()
param defaultConnectionString string

var acrSku = 'Basic'

resource logAnalytics 'Microsoft.OperationalInsights/workspaces@2023-09-01' = {
  name: logAnalyticsName
  location: location
  properties: {
	retentionInDays: 30
	sku: {
	  name: 'PerGB2018'
	}
	features: {
	  searchVersion: 1
	}
  }
}

resource environment 'Microsoft.App/managedEnvironments@2024-03-01' = {
  name: containerAppEnvironmentName
  location: location
  properties: {
	appLogsConfiguration: {
	  destination: 'log-analytics'
	  logAnalyticsConfiguration: {
		customerId: logAnalytics.properties.customerId
		sharedKey: logAnalytics.listKeys().primarySharedKey
	  }
	}
  }
}

resource acr 'Microsoft.ContainerRegistry/registries@2023-07-01' = {
  name: acrName
  location: location
  sku: {
	name: acrSku
  }
  properties: {
	adminUserEnabled: false
  }
}

resource containerApp 'Microsoft.App/containerApps@2024-03-01' = {
  name: containerAppName
  location: location
  identity: {
	type: 'SystemAssigned'
  }
  properties: {
	managedEnvironmentId: environment.id
	configuration: {
	  ingress: {
		external: true
		targetPort: 8080
		transport: 'auto'
	  }
	  registries: [
		{
		  server: acr.properties.loginServer
		  identity: 'system'
		}
	  ]
	  secrets: [
		{
		  name: 'db-connection'
		  value: defaultConnectionString
		}
	  ]
	}
	template: {
	  containers: [
		{
		  name: 'paymentscrud'
		  image: '${acr.properties.loginServer}/${imageName}:${imageTag}'
		  env: [
			{
			  name: 'ASPNETCORE_ENVIRONMENT'
			  value: 'Production'
			}
			{
			  name: 'ConnectionStrings__DefaultConnection'
			  secretRef: 'db-connection'
			}
		  ]
		  resources: {
			cpu: json('0.5')
			memory: '1Gi'
		  }
		}
	  ]
	  scale: {
		minReplicas: 1
		maxReplicas: 3
	  }
	}
  }
  dependsOn: [
	environment
	acr
  ]
}

resource acrPullRoleAssignment 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(acr.id, containerApp.id, 'AcrPull')
  scope: acr
  properties: {
	roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', '7f951dda-4ed3-4680-a7ca-43fe172d538d')
	principalId: containerApp.identity.principalId
	principalType: 'ServicePrincipal'
  }
}

output containerAppUrl string = 'https://${containerApp.name}.${environment.properties.defaultDomain}'
output acrLoginServer string = acr.properties.loginServer
output resourceGroupName string = resourceGroup().name
output containerAppName string = containerApp.name
output acrName string = acr.name
