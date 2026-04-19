# AGENTS.md - Enfon.Core Project Guidelines

## Project Overview

This is an ASP.NET Core 2.1 warehouse management system (WMS) project with the following structure:

```
EnfonCoreBS.sln
├── Enfon_Web/           # Main web application (ASP.NET Core 2.1)
├── Enfon.Common/       # Common utilities and helpers
├── Enfon.EntityDataModel/  # EF Core entities and DbContext
├── Enfon.Wms.Bussiness.Helper/  # Business logic helpers
└── Enfon.Wms.General.SysHelper/ # System helpers (users, roles, etc.)
```

## Build & Test Commands

### Build the entire solution
```bash
dotnet build EnfonCoreBS.sln
```

### Build a specific project
```bash
dotnet build Enfon_Web/Enfon_Web.csproj
```

### Clean and rebuild
```bash
dotnet clean EnfonCoreBS.sln
dotnet build EnfonCoreBS.sln --no-incremental
```

### Run the web application
```bash
cd Enfon_Web
dotnet run
```

### Restore dependencies
```bash
dotnet restore EnfonCoreBS.sln
```

### Note
This project does not have a dedicated test project. Manual testing or integration testing via the web interface is currently used.

## Code Style Guidelines

### 1. Naming Conventions

**Classes & Methods**: PascalCase
```csharp
public class UserHelper
{
    public SYS_USER SelectByUserNo(string userNo)
}
```

**Private fields**: underscore prefix with camelCase (observed in controllers)
```csharp
private DBEntities _dbContext;
private IUserHelper _userHelper;
```

**Database entities**: UPPER_SNAKE_CASE (legacy database convention)
```csharp
public class SYS_USER
{
    public string USERNO { get; set; }
    public string LOGONID { get; set; }
    public string NAME { get; set; }
}
```

**Interfaces**: I + PascalCase
```csharp
public interface IUserHelper
public interface IDbValue
```

### 2. File Organization

**Namespace hierarchy follows folder structure**:
```csharp
namespace Enfon.Wms.General.SysHelper
namespace Enfon.EntityDataModel.DBContext
namespace Enfon_Web.Controllers
```

**One class per file** - File name matches class name

### 3. Import Order

Group imports by source:
1. System namespaces (`using System;`, `using System.Collections.Generic;`)
2. Third-party packages (`using Microsoft.EntityFrameworkCore;`, `using Newtonsoft.Json;`)
3. Project references (`using Enfon.EntityDataModel;`, `using Enfon.General.SysHelper;`)

```csharp
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Enfon.EntityDataModel;
using Enfon.General.SysHelper;
```

### 4. XML Documentation

Use XML documentation comments for public-facing types and methods:
```csharp
/// <summary>
/// 用户登录
/// </summary>
/// <param name="logonId">登陆ID</param>
/// <param name="loginpwd">登陆密码</param>
/// <returns></returns>
public UserInfo SelectByLogon(string logonId, string loginpwd)
```

### 5. Error Handling

Use try-catch blocks with `ReturnMessage` for user-facing operations:
```csharp
try
{
    _dbContext.SaveChanges();
    return new ReturnMessage(true, "保存成功！");
}
catch (Exception ex)
{
    return new ReturnMessage(false, ex.Message);
}
```

### 6. ReturnMessage Pattern

Use the `ReturnMessage` struct for operation results:
```csharp
public struct ReturnMessage
{
    public bool isSuccess;
    public String Messgaes;
}
```

### 7. Dependency Injection

Register services in `Startup.cs` using extension methods:
```csharp
services.AddScoped<IUserHelper, UserHelper>();
services.AddScoped<IDbValue, DbValue>();
```

Inject via constructor:
```csharp
public SysUserController(IDbValue dbValue, DBEntities dbContext, IUserHelper userHelper)
{
    _dbValue = dbValue;
    _dbContext = dbContext;
    _userHelper = userHelper;
}
```

### 8. Async/Await

Use async methods for I/O operations:
```csharp
public async Task<IActionResult> BatchAddUser()
{
    using (var stream = new FileStream(filePath, FileMode.Create))
    {
        await oFile.CopyToAsync(stream);
    }
}
```

### 9. Controller Patterns

Controllers inherit from `BaseController<ViewModel>`:
```csharp
[Authorize]
public class SysUserController : BaseController<ViewModel>
{
    // Override standard CRUD methods: Index, Query, Add, Edit, Delete
}
```

Use `[Authorize]` attribute for protected controllers.

### 10. Database Entity Conventions

**Primary keys**: Define in `OnModelCreating`:
```csharp
modelBuilder.Entity<SYS_USER>()
    .HasKey(e => e.USERNO);
```

**Composite keys**:
```csharp
modelBuilder.Entity<EFWCS_CONTROLLER>()
    .HasKey(e => new { e.WAREHOUSE_ID, e.CONTROLLER_ID });
```

### 11. Configuration

Use `IOptions<T>` pattern for configuration:
```csharp
services.Configure<AppSettings>(Configuration.GetSection("AppSettings"));
```

Inject via constructor:
```csharp
public SysUserController(IOptionsMonitor<AppSettings> appSettings)
{
    _appSettings = appSettings.CurrentValue;
}
```

### 12. JSON Serialization

Configure in `Startup.cs`:
```csharp
services.AddMvc().AddJsonOptions(options =>
{
    options.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
});
```

### 13. Casing for JSON

Properties in JSON requests use camelCase. Use `JsonConvert.DeserializeObject<T>()` for deserialization.

## Key Technologies

- **Framework**: ASP.NET Core 2.1
- **ORM**: Entity Framework Core 2.1
- **Database**: MySQL (Pomelo.EntityFrameworkCore.MySql)
- **Auth**: Cookie Authentication
- **Serialization**: Newtonsoft.Json 11.0.2
- **Excel**: NPOI

## Project-Specific Patterns

1. **ViewModel pattern**: Use `ViewModel` base class with `JsonModel1` for JSON data transfer
2. **Helper classes**: Business logic encapsulated in `*Helper` classes with interfaces
3. **Sequence numbers**: Use `IDbValue.GetSeqNum()` for primary key generation
4. **Caching**: Use `IMemoryCache` for frequently accessed data
5. **Logging**: Use `ILogger<T>` for application logging
