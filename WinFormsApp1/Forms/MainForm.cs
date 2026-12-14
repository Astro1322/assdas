using GAI.Models;
using GAI.Services;
using GAI.Ui;

namespace GAI.Forms;

public partial class MainForm : Form
{
    public bool LogoutRequested { get; private set; }

    private readonly Dictionary<string, UserControl> _pages = new();
    private readonly List<(Button Button, string Key)> _navButtons = new();
    private readonly Dictionary<string, (string Title, string Subtitle)> _meta = new()
    {
        ["applications"] = ("Заявления на регистрацию", "Полный цикл: создание, проверки, передача инспектору и решение"),
        ["owners"] = ("Владельцы транспортных средств", "Физические и юридические лица, представители по доверенности"),
        ["vehicles"] = ("Транспортные средства", "Карточки автомобилей, поиск по VIN и государственному номеру"),
        ["plates"] = ("Государственные номера", "Реестр регистрационных знаков, закреплённых за владельцами и автомобилями"),
        ["documents"] = ("Документы", "Карточки документов и прикреплённые файлы"),
        ["reports"] = ("Отчёты", "Аналитика по заявлениям, документам, автопарку и госпошлинам"),
        ["employees"] = ("Сотрудники и роли", "Учётные записи, роли и блокировка доступа"),
        ["directories"] = ("Справочники", "Марки, модели, цвета, проверки и причины отказов"),
        ["audit"] = ("История действий", "Журнал операций сотрудников в системе")
    };

    public MainForm()
    {
        var user = Session.Current ?? throw new InvalidOperationException("Пользователь не авторизован.");
        InitializeComponent();

        Text = AppConfig.Title;
        WindowState = FormWindowState.Maximized;
        lblUserName.Text = user.FullName;
        lblUserRole.Text = user.RoleDisplay;
        lblAvatar.Text = user.Initials;
        lblToday.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy");

        AddNav("applications", "Заявления");
        AddNav("owners", "Владельцы");
        AddNav("vehicles", "Транспорт");
        AddNav("plates", "Гос. номера");
        AddNav("documents", "Документы");
        AddNav("reports", "Отчёты");
        AddNav("employees", "Сотрудники", user.IsAdmin);
        AddNav("directories", "Справочники", user.IsAdmin);
        AddNav("audit", "История действий", user.IsAdmin || user.IsManager);

        lnkChangePassword.LinkClicked += (_, _) =>
        {
            using var form = new ChangePasswordForm();
            form.ShowDialog(this);
        };
        btnLogout.Click += (_, _) => Logout();
        Resize += (_, _) =>
        {
            btnLogout.Top = panelSidebar.Height - 54;
            lnkChangePassword.Top = panelSidebar.Height - 84;
            navFlow.Height = Math.Max(80, lnkChangePassword.Top - navFlow.Top - 12);
            lblToday.Left = panelHeader.Width - lblToday.Width - 32;
        };
        FormClosed += (_, _) => { if (Session.Current != null) AuthService.Logout(); };

        ShowPage("applications");
    }

    private void AddNav(string key, string text, bool visible = true)
    {
        if (!visible) return;
        var button = new Button
        {
            Text = "   " + text,
            Font = Theme.Base,
            ForeColor = Theme.SidebarText,
            BackColor = Theme.Navy,
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft,
            Size = new Size(236, 42),
            Margin = new Padding(0, 1, 0, 1),
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = Theme.NavyLight;
        button.Click += (_, _) => ShowPage(key);
        navFlow.Controls.Add(button);
        _navButtons.Add((button, key));
    }

    private void ShowPage(string key)
    {
        try
        {
            if (!_pages.TryGetValue(key, out var page))
            {
                page = CreatePage(key);
                if (page == null) return;
                page.Dock = DockStyle.Fill;
                _pages[key] = page;
                panelContent.Controls.Add(page);
            }

            foreach (Control control in panelContent.Controls) control.Visible = control == page;
            page.Visible = true;

            var meta = _meta[key];
            lblPageTitle.Text = meta.Title;
            lblPageSubtitle.Text = meta.Subtitle;

            foreach (var (button, navKey) in _navButtons)
            {
                var active = navKey == key;
                button.BackColor = active ? Theme.Accent : Theme.Navy;
                button.ForeColor = active ? Color.White : Theme.SidebarText;
                button.FlatAppearance.MouseOverBackColor = active ? Theme.AccentDark : Theme.NavyLight;
            }

            if (page is IPageRefresh refresh) refresh.Reload();
        }
        catch (Exception ex)
        {
            Ui.Ui.Error("Не удалось открыть раздел: " + ex.Message);
        }
    }

    private UserControl CreatePage(string key) => key switch
    {
        "applications" => new ApplicationsPage(),
        "owners" => new OwnersPage(),
        "vehicles" => new VehiclesPage(),
        "plates" => new PlatesPage(),
        "documents" => new DocumentsPage(),
        "reports" => new ReportsPage(),
        "employees" => new EmployeesPage(),
        "directories" => new DirectoriesPage(),
        "audit" => new AuditPage(),
        _ => null
    };

    private void Logout()
    {
        if (!Ui.Ui.Confirm("Выйти из учётной записи?", "Выход")) return;
        AuthService.Logout();
        LogoutRequested = true;
        Close();
    }
}

public interface IPageRefresh
{
    void Reload();
}
