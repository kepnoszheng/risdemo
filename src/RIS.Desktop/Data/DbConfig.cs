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

    public static string ConnectionString { get; set; } = "Data Source=ris.db";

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
