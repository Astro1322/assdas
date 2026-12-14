using GAI.Models;
using System.Data;
using GAI.Services;
using GAI.Ui;

namespace GAI.Forms;

public partial class OwnersPage : UserControl, IPageRefresh
{
    public OwnersPage()
    {
        InitializeComponent();
        txtSearch.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) Reload(); };
        btnFind.Click += (_, _) => Reload();
        btnRefresh.Click += (_, _) => Reload();
        btnAdd.Click += (_, _) => Edit(0);
        btnEdit.Click += (_, _) => EditSelected();
        btnDelete.Click += (_, _) => DeleteSelected();
        grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) EditSelected(); };

        if (!(Session.Current.IsOperator || Session.Current.IsAdmin))
        {
            btnAdd.Enabled = btnEdit.Enabled = btnDelete.Enabled = false;
        }
        if (!Session.Current.IsAdmin) btnDelete.Enabled = false;
        Reload();
    }

    public void Reload()
    {
        try
        {
            var table = OwnerService.Search(txtSearch.Text);
            grid.DataSource = table;
            Ui.Ui.HideColumns(grid, "OwnerID", "OwnerTypeID", "OwnershipTypeID", "BirthDate", "PassportSeries",
                "PassportNumber", "PassportIssuedBy", "PassportIssuedDate", "Email", "RepresentativeOf",
                "PowerOfAttorneyNumber", "PowerOfAttorneyDate", "PowerOfAttorneyExpiry", "CreatedAt");
            Ui.Ui.Weight(grid, "FullName", 220);
            Ui.Ui.Weight(grid, "OwnerTypeName", 110);
            Ui.Ui.Weight(grid, "OwnershipTypeName", 120);
            Ui.Ui.Weight(grid, "INN", 110);
            Ui.Ui.Weight(grid, "Address", 200);
            Ui.Ui.Weight(grid, "Phone", 120);
            Ui.Ui.Weight(grid, "VehiclesCount", 80);
            Ui.Ui.Weight(grid, "IsActive", 70);
            lblCount.Text = "Найдено владельцев: " + table.Rows.Count;
        }
        catch (Exception ex)
        {
            Ui.Ui.Error(ex.Message);
        }
    }


    private int SelectedId() => Ui.Ui.SelectedId(grid, "OwnerID");

    private void EditSelected()
    {
        var id = SelectedId();
        if (id == 0) { Ui.Ui.Warning("Выберите владельца в списке."); return; }
        Edit(id);
    }

    private void Edit(int id)
    {
        using var form = new OwnerEditForm(id);
        if (form.ShowDialog(this) == DialogResult.OK) Reload();
    }

    private void DeleteSelected()
    {
        var id = SelectedId();
        if (id == 0) { Ui.Ui.Warning("Выберите владельца."); return; }
        if (!Ui.Ui.Confirm("Удалить владельца? Действие нельзя отменить.", "Удаление")) return;
        try
        {
            OwnerService.Delete(id);
            Reload();
        }
        catch (Exception ex) { Ui.Ui.Error(ex.Message); }
    }
}
