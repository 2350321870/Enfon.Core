# AGENTS.md - Enfon.Core Project Guidelines

## Project Overview

This is an ASP.NET Core 2.1 warehouse management system (WMS) project with a layered architecture design. The system provides comprehensive warehouse management functionality including basic data management, business operations, scheduling management, report statistics, and system management.

### Solution Structure

```
EnfonCoreBS.sln
├── Enfon_Web/           # Main web application (ASP.NET Core 2.1 MVC)
│   ├── Controllers/     # MVC controllers (CRUD operations, business logic)
│   ├── Models/          # View models and data transfer objects
│   ├── Views/           # Razor views (UI pages)
│   ├── wwwroot/         # Static files (CSS, JS, images, libraries)
│   ├── Startup.cs       # Application startup and dependency injection configuration
│   ├── Program.cs       # Application entry point
│   └── BaseController.cs # Base controller with standard CRUD methods
│
├── Enfon.Common/       # Common utilities and helpers
│   ├── Configure/       # Configuration-related classes
│   │   └── SystemInfo.cs # System information and connection strings
│   ├── AppSettings.cs   # Application settings model
│   ├── DESHelper.cs     # Encryption/decryption helper (MD5, DES)
│   ├── DTConvHelper.cs  # Date/time conversion helper
│   ├── LoginService.cs  # Login service
│   ├── MaterApiInfo.cs  # Material API information
│   └── ReturnMessage.cs # Standard operation result structure
│
├── Enfon.EntityDataModel/  # EF Core entities and DbContext
│   ├── CustomEntities/     # Custom view models for reports and complex queries
│   ├── DBContext/          # Database context
│   │   └── DBEntities.cs   # Main DbContext with all entity sets
│   ├── EnfonEntities/      # EF Core entity classes (database first approach)
│   ├── SqlDBContext/       # SQL Server specific helpers
│   │   └── SqlDbHelper.cs  # SQL Server database operations
│   ├── SqlServerEntites/   # SQL Server specific entities
│   │   └── AlarmLog.cs     # Alarm log entity
│   └── DecimalPrecisionAttribute.cs # Decimal precision attribute
│
├── Enfon.Wms.Bussiness.Helper/  # Business logic helpers (WMS specific)
│   ├── ContainerHelper.cs  # Container management business logic
│   └── MaterialHelper.cs   # Material management business logic
│
└── Enfon.Wms.General.SysHelper/ # System helpers and general WMS operations
    ├── EFModels/           # Entity Framework models
    │   └── UserInfo.cs     # User information model
    ├── EFSystem/           # System-level helpers
    │   └── DbValue.cs      # Database value operations (sequence numbers, etc.)
    ├── EFwms/              # WMS-specific helpers
    │   ├── CarryTaskHelper.cs    # Carry task operations
    │   ├── CtnrRelationHelper.cs # Container relationship operations
    │   ├── LocTypeHelper.cs       # Location type operations
    │   └── RequestHelper.cs       # Request operations
    ├── AlarmInfoHelper.cs   # Alarm information operations
    ├── ConvertHelper.cs     # Data conversion helper
    ├── CtnrHelper.cs        # Container operations
    ├── DCSAPICallHelper.cs  # DCS API call helper
    ├── ExcelStyleHelper.cs  # Excel style helper
    ├── ExportExcelHelper.cs # Excel export helper
    ├── ExpressionHelper.cs  # Expression helper for dynamic queries
    ├── FuncTreeHelper.cs    # Function/menu tree operations
    ├── HttpHelper.cs        # HTTP request helper
    ├── LocationHelper.cs    # Location operations
    ├── OrgHelper.cs         # Organization operations
    ├── ParamHelper.cs       # System parameter operations
    ├── ParameterRebinder.cs # Parameter rebinder for expression trees
    ├── RoleFuncHelper.cs    # Role-function mapping operations
    ├── RoleHelper.cs        # Role operations
    ├── SysLogHelper.cs      # System log operations
    ├── TransHelper.cs       # Transaction/transfer operations
    └── UserHelper.cs        # User operations
```

### Project Layer Architecture

The project follows a traditional layered architecture pattern:

1. **Presentation Layer (Enfon_Web)**:
   - Controllers handle HTTP requests and responses
   - Views provide the user interface
   - Models define data transfer objects
   - BaseController provides standard CRUD method templates

2. **Business Logic Layer (Enfon.Wms.*.Helper)**:
   - Encapsulates business rules and operations
   - Uses Helper classes with interfaces for dependency injection
   - Handles complex business transactions

