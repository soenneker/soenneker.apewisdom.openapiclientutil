[![](https://img.shields.io/nuget/v/soenneker.apewisdom.openapiclientutil.svg?style=for-the-badge)](https://www.nuget.org/packages/soenneker.apewisdom.openapiclientutil/)

Register `services.AddApeWisdomOpenApiClientUtilAsSingleton()` and inject `IApeWisdomOpenApiClientUtil`.

```csharp
var client = await clientUtil.Get(token);
var page = await client.Filter["all-stocks"].Page[2].GetAsync(cancellationToken: token);
```
