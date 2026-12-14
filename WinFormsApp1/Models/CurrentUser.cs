namespace GAI.Models;

/// <summary>Текущий пользователь и его роли.</summary>
public class CurrentUser
{
    public int UserID { get; init; }
    public string Login { get; init; } = "";
    public string FullName { get; init; } = "";
    public int? DepartmentID { get; init; }
    public string DepartmentName { get; init; } = "";
    public HashSet<string> Roles { get; } = new(StringComparer.OrdinalIgnoreCase);

    public bool IsInRole(string role) => Roles.Contains(role);
    public bool IsAdmin => IsInRole("ADMIN");
    public bool IsOperator => IsInRole("OPERATOR");
    public bool IsInspector => IsInRole("INSPECTOR");
    public bool IsManager => IsInRole("MANAGER");

    public string RoleDisplay
    {
        get
        {
            var names = new List<string>();
            if (IsAdmin) names.Add("Администратор");
            if (IsOperator) names.Add("Оператор");
            if (IsInspector) names.Add("Инспектор");
            if (IsManager) names.Add("Руководитель");
            return names.Count == 0 ? "Без роли" : string.Join(", ", names);
        }
    }

    public string Initials
    {
        get
        {
            var parts = FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return "?";
            return parts.Length == 1 ? parts[0][..1].ToUpper() : (parts[0][..1] + parts[1][..1]).ToUpper();
        }
    }
}

/// <summary>Глобальная сессия приложения.</summary>
public static class Session
{
    public static CurrentUser Current { get; set; }
    public static bool IsAuthenticated => Current != null;
}
