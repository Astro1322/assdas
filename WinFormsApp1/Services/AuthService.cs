using System.Data;
using GAI.Data;
using GAI.Models;

namespace GAI.Services;

public static class AuthService
{
    public static CurrentUser Login(string login, string password)
    {
        if (string.IsNullOrWhiteSpace(login)) throw new InvalidOperationException("Введите логин.");
        if (string.IsNullOrEmpty(password)) throw new InvalidOperationException("Введите пароль.");

        var t = Db.Query(
            @"SELECT UserID, Login, PasswordHash, FullName, DepartmentID, IsActive
              FROM dbo.Users WHERE Login=@login",
            Db.P("@login", login.Trim()));

        if (t.Rows.Count == 0)
            throw new InvalidOperationException("Пользователь с таким логином не найден.");
        var row = t.Rows[0];
        if (!Convert.ToBoolean(row["IsActive"]))
            throw new InvalidOperationException("Учётная запись заблокирована. Обратитесь к администратору.");
        if (!PasswordHasher.Verify(password, Convert.ToString(row["PasswordHash"])))
            throw new InvalidOperationException("Неверный пароль.");

        var user = new CurrentUser
        {
            UserID = Convert.ToInt32(row["UserID"]),
            Login = Convert.ToString(row["Login"]),
            FullName = Convert.ToString(row["FullName"]),
            DepartmentID = Db.Int(row["DepartmentID"])
        };

        if (user.DepartmentID is int dep)
        {
            var name = Db.Scalar("SELECT Name FROM dbo.Departments WHERE DepartmentID=@id", Db.P("@id", dep));
            user = new CurrentUser
            {
                UserID = user.UserID,
                Login = user.Login,
                FullName = user.FullName,
                DepartmentID = dep,
                DepartmentName = name == null ? "" : Convert.ToString(name)
            };
        }

        var roles = Db.Query(
            @"SELECT r.Code FROM dbo.UserRoles ur JOIN dbo.Roles r ON r.RoleID=ur.RoleID WHERE ur.UserID=@id",
            Db.P("@id", user.UserID));
        foreach (DataRow r in roles.Rows) user.Roles.Add(Convert.ToString(r[0]));

        Db.Execute("UPDATE dbo.Users SET LastLoginAt=SYSDATETIME() WHERE UserID=@id", Db.P("@id", user.UserID));
        Session.Current = user;
        AuditService.Log("LOGIN", "Users", user.UserID, "Вход в систему");
        return user;
    }

    public static void Logout()
    {
        if (Session.Current != null) AuditService.Log("LOGOUT", "Users", Session.Current.UserID, "Выход из системы");
        Session.Current = null;
    }

    public static void ChangePassword(int userId, string oldPassword, string newPassword)
    {
        if ((newPassword ?? "").Length < 6)
            throw new InvalidOperationException("Новый пароль должен содержать не менее 6 символов.");

        var hash = Convert.ToString(Db.Scalar("SELECT PasswordHash FROM dbo.Users WHERE UserID=@id", Db.P("@id", userId)));
        if (!PasswordHasher.Verify(oldPassword ?? "", hash))
            throw new InvalidOperationException("Текущий пароль указан неверно.");

        Db.Execute("UPDATE dbo.Users SET PasswordHash=@h WHERE UserID=@id",
            Db.P("@h", PasswordHasher.Hash(newPassword)), Db.P("@id", userId));
        AuditService.Log("PASSWORD_CHANGED", "Users", userId, "Пароль изменён пользователем");
    }
}
