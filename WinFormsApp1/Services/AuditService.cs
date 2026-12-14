using GAI.Data;
using GAI.Models;

namespace GAI.Services;

/// <summary>Журнал действий пользователей.</summary>
public static class AuditService
{
    public static void Log(string action, string entity = null, object entityId = null, string details = null)
    {
        try
        {
            var user = Session.Current;
            Db.Execute(
                @"INSERT INTO dbo.AuditLog (UserID, UserLogin, Action, Entity, EntityID, Details)
                  VALUES (@userId, @login, @action, @entity, @entityId, @details)",
                Db.P("@userId", user?.UserID),
                Db.P("@login", user?.Login),
                Db.P("@action", action),
                Db.P("@entity", entity),
                Db.P("@entityId", entityId?.ToString()),
                Db.P("@details", details));
        }
        catch
        {
            // Журнал не должен ломать основной сценарий.
        }
    }
}