3. **Data Access Layer (Enfon.EntityDataModel)**:
   - Entity Framework Core DbContext (DBEntities)
   - Database entities representing tables
   - Custom entities for complex queries and reports
   - SQL Server specific helpers for additional database operations

4. **Common Layer (Enfon.Common)**:
   - Shared utilities and helpers
   - Configuration and settings
   - Standard return types (ReturnMessage)
   - Encryption and decryption utilities

### Dependency Injection Configuration

All helper services are registered in `Startup.cs` using the Scoped lifetime:

| Interface | Implementation | Purpose |
|-----------|----------------|---------|
| IUserHelper | UserHelper | User management operations |
| IFuncTreeHelper | FuncTreeHelper | Menu/function tree operations |
| IDbValue | DbValue | Sequence number generation |
| IRoleHelper | RoleHelper | Role management |
| IParamHelper | ParamHelper | System parameters |
| ITransHelper | TransHelper | Transaction/transfer operations |
| IOrgHelper | OrgHelper | Organization management |
| ILocTypeHelper | LocTypeHelper | Location type management |
| ILocationHelper | LocationHelper | Location management |
| ICtnrHelper | CtnrHelper | Container management |
| IRequestHelper | RequestHelper | Request management |
| IContainerHelper | ContainerHelper | Container business logic |
| IMaterialHelper | MaterialHelper | Material business logic |
| IRoleFuncHelper | RoleFuncHelper | Role-function permissions |
| ICarryTaskHelper | CarryTaskHelper | Carry task operations |
| ISysLogHelper | SysLogHelper | System log operations |
| IDBHelper | DBHelper | SQL Server operations |

### Authentication and Authorization

- **Authentication**: Cookie Authentication (`CookieAuthenticationDefaults.AuthenticationScheme`)
- **Authorization**: Controllers use `[Authorize]` attribute to protect endpoints
- **User Data**: `UserData` class is registered with Scoped lifetime for per-request user context

### Configuration Management

- **AppSettings**: Configured using `IOptions<T>` pattern
- **Connection Strings**: 
  - MySQL: `MysqlUser` (encrypted if not containing "huawei_db")
  - SQL Server: `SqlServerDb`
- **Encryption**: `DESHelper.MD5Decrypt()` used for decrypting connection strings

### Global Filter

- `EnfonGlobalFilter` is registered as a global MVC filter for cross-cutting concerns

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

## Main Business Modules

The WMS system provides the following main functional modules:

### 1. Basic Data Management (基础数据管理)

**Controllers:**
- `BaseLocController` - Location management (库位管理)
- `BaseLocTypeController` - Location type management (库位类型管理)
- `BaseMatController` - Material management (物料管理)
- `BaseChargeLocController` - Charging location management (充电位管理)
- `BaseConnLocController` - Connection location management (接驳位管理)

**Key Entities:**
- `EFWMS_LOCATION` - Location master data
- `EFWMS_LOCATIONTYPE` - Location type definitions
- `EFWMS_MATERIAL` - Material master data
- `EFWMS_MATERIALTYPE` - Material type definitions
- `EFWMS_MATERIALBARCODE` - Material barcode information
- `EFWMS_MATERIALPROPERTIES` - Material properties
- `EFWMS_UNIT` - Unit of measure definitions

### 2. Business Operations (业务操作)

**Controllers:**
- `BizTransInController` - Stock-in operations (入库管理)
- `BizTransOutController` - Stock-out operations (出库管理)
- `BizCtnrController` - Container management (容器管理)
- `BizContainerRelationController` - Container relationship management (容器关系管理)
- `BizFormTrayController` - Form tray management (表单托盘管理)
- `AbnormalController` - Abnormal handling (异常处理)

**Key Entities:**
- `EFWMS_TRANS` - Transaction (in/out) master
- `EFWMS_TRANSDETAIL` - Transaction details
- `EFWMS_CONTAINER` - Container master data
- `EFWMS_CONTAINERDETAIL` - Container details
- `EFWMS_CONTAINERRELATION` - Container relationships
- `EFWMS_PLAN` - Plan master data
- `EFWMS_PLANDETAIL` - Plan details
- `EFWMS_BUSSINESS` - Business transaction records

### 3. Scheduling Management (调度管理)

**Controllers:**
- `ScheTaskController` - Task management (任务管理)
- `ScheRequestMngController` - Request management (请求管理)
- `ScheMonitorController` - System monitoring (系统监控)
- `ScheCycleCountingController` - Cycle counting management (循环盘点管理)

