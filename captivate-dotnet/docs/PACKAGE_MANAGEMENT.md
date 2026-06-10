# Central Package Management (CPM)

This solution uses MSBuild's **Central Package Management (CPM)** feature to manage NuGet package versions in one place.

## Structure

### Directory.Build.props
- Contains common properties for all projects
- Defines target framework, language version, nullable reference types
- Sets common NuGet package metadata
- Configures build settings (documentation generation, warning handling)

### Directory.Packages.props
- Centralizes all NuGet package versions
- Enables `ManagePackageVersionsCentrally`
- Separates runtime and test dependencies
- Single source of truth for package versions

## How It Works

1. **Directory.Build.props** is automatically imported by all projects in the directory tree
2. **Directory.Packages.props** manages versions when `ManagePackageVersionsCentrally` is enabled
3. Individual projects reference packages **without version numbers**
4. Versions are resolved from the central `Directory.Packages.props`

## Project Files

### SDK Project (Vienna.csproj)
```xml
<ItemGroup>
  <!-- Vienna 1.1.0+ uses .NET 10.0 built-in libraries -->
  <!-- No external runtime dependencies required -->
</ItemGroup>
```

### Examples Project (Vienna.Examples.csproj)
```xml
<PropertyGroup>
  <OutputType>Exe</OutputType>
  <!-- Other properties inherited from Directory.Build.props -->
</PropertyGroup>
```

## Benefits

✅ **Single Source of Truth** - All versions in one file  
✅ **Consistency** - Same package versions across all projects  
✅ **Easier Updates** - Update version once, applies everywhere  
✅ **Reduced Duplication** - Common properties defined once  
✅ **Better Maintenance** - Clear separation of concerns  

## Adding New Packages

### 1. Add version to Directory.Packages.props:
```xml
<ItemGroup Label="Runtime Dependencies">
  <PackageVersion Include="Newtonsoft.Json" Version="13.0.3" />
</ItemGroup>
```

### 2. Reference in project (without version):
```xml
<ItemGroup>
  <PackageReference Include="Newtonsoft.Json" />
</ItemGroup>
```

## Updating Package Versions

Simply update the version in `Directory.Packages.props`:

```xml
<!-- Before -->
<PackageVersion Include="System.Text.Json" Version="9.0.0" />

<!-- After -->
<PackageVersion Include="System.Text.Json" Version="9.0.1" />
```

Then restore:
```bash
dotnet restore
```

## Package Categories

### Runtime Dependencies
Vienna 1.1.0+ has **zero external runtime dependencies** thanks to .NET 10.0 LTS which includes:
- System.Net.WebSockets (built-in)
- System.Text.Json (built-in)

### Test Dependencies
- xunit (2.9.2)
- xunit.runner.visualstudio (2.8.2)
- coverlet.collector (6.0.2)
- Moq (4.20.72)
- FluentAssertions (6.12.1)
- Microsoft.NET.Test.Sdk (17.11.1)

## Common Properties

All projects inherit:
- **TargetFramework**: net10.0 (LTS)
- **ImplicitUsings**: Enabled
- **Nullable**: Enabled
- **LangVersion**: Latest
- **GenerateDocumentationFile**: true (with CS1591 warnings suppressed)

## Build Commands

```bash
# Restore packages
dotnet restore

# Build solution
dotnet build

# Build release
dotnet build -c Release

# Create NuGet package
dotnet pack -c Release
```

## References

- [Central Package Management (CPM)](https://learn.microsoft.com/en-us/nuget/consume-packages/central-package-management)
- [Directory.Build.props](https://learn.microsoft.com/en-us/visualstudio/msbuild/customize-by-directory)
- [MSBuild Property Evaluation](https://learn.microsoft.com/en-us/visualstudio/msbuild/property-functions)
