# QuickStart Folder

This folder contains a minimal example project that demonstrates how to consume the **Vienna** NuGet package.

## Purpose

Unlike the other examples in the `examples/` directory which use local project references for development, this QuickStart project:

- ✅ Uses the **published Vienna NuGet package** from nuget.org
- ✅ Shows how end-users would consume Vienna in their projects
- ✅ Serves as a reference for getting started quickly
- ✅ Demonstrates all major Vienna SDK features

## What's Inside

```
QuickStart/
└── Vienna.QuickStart/
    ├── Program.cs          # Complete working examples
    ├── README.md           # Usage instructions
    ├── .gitignore          # Git ignore rules
    └── Vienna.QuickStart.csproj  # Uses Vienna NuGet package
```

## Quick Start

```bash
# Navigate to the QuickStart project
cd examples/QuickStart/Vienna.QuickStart

# Set your API key
export CAPTIVATE_API_KEY='your-api-key-here'

# Run the demo
dotnet run
```

## What You'll See

The demo includes three complete examples:

1. **Basic API Connection** - Connect to Captivate Chat API
2. **Conversation Management** - Create and manage conversations
3. **Multi-Tenant Support** - Handle multiple API keys/tenants

## Package Information

- **Package Name**: Vienna
- **NuGet URL**: https://www.nuget.org/packages/Vienna/
- **Version**: 1.0.0
- **Target Framework**: .NET 9.0

## Installation in Your Own Projects

```bash
dotnet add package Vienna
```

Then use it in your code:

```csharp
using Vienna.Services;
using Vienna.Configuration;

var api = await CaptivateChatApi.CreateAsync(
    "your-api-key",
    EnvironmentMode.Development
);
```

## Differences from Other Examples

| Feature | QuickStart | Vienna.Examples |
|---------|-----------|-----------------|
| Package Source | NuGet.org | Local Project Reference |
| Purpose | User demonstration | Development/Testing |
| Scope | Essential features | Comprehensive examples |
| Updates | Follows published versions | Follows local changes |

## For Developers

If you're working on the Vienna SDK itself, use the `Vienna.Examples` project instead, which references the local Vienna project and includes comprehensive tests and examples.

This QuickStart project is primarily for:
- Testing the published package
- Providing user-facing documentation
- Verifying the end-user experience