**Key Entities:**
- `EFWMS_CARRYTASK` - Carry task records
- `EFWCS_REQUEST` - WCS request records
- `EFWCS_REQUEST_EXTRA` - Request additional info
- `EFWCS_REQEXPLAIN` - Request explanations
- `EFWCS_JOBDETAIL` - Job details
- `EFWCS_ROUTE` - Route definitions
- `EFWCS_ROUTE_SEGMENT` - Route segments
- `EFWCS_SEGMENT` - Segment definitions
- `EFWCS_CONTROLLER` - Controller definitions
- `EFWCS_EQPADDRMAP` - Equipment address mapping
- `EFWCS_EQUIPSCHEDULER` - Equipment scheduler
- `EFWCS_LAYOUT_DEFINE` - Layout definitions
- `EFWCS_LAYOUT_DISPLAY` - Layout display settings
- `EFWCS_LAYOUT_EQUIP` - Layout equipment mapping
- `EFWCS_EQPSTATEDEF` - Equipment state definitions
- `EFWCS_EQUIPLOG` - Equipment operation logs
- `EFWMS_ROBOTSTACK` - Robot stacking records
- `EFWMS_INTERFACEREQUEST` - Interface request records

### 4. Report Statistics (报表统计)

**Controllers:**
- `RptInventoryController` - Inventory report (库存报表)
- `RptOnLineInventController` - Online inventory report (在线库存报表)
- `RptStockInController` - Stock-in report (入库报表)
- `RptStockOutController` - Stock-out report (出库报表)
- `RptStockStatsController` - Stock statistics (库存统计)
- `RptFaultboundController` - Fault bound report (故障报表)
- `RptShiftStatsController` - Shift statistics (班次统计)
- `RptDataChartController` - Data chart (数据图表)
- `RptStockChartController` - Stock chart (库存图表)
- `RptViewChartController` - View chart (视图图表)

**Custom Entities (for reports):**
- `ContainerMd` - Container report model
- `ContainerReport` - Container report data
- `RouteTemplet` - Route template
- `TransferEntity` - Transfer entity

### 5. System Management (系统管理)

**Controllers:**
- `SysUserController` - User management (用户管理)
- `SysRoleController` - Role management (角色管理)
- `SysMenuController` - Menu management (菜单管理)
- `SysOrgController` - Organization management (组织管理)
- `SysParamController` - System parameter management (系统参数管理)
- `SysLogController` - System log management (系统日志管理)
- `AccountController` - Account authentication (账户认证)
- `HomeController` - Home page and dashboard (首页和仪表板)

**Key Entities:**
- `SYS_USER` - System user master data
- `SYS_ROLE` - System role definitions
- `SYS_USERROLE` - User-role mapping
- `SYS_FUNTREE` - Function/menu tree
- `SYS_ROLEFUN` - Role-function permission mapping
- `SYS_ORG` - Organization hierarchy
- `SYS_PARAMS` - System parameters
- `SYS_PARAM_CLASS` - Parameter class/category
- `SYS_SEQNUM` - Sequence number generator
- `SYS_LOG` - System operation logs
- `SYS_USERFAVORITE` - User favorites

## Database Entity Categories

The database entities can be categorized into several groups:

### 1. WMS (Warehouse Management System) Entities

**Master Data:**
- `EFWMS_LOCATION` - Locations (库位)
- `EFWMS_LOCATIONTYPE` - Location types (库位类型)
- `EFWMS_MATERIAL` - Materials (物料)
- `EFWMS_MATERIALTYPE` - Material types (物料类型)
- `EFWMS_MATERIALBARCODE` - Material barcodes (物料条码)
- `EFWMS_MATERIALPROPERTIES` - Material properties (物料属性)
- `EFWMS_MATERIALCMB` - Material combinations (物料组合)
- `EFWMS_UNIT` - Units (单位)
- `EFWMS_CONTAINER` - Containers (容器)

**Transaction Data:**
- `EFWMS_TRANS` - Transactions (出入库单)
- `EFWMS_TRANSDETAIL` - Transaction details (出入库明细)
- `EFWMS_PLAN` - Plans (计划单)
- `EFWMS_PLANDETAIL` - Plan details (计划明细)
- `EFWMS_CARRYTASK` - Carry tasks (搬运任务)
- `EFWMS_BUSSINESS` - Business records (业务记录)
- `EFWMS_INTERFACEREQUEST` - Interface requests (接口请求)

