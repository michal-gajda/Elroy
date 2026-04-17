# Elroy

```powershell
dotnet new wpf --framework net10.0 --output src/Desktop --name Elroy.Desktop
dotnet new wpflib --framework net10.0 --output src/Views --name Elroy.Views
dotnet new classlib --framework net10.0 --output src/ViewModels --name Elroy.ViewModels
dotnet add src/ViewModels package CommunityToolkit.Mvvm
```

```powershell
dotnet new classlib --framework net10.0 --output src/Domain --name Elroy.Domain
dotnet new classlib --framework net10.0 --output src/Application --name Elroy.Application
dotnet new classlib --framework net10.0 --output src/Infrastructure --name Elroy.Infrastructure
```

```powershell
dotnet add src/Desktop package Microsoft.Extensions.Configuration
dotnet add src/Desktop package Microsoft.Extensions.Configuration.CommandLine
dotnet add src/Desktop package Microsoft.Extensions.Configuration.EnvironmentVariables
dotnet add src/Desktop package Microsoft.Extensions.Configuration.FileExtensions
dotnet add src/Desktop package Microsoft.Extensions.Configuration.Json
dotnet add src/Desktop package Microsoft.Extensions.Configuration.UserSecrets
dotnet add src/Desktop package Microsoft.Extensions.DependencyInjection
dotnet add src/Desktop package Microsoft.Extensions.Logging
```
