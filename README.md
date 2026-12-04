# RIS 放射信息系统（桌面版）

> ⚠️ **本项目为个人学习演示 Demo，不是医院生产系统，不可用于真实临床诊断。**
> 系统仅模拟放射科 RIS 的业务流程与后台逻辑，未接入真实 DICOM 设备，不做影像解码与存储。

## 项目背景

本人长期从事医院 PACS / RIS 的实施维保工作，熟悉放射科检查申请、分诊、报告书写与审核的真实业务流程；为系统学习 C# / .NET 后端开发，把熟悉的医疗业务落地成一个可运行的演示系统。

- 开发过程中使用 **Vibe Coding（AI 辅助编码）** 快速生成基础原型脚手架与重复 CRUD 代码，以节省搭环境、写样板代码的时间；
- **业务流程、状态流转规则、数据库字段设计、分层重构、权限与校验逻辑，均由本人结合放射科真实需求梳理、修改与调试**；AI 生成的耦合代码、拼接 SQL、缺失流程校验等问题，在本项目中做了重构与补齐。

## 界面预览

<p align="center">
  <img src="docs/screenshots/login.png" width="43%" alt="登录页" />
  <img src="docs/screenshots/dashboard.png" width="55%" alt="工作台" />
</p>

| 检查工作台 | 检查登记 |
|:---:|:---:|
| <img src="docs/screenshots/worklist.png" alt="检查工作台" /> | <img src="docs/screenshots/register.png" alt="检查登记" /> |
| **报告编写** | **报告审核** |
| <img src="docs/screenshots/report.png" alt="报告编写" /> | <img src="docs/screenshots/approve.png" alt="报告审核" /> |
| **患者管理** | **用户管理** |
| <img src="docs/screenshots/patient.png" alt="患者管理" /> | <img src="docs/screenshots/users.png" alt="用户管理" /> |

## 界面实现

界面**没有引入任何第三方 UI 组件库**（未使用 MaterialDesign、HandyControl 等），全部基于 WPF 原生控件重写 `ControlTemplate`，样式集中在 `src/RIS.Desktop/App.xaml`：

- **设计令牌**：品牌色 / 中性色 / 语义色、圆角、字号统一为资源，页面中不出现硬编码颜色；
- **控件统一**：按钮（主 / 次 / 危险 / 幽灵四套，含 hover / pressed / disabled 态）、输入框、下拉框、日期选择器、滚动条均自绘，替掉系统默认的 Windows 经典外观；
- **表格现代化**：表头 / 行 / 单元格三级样式拆分，去掉默认焦点框，悬停高亮、选中态品牌色；
- **页面结构**：统一为「左列表 + 右表单」双栏卡片，表单区改两列网格排布，解决窄容器下滚动条挤压与按钮裁切。

改造中遇到并解决的几个 WPF 细节：

- 自定义 `TextBox` 模板若不 `TemplateBinding` 内部的 `ScrollBarVisibility`，多行文本框会失去滚动；
- 直接覆盖 `DatePickerTextBox` 模板会导致日期文本塌缩、只剩日历按钮，应只重写 `DatePicker` 外层容器；
- 全局把 `DataGrid.Background` 设为白色会盖住外层卡片圆角，需设为 `Transparent` 由容器提供白底；
- 自定义 `ComboBox` 模板后 `DisplayMemberPath` 不再参与 `SelectionBoxItem` 渲染，需要显式提供 `ItemTemplate`。

## 技术栈

- **语言**：C#
- **框架**：.NET 10 / WPF
- **数据访问**：EF Core 10
- **数据库**：SQLite（预留 Oracle 切换点）
- **架构**：MVVM（手写 `ViewModelBase` + `RelayCommand`，无第三方 UI 框架）
- **分层**：`Models`（实体/枚举）→ `Data`（DbContext、种子数据）→ `Services`（业务逻辑、权限守卫、对接模拟）→ `ViewModels` / `Views`（界面与绑定，样式集中在 `App.xaml` 资源字典）

## 业务流程

```mermaid
flowchart LR
    A[患者登记] --> B[技师/登记员分诊排程]
    B --> C[技师开始检查]
    C --> D[检查完成 / 图像已上传]
    D --> E[诊断医生书写报告]
    E --> F{审核}
    F -->|通过| G[报告生效，可打印]
    F -->|退回| E
```

- **检查状态**：`已登记 → 已预约 → 检查中 → 已完成 → 已报告 → 已审核`
- **报告状态**：`草稿 → 待审核 → 已审核 / 已退回`
- 状态流转在 `Service` 层收口：不满足前置条件不允许变更（例如检查未完成不能写报告、已审核报告不可直接修改）。

