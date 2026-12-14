using System.Data;
using GAI.Services;
using GAI.Ui;

namespace GAI.Forms;

public partial class AttachDocumentForm : Form
{
    private readonly int _applicationId;

    public AttachDocumentForm(int applicationId)
    {
        _applicationId = applicationId;
        InitializeComponent();
        Ui.Ui.PlaceDialogButtons(this, btnAttach, btnCancel);
        grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) Attach(); };
        btnAttach.Click += (_, _) => Attach();
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        AcceptButton = btnAttach;
        CancelButton = btnCancel;
        Reload();
    }

    private void Reload()
    {
        var table = DocumentService.Available(_applicationId);
        var attached = DocumentService.ForApplication(_applicationId);
        foreach (DataRow row in attached.Rows)
        {
            var found = table.Select("DocumentID=" + Convert.ToInt32(row["DocumentID"]));
            if (found.Length > 0) table.Rows.Remove(found[0]);
        }
        grid.DataSource = table;
        foreach (var name in new[] { "DocumentID", "DocumentTypeID", "DocumentStatusID", "OwnerID", "VehicleID", "FilePath", "OwnerName", "DocumentScope" })
            if (grid.Columns[name] != null) grid.Columns[name].Visible = false;
    }

    private void Attach()
    {
        if (grid.CurrentRow?.DataBoundItem is not DataRowView view)
        {
            Ui.Ui.Warning("Выберите документ.");
            return;
        }
        try
        {
            DocumentService.AttachToApplication(_applicationId, Convert.ToInt32(view["DocumentID"]));
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) { Ui.Ui.Error(ex.Message); }
    }
}
