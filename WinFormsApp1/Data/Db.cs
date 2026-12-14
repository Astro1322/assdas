using System.Data;
using Microsoft.Data.SqlClient;

namespace GAI.Data;

/// <summary>Тонкий слой доступа к данным на ADO.NET. Вся бизнес-логика находится в C#.</summary>
public static class Db
{
    public static SqlConnection Open()
    {
        var cn = new SqlConnection(AppConfig.ConnectionString);
        cn.Open();
        return cn;
    }

    /// <summary>Проверка подключения к готовой базе данных.</summary>
    public static bool TestConnection(out string error)
    {
        try
        {
            using var cn = Open();
            using var cmd = new SqlCommand("SELECT 1", cn);
            cmd.ExecuteScalar();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    public static SqlParameter P(string name, object value) =>
        new(name, value ?? DBNull.Value);

    public static DataTable Query(string sql, params SqlParameter[] parameters) =>
        Query(AppConfig.ConnectionString, sql, parameters);

    public static DataTable Query(string connectionString, string sql, params SqlParameter[] parameters)
    {
        using var cn = new SqlConnection(connectionString);
        using var cmd = new SqlCommand(sql, cn);
        if (parameters is { Length: > 0 }) cmd.Parameters.AddRange(parameters);
        using var da = new SqlDataAdapter(cmd);
        var table = new DataTable();
        da.Fill(table);
        return table;
    }

    public static int Execute(string sql, params SqlParameter[] parameters)
    {
        using var cn = Open();
        using var cmd = new SqlCommand(sql, cn);
        if (parameters is { Length: > 0 }) cmd.Parameters.AddRange(parameters);
        return cmd.ExecuteNonQuery();
    }

    public static object Scalar(string sql, params SqlParameter[] parameters)
    {
        using var cn = Open();
        using var cmd = new SqlCommand(sql, cn);
        if (parameters is { Length: > 0 }) cmd.Parameters.AddRange(parameters);
        return cmd.ExecuteScalar();
    }

    public static T Scalar<T>(string sql, params SqlParameter[] parameters)
    {
        var value = Scalar(sql, parameters);
        if (value is null || value is DBNull) return default;
        return (T)Convert.ChangeType(value, typeof(T));
    }

    public static int ExecuteInTransaction(Action<SqlConnection, SqlTransaction> action)
    {
        using var cn = Open();
        using var tx = cn.BeginTransaction(IsolationLevel.ReadCommitted);
        try
        {
            action(cn, tx);
            tx.Commit();
            return 0;
        }
        catch
        {
            try { tx.Rollback(); } catch { /* соединение уже закрыто */ }
            throw;
        }
    }

    public static object ValueOrNull(string value) =>
        string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();

    /// <summary>Целое из строки БД: NULL → null.</summary>
    public static int? Int(object value) => value is null or DBNull ? null : Convert.ToInt32(value);

    /// <summary>Дата из строки БД: NULL → null.</summary>
    public static DateTime? Date(object value) => value is null or DBNull ? null : Convert.ToDateTime(value);
}