## 功能模块

| 模块 | 说明 |
|---|---|
| 登录与权限 | 5 种角色，PBKDF2 密码哈希；权限判断在 Service 层守卫，界面只负责展示隐藏 |
| 工作台 | 患者总数、今日登记、待审核报告、今日完成等统计 + 最近检查 |
| 患者管理 | 建档、检索、编辑（患者号自动生成） |
| 检查登记 | 选患者 → 选设备/项目/科室/部位/优先级 → 登记 |
| 检查工作台 | 检查状态流转：预约 → 开始检查 → 完成检查（按角色开放操作） |
| 报告编写 | 影像所见 + 诊断意见，保存草稿 / 提交审核 |
| 报告审核 | 审核通过 / 退回（需填原因） |
| 用户管理 | 新增用户、重置密码、启用/停用（管理员） |
| 审计日志 | 关键操作自动入库，记录操作人、动作与明细 |
| PACS 对接模拟 | 登记后模拟推送申请至 PACS，生成 `StudyInstanceUID`，按 `AccessionNumber`（检查号）关联 |

### 角色与权限

| 角色 | 代码值 | 可执行操作 |
|---|---|---|
| 管理员 | `Admin` | 全部功能 |
| 登记员 | `Registrar` | 患者管理、检查登记、预约排程 |
| 技师 | `Technician` | 开始检查、完成检查 |
| 诊断医生 | `Doctor` | 编写、保存、提交报告 |
| 审核医生 | `Auditor` | 审核通过 / 退回报告 |

## RIS 与 PACS 的边界

- **RIS（放射信息系统）**：管理申请、患者登记、分诊排程、报告与审核流程，是业务流程层；
- **PACS（影像归档系统）**：负责 DICOM 图像的存储、调阅与解析，是图像层。

本项目是 RIS：**不解析、不存储 DICOM 图像**。二者通过检查号关联：

- `ExamNo` 即 **Accession Number（检查号）**，RIS 与 PACS 对接的业务主键；
- `StudyInstanceUid` 即 DICOM Study Instance UID，检查实例唯一标识，在模拟推送 PACS 时生成；
- `Services/PacsService.cs` 模拟申请单下发（对应 DICOM Worklist），并做了幂等处理：同一检查只推送一次，避免重复生成申请。

## 运行

### 方式一：从源码运行

需要安装 [.NET 10 SDK](https://dotnet.microsoft.com/)。

```powershell
dotnet run --project src/RIS.Desktop
```

或用 Visual Studio 打开 `RIS.sln` 后按 F5。

### 方式二：发布自包含单文件 exe（目标机器无需安装 .NET）

```powershell
dotnet publish src/RIS.Desktop/RIS.Desktop.csproj -c Release -r win-x64 `
  --self-contained true `
  -p:PublishSingleFile=true `
  -p:IncludeNativeLibrariesForSelfExtract=true `
  -o publish
```

首次运行会在程序目录自动生成数据库 `ris.db` 并写入种子数据。

## 默认账号

| 账号 | 密码 | 角色 |
|---|---|---|
| `admin` | `admin123` | 管理员 |
| `registrar` | `123456` | 登记员 |
| `tech` | `123456` | 技师 |
| `doctor` | `123456` | 诊断医生 |
| `auditor` | `123456` | 审核医生 |

## 数据库说明

- 默认 SQLite，连接串 `Data Source=ris.db`，数据库文件生成在程序运行目录；
- 首次运行自动建库并写入种子数据（科室、设备、检查项目、示例患者/检查、默认账号）；
- 本地 `*.db`、`logs/` 不纳入版本控制。

### 切换到 Oracle

切换点集中在 `src/RIS.Desktop/Data/DbConfig.cs`：

1. 安装包：`dotnet add package Oracle.EntityFrameworkCore`
2. 将 `Provider` 改为 `DbProvider.Oracle`，并填写 Oracle 连接串；
3. 在 `UseProvider` 的 Oracle 分支改为 `options.UseOracle(ConnectionString);`

业务层无需改动。

## 已知局限

- 单机桌面版，数据存于本机 `ris.db`，多台电脑数据不互通；
- 未实现生产级高并发、分布式事务、完整 RBAC 细粒度权限与自动化单元测试；
- PACS 对接为模拟实现，未接入真实 DICOM Worklist/Storage 服务；
- 数据库使用 `EnsureCreated` 建库，不支持表结构的自动增量迁移。

## 后续可扩展

- 对接真实 DICOM Worklist 与影像设备
- 报告模板库、报告 PDF 导出
- 审计日志查询界面
- 收费计费、统计报表
- 多用户共享数据库 / 改造为 Web 架构
