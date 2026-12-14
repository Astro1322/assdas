using System.Data;
using GAI.Data;
using GAI.Models;

namespace GAI.Services;

public static class EmployeeService
{
    public static DataTable Search(string text = "")
    {
        var sql = @"
SELECT u.UserID,
       u.Login,
       u.FullName,
       u.Position,
       d.Name AS DepartmentName,
       u.Phone,
       ISNULL(STUFF((SELECT N', ' + r.Name
                     FROM dbo.UserRoles ur JOIN dbo.Roles r ON r.RoleID = ur.RoleID
                     WHERE ur.UserID = u.UserID
                     ORDER BY r.Name
                     FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, ''), N'') AS RolesText,
       u.IsActive,
       u.CreatedAt,
       u.LastLoginAt
FROM dbo.Users u
LEFT JOIN dbo.Departments d ON d.DepartmentID = u.DepartmentID
WHERE (@text = N'' OR u.Login LIKE @like OR u.FullName LIKE @like OR u.Position LIKE @like)
ORDER BY u.FullName";
        return Db.Query(sql, Db.P("@text", text ?? ""), Db.P("@like", "%" + (text ?? "").Trim() + "%"));
    }

    public static Employee Get(int id)
    {
        var t = Db.Query(@"SELECT UserID, Login, FullName, Position, DepartmentID, Phone, IsActive
                           FROM dbo.Users WHERE UserID=@id", Db.P("@id", id));
        if (t.Rows.Count == 0) return null;
        var r = t.Rows[0];
        var e = new Employee
        {
            UserID = Convert.ToInt32(r["UserID"]),
            Login = Convert.ToString(r["Login"]),
            FullName = Convert.ToString(r["FullName"]),
            Position = Convert.ToString(r["Position"]),
            DepartmentID = Db.Int(r["DepartmentID"]),
            Phone = Convert.ToString(r["Phone"]),
            IsActive = Convert.ToBoolean(r["IsActive"])
        };
        var roles = Db.Query("SELECT RoleID FROM dbo.UserRoles WHERE UserID=@id", Db.P("@id", id));
        foreach (DataRow row in roles.Rows) e.RoleIDs.Add(Convert.ToInt32(row[0]));
        return e;
    }

    public static int Save(Employee e, string newPassword = null)
    {
        if (string.IsNullOrWhiteSpace(e.Login)) throw new InvalidOperationException("Укажите логин.");
        if (string.IsNullOrWhiteSpace(e.FullName)) throw new InvalidOperationException("Укажите ФИО сотрудника.");
        if (e.RoleIDs.Count == 0) throw new InvalidOperationException("Назначьте хотя бы одну роль.");
        if (e.UserID == 0 && string.IsNullOrWhiteSpace(newPassword))
            throw new InvalidOperationException("Для нового сотрудника задайте пароль.");

        var duplicate = Db.Scalar<int>(
            "SELECT COUNT(*) FROM dbo.Users WHERE Login=@login AND UserID<>@id",
            Db.P("@login", e.Login.Trim()), Db.P("@id", e.UserID));
        if (duplicate > 0) throw new InvalidOperationException("Логин уже используется другим сотрудником.");

        var isNew = e.UserID == 0;
        int id = e.UserID;
        Db.ExecuteInTransaction((cn, tx) =>
        {
            if (isNew)
            {
                using var insert = new Microsoft.Data.SqlClient.SqlCommand(@"
INSERT INTO dbo.Users (Login, PasswordHash, FullName, Position, DepartmentID, Phone, IsActive)
VALUES (@login, @hash, @name, @position, @dep, @phone, @active);
SELECT CAST(SCOPE_IDENTITY() AS INT);", cn, tx);
                insert.Parameters.AddWithValue("@hash", PasswordHasher.Hash(newPassword));
                insert.Parameters.AddWithValue("@login", e.Login.Trim());
                insert.Parameters.AddWithValue("@name", e.FullName.Trim());
                insert.Parameters.AddWithValue("@position", Db.ValueOrNull(e.Position));
                insert.Parameters.AddWithValue("@dep", e.DepartmentID.HasValue ? e.DepartmentID.Value : DBNull.Value);
                insert.Parameters.AddWithValue("@phone", Db.ValueOrNull(e.Phone));
                insert.Parameters.AddWithValue("@active", e.IsActive);
                id = (int)insert.ExecuteScalar();
            }
            else
            {
                using var update = new Microsoft.Data.SqlClient.SqlCommand(@"
UPDATE dbo.Users SET Login=@login, FullName=@name, Position=@position,
       DepartmentID=@dep, Phone=@phone, IsActive=@active
WHERE UserID=@id;", cn, tx);
                update.Parameters.AddWithValue("@id", id);
                update.Parameters.AddWithValue("@login", e.Login.Trim());
                update.Parameters.AddWithValue("@name", e.FullName.Trim());
                update.Parameters.AddWithValue("@position", Db.ValueOrNull(e.Position));
                update.Parameters.AddWithValue("@dep", e.DepartmentID.HasValue ? e.DepartmentID.Value : DBNull.Value);
                update.Parameters.AddWithValue("@phone", Db.ValueOrNull(e.Phone));
                update.Parameters.AddWithValue("@active", e.IsActive);
                if (!string.IsNullOrWhiteSpace(newPassword))
                {
                    update.CommandText += " UPDATE dbo.Users SET PasswordHash=@hash WHERE UserID=@id;";
                    update.Parameters.AddWithValue("@hash", PasswordHasher.Hash(newPassword));
                }
                update.ExecuteNonQuery();
            }

            var del = new Microsoft.Data.SqlClient.SqlCommand("DELETE FROM dbo.UserRoles WHERE UserID=@id", cn, tx);
            del.Parameters.AddWithValue("@id", id);
            del.ExecuteNonQuery();

            foreach (var roleId in e.RoleIDs.Distinct())
            {
                var ins = new Microsoft.Data.SqlClient.SqlCommand(
                    "INSERT INTO dbo.UserRoles (UserID, RoleID) VALUES (@id, @role)", cn, tx);
                ins.Parameters.AddWithValue("@id", id);
                ins.Parameters.AddWithValue("@role", roleId);
                ins.ExecuteNonQuery();
            }
        });

        e.UserID = id;
        AuditService.Log(isNew ? "EMPLOYEE_CREATED" : "EMPLOYEE_SAVED", "Users", id, $"Сохранён сотрудник {e.Login}");
        return id;
    }

    public static void SetActive(int id, bool active)
    {
        if (id == Session.Current?.UserID && !active)
            throw new InvalidOperationException("Нельзя заблокировать собственную учётную запись.");
        Db.Execute("UPDATE dbo.Users SET IsActive=@a WHERE UserID=@id", Db.P("@a", active), Db.P("@id", id));
        AuditService.Log(active ? "EMPLOYEE_UNBLOCKED" : "EMPLOYEE_BLOCKED", "Users", id,
            active ? "Учётная запись разблокирована" : "Учётная запись заблокирована");
    }

    public static void ResetPassword(int id, string password)
    {
        if ((password ?? "").Length < 6)
            throw new InvalidOperationException("Пароль должен содержать не менее 6 символов.");
        Db.Execute("UPDATE dbo.Users SET PasswordHash=@h WHERE UserID=@id",
            Db.P("@h", PasswordHasher.Hash(password)), Db.P("@id", id));
        AuditService.Log("PASSWORD_RESET", "Users", id, "Пароль сброшен администратором");
    }
}