**Container Management:**
- `EFWMS_CONTAINER` - Containers (容器)
- `EFWMS_CONTAINERDETAIL` - Container details (容器明细)
- `EFWMS_CONTAINERRELATION` - Container relationships (容器关系)

**Special Operations:**
- `EFWMS_ROBOTSTACK` - Robot stacking records (机器人堆垛记录)

### 2. WCS (Warehouse Control System) Entities

**Request Management:**
- `EFWCS_REQUEST` - Requests (请求)
- `EFWCS_REQUEST_EXTRA` - Request extra info (请求附加信息)
- `EFWCS_REQEXPLAIN` - Request explanations (请求说明)

**Job Management:**
- `EFWCS_JOBDETAIL` - Job details (作业明细)

**Route Management:**
- `EFWCS_ROUTE` - Routes (路径)
- `EFWCS_ROUTE_SEGMENT` - Route segments (路径段)
- `EFWCS_SEGMENT` - Segments (段)

**Equipment Management:**
- `EFWCS_CONTROLLER` - Controllers (控制器)
- `EFWCS_EQPADDRMAP` - Equipment address mapping (设备地址映射)
- `EFWCS_EQUIPSCHEDULER` - Equipment scheduler (设备调度器)
- `EFWCS_EQPSTATEDEF` - Equipment state definitions (设备状态定义)
- `EFWCS_EQUIPLOG` - Equipment logs (设备日志)

**Layout Management:**
- `EFWCS_LAYOUT_DEFINE` - Layout definitions (布局定义)
- `EFWCS_LAYOUT_DISPLAY` - Layout display (布局显示)
- `EFWCS_LAYOUT_EQUIP` - Layout equipment (布局设备)

### 3. System Entities

**User and Role Management:**
- `SYS_USER` - Users (用户)
- `SYS_ROLE` - Roles (角色)
- `SYS_USERROLE` - User-role mapping (用户角色映射)

**Menu and Permission:**
- `SYS_FUNTREE` - Function/menu tree (功能菜单树)
- `SYS_ROLEFUN` - Role-function mapping (角色功能映射)

**Organization:**
- `SYS_ORG` - Organizations (组织)

**Parameters:**
- `SYS_PARAMS` - System parameters (系统参数)
- `SYS_PARAM_CLASS` - Parameter classes (参数分类)

**Utilities:**
- `SYS_SEQNUM` - Sequence numbers (序列号)
- `SYS_LOG` - System logs (系统日志)
- `SYS_USERFAVORITE` - User favorites (用户收藏)

### 4. SQL Server Specific Entities

- `AlarmLog` - Alarm logs (告警日志) - Used with SQL Server

## Controller Architecture

All business controllers inherit from `BaseController<T>` which provides a standard CRUD interface:

### BaseController<T> Abstract Methods

| Method | Purpose | HTTP Method |
|--------|---------|-------------|
| `Index()` | Main page view | GET |
| `IndexDetail(string Id)` | Detail page view | GET |
| `Query(T pagemodel)` | Query data | POST |
| `Add(T model)` | Add new record | POST |
| `Edit(T model)` | Update record | POST |
| `Delete(T model)` | Delete record | POST |

### BaseController<T> Virtual Methods (Optional)

| Method | Purpose |
|--------|---------|
| `Affirm(T model)` | Confirm/approve operation |
| `Cancel(T model)` | Cancel operation |
| `Finish(T model)` | Complete/finish operation |

### Common Controller Pattern Example

```csharp
[Authorize]
public class SysUserController : BaseController<ViewModel>
{
    private readonly IDbValue _dbValue;
    private readonly DBEntities _dbContext;
    private readonly IUserHelper _userHelper;
    
    public SysUserController(IDbValue dbValue, DBEntities dbContext, IUserHelper userHelper)
    {
        _dbValue = dbValue;
        _dbContext = dbContext;
        _userHelper = userHelper;
    }
    
    public override Task<IActionResult> Index()
    {
        // Return main view
    }
    
    public override IActionResult Query(ViewModel pagemodel)
    {
        // Execute query and return JSON result
    }
    
    // ... implement other abstract methods
}
```

## ViewModel Pattern

The project uses a ViewModel pattern for data transfer between controllers and views:

### ViewModel Base Class Properties

- `JsonModel1` - JSON data for AJAX requests
- Standard query parameters (page, size, filters)
- Operation result properties

### Common Usage

