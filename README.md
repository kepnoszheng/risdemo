# RIS 放射信息系统（桌面版）

面向医院放射科的信息管理系统（Radiology Information System，RIS），使用 C# 开发，覆盖患者管理、检查登记、检查排程、报告编写与审核等核心流程。

## 技术栈

- **语言**：C#（全栈，无其它语言）
- **框架**：.NET 10 / WPF
- **数据访问**：EF Core 10
- **数据库**：SQLite（预留 Oracle 切换）
- **架构**：MVVM（手写 `ViewModelBase` + `RelayCommand`，无第三方 UI 框架）

## 功能

| 模块 | 说明 |
|---|---|
| 登录与权限 | 5 种角色，PBKDF2 密码哈希 |
| 工作台 | 患者总数、今日登记、待审核报告、今日完成等统计 + 最近检查 |
| 患者管理 | 建档、检索、编辑（患者号自动生成） |
| 检查登记 | 选患者 → 选设备/项目/科室/部位/优先级 → 登记 |
| 检查工作台 | 检查状态流转：预约 → 开始检查 → 完成检查（按角色显示操作） |
| 报告编写 | 影像所见 + 诊断意见，保存草稿 / 提交审核 |
| 报告审核 | 审核通过 / 退回（需填原因） |
| 用户管理 | 新增用户、重置密码、启用/停用（管理员） |
| 审计日志 | 关键操作自动入库 |

### 角色

| 角色 | 代码值 | 权限 |
|---|---|---|
| 管理员 | `Admin` | 全部功能 |
| 登记员 | `Registrar` | 患者管理、检查登记、预约 |
| 技师 | `Technician` | 开始/完成检查 |
| 诊断医生 | `Doctor` | 编写报告 |
| 审核医生 | `Auditor` | 审核报告 |

### 状态流转

检查：`已登记 → 已预约 → 检查中 → 已完成 → 已报告 → 已审核`

报告：`草稿 → 待审核 → 已审核 / 已退回`

## 目录结构

```
risdemo/
├── RIS.sln
├── README.md
├── publish/                    # 已发布的自包含单文件 exe
└── src/RIS.Desktop/
    ├── RIS.Desktop.csproj
    ├── App.xaml / App.xaml.cs          # 启动入口，初始化数据库
    ├── LoginWindow.xaml / .cs          # 登录
    ├── MainWindow.xaml / .cs           # 主窗口（导航壳）
    ├── Models/                         # 实体与枚举
    ├── Data/                           # DbContext、种子数据、DbConfig
    ├── Services/                       # 业务服务层
    ├── ViewModels/                     # MVVM 视图模型
    └── Views/                          # WPF 视图
```

## 运行

### 方式一：直接运行 exe（零配置）

双击 `publish/RIS.Desktop.exe` 即可，首次运行会在 exe 同目录自动生成数据库 `ris.db`，无需安装 .NET 或数据库。

### 方式二：从源码运行

需要安装 [.NET 10 SDK](https://dotnet.microsoft.com/)。

```powershell
dotnet run --project src/RIS.Desktop
```

或使用 Visual Studio 打开 `RIS.sln` 后按 F5。

## 默认账号

| 账号 | 密码 | 角色 |
|---|---|---|
| `admin` | `admin123` | 管理员 |
| `registrar` | `123456` | 登记员 |
| `tech` | `123456` | 技师 |
| `doctor` | `123456` | 诊断医生 |
| `auditor` | `123456` | 审核医生 |

## 构建与发布

编译（Debug）：

```powershell
dotnet build RIS.sln -c Debug
```

发布自包含单文件 exe（目标机器无需安装 .NET）：

```powershell
dotnet publish src/RIS.Desktop/RIS.Desktop.csproj -c Release -r win-x64 `
  --self-contained true `
  -p:PublishSingleFile=true `
  -p:IncludeNativeLibrariesForSelfExtract=true `
  -o publish
```

## 数据库说明

- 默认使用 SQLite，连接串为 `Data Source=ris.db`，数据库文件生成在程序运行目录。
- 首次运行自动建库并写入种子数据（科室、设备、检查项目、示例患者/检查、默认账号）。

### 切换到 Oracle

切换点集中在 `src/RIS.Desktop/Data/DbConfig.cs`：

1. 安装包：`dotnet add package Oracle.EntityFrameworkCore`
2. 修改 `DbConfig`：

```csharp
public static DbProvider Provider { get; set; } = DbProvider.Oracle;
public static string ConnectionString { get; set; } = "User Id=...;Password=...;Data Source=...";
```

3. 在 `UseProvider` 的 Oracle 分支改为 `options.UseOracle(ConnectionString);`

业务层无需改动。

## 注意事项

- 当前为**单机桌面版**，数据存于本机 `ris.db`，多台电脑数据不互通。
- 若需多人、多科室共用一套数据，请切换到 Oracle/SQL Server，或改造成 Web 架构。

## 后续可扩展

- DICOM Worklist 对接影像设备
- 影像浏览（PACS）
- 收费计费
- 统计报表
- 审计日志查询界面
- 报告模板库
# risdemo
# risdemo
