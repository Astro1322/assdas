namespace GAI;

/// <summary>Единственная строка подключения к базе данных.</summary>
public static class AppConfig
{
    public const string ConnectionString = "Server=localhost;Database=GAI_RegistrationDB;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;Connect Timeout=5";

    public const string Title = "ГАИ — Учёт транспортных средств";

    public static string DocumentsFolder
    {
        get
        {
            var dir = Path.Combine(AppContext.BaseDirectory, "Documents");
            Directory.CreateDirectory(dir);
            return dir;
        }
    }
}
