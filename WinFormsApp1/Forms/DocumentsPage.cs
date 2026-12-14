using GAI.Models;
using System.Data;
using GAI.Data;
using GAI.Services;
using GAI.Ui;

namespace GAI.Forms;

public partial class DocumentsPage : UserControl, IPageRefresh
{
    public DocumentsPage()
    {
        InitializeComponent();
        txtSearch.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) Reload(); };
        btnFind.Click += (_, _) => Reload();
        btnRefresh.Click += (_, _) => Reload();
        btnAdd.Click += (_, _) => AddDocument();
        btnEdit.Click += (_, _) => EditDocument();
        btnOpen.Click += (_, _) => OpenDocument();
        btnStatus.Click += (_, _) => ChangeStatus();
        grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) OpenDocument(); };
        cboType.SelectedIndexChanged += (_, _) => Reload();

        Ui.Ui.Bind(cboStatus, LookupService.DocumentStatuses(), allowEmpty: true);
        Ui.Ui.Bind(cboType, LookupService.DocumentTypes(), allowEmpty: true, emptyText: "Все виды");
        if (!(Session.Current.IsOperator || Session.Current.IsAdmin))
            btnAdd.Enabled = false;
        Reload();
    }

    public void Reload()
    {
        try
        {
            var sql = @"
SELECT d.DocumentID, d.DocumentStatusID, dt.Name AS DocumentTypeName, d.DocumentNumber, d.Series, d.IssuedBy, d.IssuedDate,
       d.ExpiryDate, ds.Name AS StatusName, ISNULL(o.FullName, N'') AS OwnerName,
       ISNULL(v.RegistrationNumber, N'') AS RegistrationNumber, u.FullName AS UploadedByName, d.UploadedAt,
       ISNULL(f.FileName, N'') AS FileName, ISNULL(f.FilePath, N'') AS FilePath, d.Notes
FROM dbo.Documents d
JOIN dbo.DocumentTypes dt ON dt.DocumentTypeID=d.DocumentTypeID
JOIN dbo.DocumentStatuses ds ON ds.DocumentStatusID=d.DocumentStatusID
LEFT JOIN dbo.Owners o ON o.OwnerID=d.OwnerID
LEFT JOIN dbo.Vehicles v ON v.VehicleID=d.VehicleID
LEFT JOIN dbo.Users u ON u.UserID=d.UploadedBy
OUTER APPLY (SELECT TOP 1 FileName, FilePath FROM dbo.DocumentFiles f
             WHERE f.DocumentID=d.DocumentID ORDER BY f.FileID) f
WHERE (@text=N'' OR d.DocumentNumber LIKE @like OR d.Series LIKE @like OR dt.Name LIKE @like
       OR o.FullName LIKE @like OR v.VIN LIKE @like)
  AND (@status=0 OR d.DocumentStatusID=@status)
  AND (@type=0 OR d.DocumentTypeID=@type)
ORDER BY d.UploadedAt DESC";
            var status = Ui.Ui.SelectedId(cboStatus);
            var type = Ui.Ui.SelectedId(cboType);
            var table = Db.Query(sql,
                Db.P("@text", txtSearch.Text), Db.P("@like", "%" + txtSearch.Text.Trim() + "%"),
                Db.P("@status", status), Db.P("@type", type));
            grid.DataSource = table;
            Ui.Ui.HideColumns(grid, "DocumentID", "DocumentStatusID", "FilePath", "IssuedBy", "UploadedByName", "UploadedAt", "Notes");
            Ui.Ui.Weight(grid, "DocumentTypeName", 150);
            Ui.Ui.Weight(grid, "DocumentNumber", 120);
            Ui.Ui.Weight(grid, "Series", 70);
            Ui.Ui.Weight(grid, "IssuedDate", 100);
            Ui.Ui.Weight(grid, "ExpiryDate", 100);
            Ui.Ui.Weight(grid, "StatusName", 100);
            Ui.Ui.Weight(grid, "OwnerName", 180);
            Ui.Ui.Weight(grid, "RegistrationNumber", 110);
            Ui.Ui.Weight(grid, "FileName", 150);
            lblCount.Text = type == 0
                ? "Найдено документов: " + table.Rows.Count
                : "Найдено документов по виду «" + (cboType.SelectedItem as LookupItem)?.Name + "»: " + table.Rows.Count;
        }
        catch (Exception ex)
        {
            Ui.Ui.Error(ex.Message);
        }
    }


    private int SelectedId() => Ui.Ui.SelectedId(grid, "DocumentID");

    private void AddDocument()
    {
        using var form = new AddDocumentForm(null, null);
        if (form.ShowDialog(this) == DialogResult.OK) Reload();
    }

    private void EditDocument()
    {
        var id = SelectedId();
        if (id == 0) { Ui.Ui.Warning("Выберите документ."); return; }
        using var form = new AddDocumentForm(null, null, null, id);
        if (form.ShowDialog(this) == DialogResult.OK) Reload();
    }

    private void OpenDocument()
    {
        if (grid.CurrentRow?.DataBoundItem is not DataRowView view) return;
        try { DocumentService.Open(Ui.Ui.Display(view["FilePath"])); }
        catch (Exception ex) { Ui.Ui.Error(ex.Message); }
    }

    private void ChangeStatus()
    {
        var id = SelectedId();
        if (id == 0) { Ui.Ui.Warning("Выберите документ."); return; }
        var current = CurrentStatusId();
        var status = Ui.Ui.Pick("Новый статус документа", "Смена статуса",
            LookupService.DocumentStatuses(), "Выберите статус", current);
        if (status == null) return;
        try
        {
            DocumentService.SetStatus(id, status.Id);
            Reload();
        }
        catch (Exception ex) { Ui.Ui.Error(ex.Message); }
    }

    private int CurrentStatusId() =>
        grid.CurrentRow?.DataBoundItem is DataRowView view && view.Row.Table.Columns.Contains("DocumentStatusID")
            ? Convert.ToInt32(view["DocumentStatusID"])
            : 0;
}
