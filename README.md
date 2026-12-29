[![](https://img.shields.io/nuget/v/soenneker.equibles.httpclients.svg?style=for-the-badge)](https://www.nuget.org/packages/soenneker.equibles.httpclients/)
[![](https://img.shields.io/github/actions/workflow/status/soenneker/soenneker.equibles.httpclients/publish-package.yml?style=for-the-badge)](https://github.com/soenneker/soenneker.equibles.httpclients/actions/workflows/publish-package.yml)
[![](https://img.shields.io/nuget/dt/soenneker.equibles.httpclients.svg?style=for-the-badge)](https://www.nuget.org/packages/soenneker.equibles.httpclients/)

# ![](https://user-images.githubusercontent.com/4441470/224455560-91ed3ee7-f510-4041-a8d2-3fc093025112.png) Soenneker.Equibles.HttpClients
### A cached HTTP client for the Equibles market data API.

## Installation

```
dotnet add package Soenneker.Equibles.HttpClients
```

## Usage

Set `Equibles:ApiKey` through a secret provider or the `Equibles__ApiKey` environment variable. Supply the key without the bearer prefix.

```csharp
services.AddEquiblesOpenApiHttpClientAsSingleton();
```

Inject `IEquiblesOpenApiHttpClient`. The service owns the shared client and adds the bearer header. Only send requests to trusted Equibles endpoints.

```csharp
var client = await httpClient.Get(cancellationToken);
using var response = await client.GetAsync("v1/market/status", cancellationToken);
response.EnsureSuccessStatusCode();
```
