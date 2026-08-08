# Geomancer

基于 .NET 8 Blazor Server 的周易文化内容站原型，当前包含首页展示、文章分类和 EF Core 数据模型。

## 运行

```powershell
dotnet run --project .\Geomancer.Web\Geomancer.Web.csproj
```

默认开发地址：

- https://localhost:7017
- http://localhost:5257

项目默认使用 LocalDB 连接 `GeomancerDb`，连接配置位于 `Geomancer.Web/appsettings.json`。

## 构建

```powershell
dotnet build .\Geomancer.Web\Geomancer.Web.csproj
```

