using GAI.Data;
using GAI.Forms;
using GAI.Ui;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        Application.ThreadException += (_, e) => Ui.Error(e.Exception.Message);
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            Ui.Error((e.ExceptionObject as Exception)?.Message ?? "Неизвестная ошибка");

        if (!Db.TestConnection(out var error))
        {
            Ui.Error("Не удалось подключиться к базе данных GAI_RegistrationDB.\n" + error);
            return;
        }

        while (true)
        {
            using var login = new LoginForm();
            if (login.ShowDialog() != DialogResult.OK) break;

            using var main = new MainForm();
            Application.Run(main);
            if (!main.LogoutRequested) break;
        }
    }
}
