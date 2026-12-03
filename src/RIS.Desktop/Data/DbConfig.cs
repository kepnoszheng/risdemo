using System.IO;
using Microsoft.EntityFrameworkCore;

namespace RIS.Desktop.Data;

public enum DbProvider
{
    Sqlite,
    Oracle,
}

public static class DbConfig
{
    public static DbProvider Provider { get; set; } = DbProvider.Sqlite;

    /// <summary>数据库文件固定落在程序所在目录，避免相对路径受工作目录影响。</summary>
    public static string DbPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ris.db");

    public static string ConnectionString { get; set; } = $"Data Source={DbPath}";

    public static void UseProvider(DbContextOptionsBuilder options)
    {
        switch (Provider)
        {
            case DbProvider.Sqlite:
                options.UseSqlite(ConnectionString);
                break;
            case DbProvider.Oracle:
                // 预留 Oracle：切换时安装 Oracle.EntityFrameworkCore 包，
                // 并将下面一行替换为 options.UseOracle(ConnectionString);
                throw new NotSupportedException(
                    "Oracle 提供程序尚未启用。请安装 Oracle.EntityFrameworkCore 包，并修改 Data/DbConfig.cs。");
            default:
                throw new NotSupportedException($"不支持的数据库提供程序：{Provider}");
        }
    }
}
