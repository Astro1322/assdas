using GAI.Models;
using System.Data;
using GAI.Services;
using GAI.Ui;

namespace GAI.Forms;

public partial class VehiclesPage : UserControl, IPageRefresh
{
    public VehiclesPage()
    {
        InitializeComponent();
        txtSearch.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) Reload(); };
        btnFind.Click += (_, _) => Reload();
        btnRefresh.Click += (_, _) => Reload();
        btnAdd.Click += (_, _) => Edit(0);
        btnEdit.Click += (_, _) => EditSelected();
        btnDispose.Click += (_, _) => ToggleDisposed();
        grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) EditSelected(); };

        Ui.Ui.Bind(cboBrand, LookupService.Brands(), allowEmpty: true);
        cboBrand.SelectedIndexChanged += (_, _) =>
        {
            if (cboBrand.SelectedItem is LookupItem brand)
                Ui.Ui.Bind(cboModel, LookupService.Models(brand.Id), allowEmpty: true, emptyText: "Все модели");
        };

        if (!(Session.Current.IsOperator || Session.Current.IsAdmin))
            btnAdd.Enabled = btnEdit.Enabled = btnDispose.Enabled = false;
        Reload();
    }

    public void Reload()
    {
        try
        {
            var brandId = Ui.Ui.SelectedId(cboBrand);
            var table = VehicleService.Search(txtSearch.Text, brandId == 0 ? null : brandId);
            grid.DataSource = table;
            Ui.Ui.HideColumns(grid, "VehicleID", "BrandID", "ModelID", "ColorID", "CategoryID", "VehicleTypeID", "CurrentOwnerID",
                "BodyNumber", "ChassisNumber", "EngineNumber");
            Ui.Ui.Weight(grid, "VIN", 140);
            Ui.Ui.Weight(grid, "RegistrationNumber", 100);
            Ui.Ui.Weight(grid, "BrandName", 90);
            Ui.Ui.Weight(grid, "ModelName", 100);
            Ui.Ui.Weight(grid, "ManufactureYear", 60);
            Ui.Ui.Weight(grid, "ColorName", 80);
            Ui.Ui.Weight(grid, "CategoryCode", 60);
            Ui.Ui.Weight(grid, "TypeName", 100);
            Ui.Ui.Weight(grid, "OwnerName", 160);
            Ui.Ui.Weight(grid, "Mileage", 70);
            lblCount.Text = "Найдено автомобилей: " + table.Rows.Count;
        }
        catch (Exception ex)
        {
            Ui.Ui.Error(ex.Message);
        }
    }


    private int SelectedId() => Ui.Ui.SelectedId(grid, "VehicleID");

    private void EditSelected()
    {
        var id = SelectedId();
        if (id == 0) { Ui.Ui.Warning("Выберите автомобиль в списке."); return; }
        Edit(id);
    }

    private void Edit(int id)
    {
        using var form = new VehicleEditForm(id);
        if (form.ShowDialog(this) == DialogResult.OK) Reload();
    }

    private void ToggleDisposed()
    {
        var id = SelectedId();
        if (id == 0) { Ui.Ui.Warning("Выберите автомобиль."); return; }
        var disposed = grid.CurrentRow?.DataBoundItem is DataRowView view &&
                       Convert.ToBoolean(view["IsDisposed"]);
        var question = disposed
            ? "Вернуть автомобиль в учёт?"
            : "Отметить автомобиль как утилизированный?";
        if (!Ui.Ui.Confirm(question, "Изменение статуса")) return;
        try
        {
            VehicleService.SetDisposed(id, !disposed);
            Reload();
        }
        catch (Exception ex) { Ui.Ui.Error(ex.Message); }
    }
}