```csharp
// In Controller
public override IActionResult Query(ViewModel pagemodel)
{
    // Parse JSON from JsonModel1
    var queryParams = JsonConvert.DeserializeObject<QueryParams>(pagemodel.JsonModel1);
    
    // Execute business logic
    var result = _helper.Query(queryParams);
    
    // Return JSON result
    return Json(new { total = result.Total, rows = result.Data });
}
```

## Excel Export/Import

The project uses NPOI and EPPlus.Core for Excel operations:

### Key Classes

- `ExportExcelHelper` - Excel export functionality
- `ExcelStyleHelper` - Excel styling utilities

### Usage Pattern

```csharp
// Export to Excel
var helper = new ExportExcelHelper();
var stream = helper.ExportToExcel(dataList, "Sheet1");
return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "export.xlsx");
```

## API Integration

The project includes API integration capabilities:

### Key Classes

- `HttpHelper` - HTTP request operations
- `DCSAPICallHelper` - DCS (Device Control System) API calls
- `MaterApiInfo` - Material API information

## Database Connection Configuration

The project supports multiple database connections:

### MySQL (Primary Database)

- **Connection String Name**: `MysqlUser`
- **Provider**: `Pomelo.EntityFrameworkCore.MySql`
- **DbContext**: `DBEntities`
- **Encryption**: Connection string is encrypted if not containing "huawei_db"

### SQL Server (Secondary Database)

- **Connection String Name**: `SqlServerDb`
- **Helper Class**: `DBHelper` (in `SqlDBContext` folder)
- **Usage**: For alarm logs and other specific operations

## Configuration Files

### appsettings.json Structure

```json
{
  "ConnectionStrings": {
    "MysqlUser": "server=...;database=...;user=...;password=...",
    "SqlServerDb": "Server=...;Database=...;User Id=...;Password=...;"
  },
  "AppSettings": {
    // Application specific settings
  }
}
```

### Environment-Specific Files

- `appsettings.Development.json` - Development environment
- `appsettings.Production.json` - Production environment

## Development Environment

### IDE Configuration

- **Visual Studio Code**: `.vscode/` folder contains launch, settings, and tasks configuration
- **Visual Studio 2017+**: Solution file `EnfonCoreBS.sln`

### Build and Run

```bash
# Restore dependencies
dotnet restore EnfonCoreBS.sln

# Build solution
dotnet build EnfonCoreBS.sln

# Run web application
cd Enfon_Web
dotnet run
```

## Security Features

### Authentication

- **Scheme**: Cookie Authentication
- **Login Path**: Handled by `AccountController`
- **Logout**: Standard cookie sign-out

### Password Security

- **Encryption**: `DESHelper` class provides MD5 hashing and DES encryption/decryption
- **Connection Strings**: Encrypted when stored in configuration

### Authorization

- **Attribute**: `[Authorize]` on protected controllers
- **Role-based**: Through `SYS_ROLEFUN` permissions
- **Menu-based**: Function tree controls visible menus

## Logging and Auditing

### System Logs

- **Entity**: `SYS_LOG`
- **Helper**: `SysLogHelper`
- **Content**: User operations, system events, error tracking

### Equipment Logs

- **Entity**: `EFWCS_EQUIPLOG`
- **Content**: Equipment operation history, state changes

## Future Enhancement Points

1. **Unit Testing**: Currently no test project - could add xUnit or NUnit tests
2. **Async/Await**: Some operations could benefit from more async patterns
3. **API Documentation**: Could add Swagger/OpenAPI for API endpoints
4. **Caching Strategy**: Could implement distributed caching for scalability
5. **Logging**: Could integrate structured logging (Serilog, NLog)
6. **API Versioning**: Could add versioning for API endpoints
7. **Health Checks**: Could add health check endpoints for monitoring
8. **Configuration**: Could move more settings to environment variables for containerization

## .gitignore Configuration

The project includes a comprehensive `.gitignore` file that excludes:

### Build Output
- `bin/` - Compiled binaries
- `obj/` - Intermediate build files
- `[Dd]ebug/` - Debug configuration output
- `[Rr]elease/` - Release configuration output

### IDE Files
- `.vs/` - Visual Studio configuration
- `.vscode/` - Visual Studio Code configuration
- `*.suo` - User-specific options
- `*.user` - User project files

### Package Files
- `packages/` - NuGet packages
- `node_modules/` - Node.js dependencies

### Temporary Files
- `*~` - Backup files
- `Thumbs.db` - Windows thumbnail cache
- `.DS_Store` - macOS metadata
