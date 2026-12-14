using System.Data;
using GAI.Data;
using GAI.Services;
using GAI.Ui;

namespace GAI.Forms;

public partial class AuditPage : UserControl, IPageRefresh
{
    public AuditPage()
    {
        InitializeComponent();
        txtSearch.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) Reload(); };
        btnFind.Click += (_, _) => Reload();
        btnRefresh.Click += (_, _) => Reload();
        dtFrom.Value = DateTime.Today.AddDays(-30);
        Reload();
    }

    public void Reload()
    {
        try
        {
            var table = Db.Query(@"
SELECT a.CreatedAt AS [Дата], ISNULL(u.FullName, a.UserLogin) AS [Сотрудник], a.Action AS [Действие],
       a.Entity AS [Объект], a.EntityID AS [ID объекта], a.Details AS [Подробности], a.UserLogin AS [Логин]
FROM dbo.AuditLog a
LEFT JOIN dbo.Users u ON u.UserID=a.UserID
WHERE a.CreatedAt >= @from AND a.CreatedAt < DATEADD(DAY, 1, @to)
  AND (@text=N'' OR a.Action LIKE @like OR a.Details LIKE @like OR u.FullName LIKE @like OR a.UserLogin LIKE @like)
ORDER BY a.CreatedAt DESC, a.AuditID DESC",
                Db.P("@from", dtFrom.Value.Date), Db.P("@to", dtTo.Value.Date),
                Db.P("@text", txtSearch.Text), Db.P("@like", "%" + txtSearch.Text.Trim() + "%"));
            grid.DataSource = table;
            lblCount.Text = "Записей: " + table.Rows.Count;
        }
        catch (Exception ex) { Ui.Ui.Error(ex.Message); }
    }
}
