using System.Data;
using GAI.Models;
using GAI.Services;
using GAI.Ui;

namespace GAI.Forms;

public partial class PlatesPage : UserControl, IPageRefresh
{
    public PlatesPage()
    {
        InitializeComponent();
        txtSearch.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) Reload(); };
        btnFind.Click += (_, _) => Reload();
        btnRefresh.Click += (_, _) => Reload();
        btnAdd.Click += (_, _) => Edit(0);
        btnEdit.Click += (_, _) => EditSelected();
        btnDelete.Click += (_, _) => DeleteSelected();
        grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) EditSelected(); };

        Ui.Ui.Bind(cboStatus, LookupService.PlateStatuses(), allowEmpty: true, emptyText: "Все статусы");
        Ui.Ui.Bind(cboType, LookupService.PlateTypes(), allowEmpty: true, emptyText: "Все типы");
        cboStatus.SelectedIndexChanged += (_, _) => Reload();
        cboType.SelectedIndexChanged += (_, _) => Reload();

        if (!(Session.Current.IsOperator || Session.Current.IsAdmin))
            btnAdd.Enabled = btnEdit.Enabled = btnDelete.Enabled = false;
        Reload();
    }

    public void Reload()
    {
        try
        {
            var table = PlateService.Search(txtSearch.Text, Ui.Ui.SelectedId(cboStatus), Ui.Ui.SelectedId(cboType));
            grid.DataSource = table;
            Ui.Ui.HideColumns(grid, "PlateID", "PlateTypeID", "PlateStatusID", "OwnerID", "VehicleID", "VehicleRegNumber", "Notes");
            Ui.Ui.Weight(grid, "PlateNumber", 90);
            Ui.Ui.Weight(grid, "RegionCode", 45);
            Ui.Ui.Weight(grid, "PlateTypeName", 110);
            Ui.Ui.Weight(grid, "PlateStatusName", 100);
            Ui.Ui.Weight(grid, "OwnerName", 160);
            Ui.Ui.Weight(grid, "VehicleDisplay", 160);
            Ui.Ui.Weight(grid, "IssueDate", 70);
            Ui.Ui.Weight(grid, "ExpiryDate", 70);
            Ui.Ui.Weight(grid, "IssuedBy", 140);
            Ui.Ui.DateColumns(grid, "IssueDate", "ExpiryDate");
            lblCount.Text = "Найдено номеров: " + table.Rows.Count;
        }
        catch (Exception ex)
        {
            Ui.Ui.Error(ex.Message);
        }
    }



    private int SelectedId() => Ui.Ui.SelectedId(grid, "PlateID");

    private void EditSelected()
    {
        var id = SelectedId();
        if (id == 0) { Ui.Ui.Warning("Выберите номер в списке."); return; }
        Edit(id);
    }

    private void Edit(int id)
    {
        using var form = new PlateEditForm(id);
        if (form.ShowDialog(this) == DialogResult.OK) Reload();
    }

    private void DeleteSelected()
    {
        var id = SelectedId();
        if (id == 0) { Ui.Ui.Warning("Выберите номер в списке."); return; }
        if (!Ui.Ui.Confirm("Удалить номерной знак из реестра?", "Удаление")) return;
        try
        {
            PlateService.Delete(id);
            Reload();
        }
        catch (Exception ex) { Ui.Ui.Error(ex.Message); }
    }
}
