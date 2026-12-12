# SandevLibrary

**Reusable .NET library for database access, security, cryptography, HTTP communication, file processing, and common application utilities.**

[![NuGet](https://img.shields.io/nuget/v/SandevLibrary.svg)](https://www.nuget.org/packages/SandevLibrary/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/SandevLibrary.svg)](https://www.nuget.org/packages/SandevLibrary/)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-8%20%7C%2010%20%7C%2011-512BD4)](https://dotnet.microsoft.com/)

**Package:** `SandevLibrary`  
**Current package version:** `2.10.0`  
**Author:** Irsan Iskandar  
**Company:** Irsan.Dev  
**Repository:** <https://github.com/IrsanIskandar/SandevLibrary>

---

## Overview

SandevLibrary is a reusable .NET class library that brings commonly used application components into one package. It is intended to reduce repetitive implementation work and provide shared utilities for .NET applications.

The project includes components for:

- Entity Framework Core and database access.
- Dapper and micro-ORM utilities.
- Security algorithms and cryptographic operations.
- HTTP client extensions and REST communication.
- File, spreadsheet, and document-related utilities.
- General extensions, helpers, attributes, and string utilities.

The library targets multiple .NET versions from a single project. Some dependencies are selected conditionally according to the target framework.

## Supported target frameworks

| Target framework | EF Core dependency line | Notes |
|---|---:|---|
| .NET 8 (`net8.0`) | EF Core 8.x | Build target |
| .NET 10 (`net10.0`) | EF Core 10.x | Build target |
| .NET 11 (`net11.0`) | EF Core 11.x | Build target |

> **Runtime lifecycle:** Targeting a framework in the project does not itself mean that Microsoft still provides servicing for that runtime. Check the [official .NET support policy](https://dotnet.microsoft.com/platform/support/policy) when selecting a production runtime. As of December 2026, .NET 10 is LTS and .NET 11 is STS. .NET 8 reached end of support in November 2026.

## Installation

Install the package from NuGet:

```bash
dotnet add package SandevLibrary
```

Or add a package reference to your project:

```xml
<ItemGroup>
    <PackageReference Include="SandevLibrary" Version="2.10.0" />
</ItemGroup>
```

Use a package version compatible with the release you intend to consume.

## Modules

The repository is organized into reusable modules. The exact available classes and APIs are defined by the source code shipped with each package version.

### Database and ORM

**Entity Framework Core**

The project references Entity Framework Core packages conditionally for each target framework:

- `net8.0` uses EF Core 8.x.
- `net10.0` uses EF Core 10.x.
- `net11.0` uses EF Core 11.x.

The EF Core references include the core, SQL Server, relational, and design packages. The design package is marked as a private asset.

**Dapper and Micro ORM**

The project references Dapper and includes a `MicroORM` module for database-oriented reusable components.

Related package:
- `Dapper`

### Security and cryptography

The `SecurityAlgorithm` module contains cryptographic and security-related implementations. The repository source includes classes for algorithms such as:

- AES and AES-GCM
- Argon2
- BCrypt
- Blowfish
- DES and TripleDES
- HMAC-SHA
- RC2 and RC4
- Rijndael
- ROT13
- Twofish

Use password-specific hashing for password storage. Do not use reversible encryption (for example, AES) to store user passwords.

For password storage, use a password hashing algorithm such as Argon2id or BCrypt, with a unique cryptographically random salt for each password. Follow the API and configuration documented for the exact SandevLibrary version being used.

### HTTP and REST

The project includes an `HttpClientExtensions` module and references:

- RestSharp
- Polly

These dependencies support HTTP/REST-related functionality and resilience workflows implemented by the library.

### Files, spreadsheets, and documents

The project includes a `FilesExtensions` module and references:

- NPOI
- Newtonsoft.Json

The project also contains an `Asset` directory. Runtime assets and native dependencies may have platform-specific requirements; validate the publish output for the operating system and deployment model of your application.

### General utilities

The repository also contains the following modules:

- `Attributes`
- `Extensions`
- `SandevHelpers`
- `StringUtils`

Refer to the source code and XML documentation for the public types and methods available in each module.

## Package dependencies

The project file currently declares the following package dependencies:

| Package | Purpose in project |
|---|---|
| `Dapper` | Micro ORM / data access |
| `Microsoft.Data.SqlClient` | SQL Server connectivity |
| `Microsoft.EntityFrameworkCore` | EF Core, selected by target framework |
| `Microsoft.EntityFrameworkCore.SqlServer` | EF Core SQL Server provider |
| `Microsoft.EntityFrameworkCore.Relational` | EF Core relational components |
| `Microsoft.EntityFrameworkCore.Design` | EF Core design-time tooling |
| `BCrypt.Net-Next` | BCrypt password hashing |
| `Konscious.Security.Cryptography.Argon2` | Argon2 implementation |
| `TopSecret.Cryptography.Argon2` | Argon2 implementation |
| `Newtonsoft.Json` | JSON serialization |
| `NPOI` | Spreadsheet/document processing |
| `Polly` | Resilience and transient-fault handling |
| `RestSharp` | HTTP/REST client |

Package versions are managed in the `.csproj` file. The project currently uses floating major-version ranges (for example, `8.*` or `114.*`); restore may therefore resolve newer compatible package versions within those ranges.

## Target-framework-specific dependencies

Entity Framework Core is selected using conditional `ItemGroup` entries in the project file. This keeps the EF Core major version aligned with the target framework:

```xml
<ItemGroup Condition="'$(TargetFramework)' == 'net8.0'">
    <!-- EF Core 8 packages -->
</ItemGroup>

<ItemGroup Condition="'$(TargetFramework)' == 'net10.0'">
    <!-- EF Core 10 packages -->
</ItemGroup>

<ItemGroup Condition="'$(TargetFramework)' == 'net11.0'">
    <!-- EF Core 11 packages -->
</ItemGroup>
```

When adding another target framework in the future, review all framework-specific dependencies and validate the package with that SDK.

## Build from source

Prerequisites:

- A .NET SDK capable of targeting the frameworks you intend to build.
- Access to the NuGet feeds required by the project.
- The repository's referenced local assemblies and runtime assets, where applicable.

Restore and build:

```bash
dotnet restore
dotnet build -c Release
```

Run tests if a test project is available in the repository:

```bash
dotnet test -c Release
```

## Create a NuGet package

The project enables package generation during build. You can also create the package explicitly:

```bash
dotnet pack -c Release
```

The generated `.nupkg` and symbol `.snupkg` files are normally placed under the project's `bin/Release` output directory for the relevant target framework/package configuration.

Before publishing, verify:

1. All target frameworks build successfully.
2. The package contains `README.md` at the package root.
3. All required runtime assets are included in the package or delivered through NuGet dependencies.
4. No local machine-specific assembly paths are required by consumers.
5. Public APIs have XML documentation where appropriate.
6. Unit tests and integration tests pass on each supported target framework.

## Important packaging notes

The current project file contains direct assembly references whose `HintPath` values point to a local `PublishLibrary` directory. These references are machine-specific unless the referenced DLLs are included and packaged deliberately.

A successful build on the development machine does not guarantee that consumers can restore and use those assemblies from the NuGet package. Review the package contents and test installation in a clean sample project or CI environment.

The project also references two Argon2 NuGet packages. Confirm which implementation is used by each source file and remove an unused dependency if it is not required. Keeping only the necessary implementation reduces dependency ambiguity and package size.

## Versioning

SandevLibrary follows the package version declared in the project file.

Current version:

```text
2.10.0
```

Update the package, assembly, and file versions according to the release changes before publishing a new NuGet version. Consider using Semantic Versioning:

- **MAJOR** — incompatible public API changes.
- **MINOR** — backward-compatible functionality.
- **PATCH** — backward-compatible fixes.

## License

SandevLibrary is distributed under the [MIT License](LICENSE).

## Author

**Irsan Iskandar**  
**Irsan.Dev**

- GitHub: <https://github.com/IrsanIskandar>
- Repository: <https://github.com/IrsanIskandar/SandevLibrary>

---

*For the definitive list of supported classes, method signatures, and behavior, refer to the source code and XML documentation for the exact SandevLibrary package version installed in your application.*
