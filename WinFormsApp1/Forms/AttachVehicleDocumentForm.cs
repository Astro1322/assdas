using System.Data;
using GAI.Services;
using GAI.Ui;

namespace GAI.Forms;

public partial class AttachVehicleDocumentForm : Form
{
    private readonly int _vehicleId;
    private DataTable _table;

    public AttachVehicleDocumentForm(int vehicleId)
    {
        _vehicleId = vehicleId;
        InitializeComponent();
        Ui.Ui.PlaceDialogButtons(this, btnAttach, btnCancel);

        var vehicle = VehicleService.Get(vehicleId);
        if (vehicle != null)
        {
            var name = string.Join(" ", new[] { vehicle.RegistrationNumber, vehicle.BrandName, vehicle.ModelName }
                .Where(part => !string.IsNullOrWhiteSpace(part)));
            lblVehicle.Text = string.IsNullOrWhiteSpace(name)
                ? "Автомобиль №" + vehicleId
                : "Автомобиль: " + name + (string.IsNullOrWhiteSpace(vehicle.VIN) ? "" : "   VIN: " + vehicle.VIN);
        }

        grid.MultiSelect = true;
        grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) Attach(); };
        btnAttach.Click += (_, _) => Attach();
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        AcceptButton = btnAttach;
        CancelButton = btnCancel;
        Reload();
    }

    private void Reload()
    {
        try
        {
            _table = DocumentService.AvailableForVehicle(_vehicleId);
            grid.DataSource = _table;
            if (grid.Columns["DocumentID"] != null) grid.Columns["DocumentID"].Visible = false;
            lblCount.Text = "Доступно документов: " + _table.Rows.Count;
            btnAttach.Enabled = _table.Rows.Count > 0;
        }
        catch (Exception ex)
        {
            Ui.Ui.Error(ex.Message);
        }
    }

    private void Attach()
    {
        var selected = grid.SelectedRows
            .Cast<DataGridViewRow>()
            .Select(row => row.DataBoundItem)
            .OfType<DataRowView>()
            .Select(view => Convert.ToInt32(view["DocumentID"]))
            .Distinct()
            .ToList();
        if (selected.Count == 0 && grid.CurrentRow?.DataBoundItem is DataRowView current)
            selected.Add(Convert.ToInt32(current["DocumentID"]));
        if (selected.Count == 0)
        {
            Ui.Ui.Warning("Выберите документ.");
            return;
        }

        var moving = _table.Rows
            .Cast<DataRow>()
            .Where(row => selected.Contains(Convert.ToInt32(row["DocumentID"])))
            .Count(row => !string.IsNullOrWhiteSpace(Convert.ToString(row["CurrentVehicle"])));
        if (moving > 0 && !Ui.Ui.Confirm(
                $"Документов, привязанных к другим автомобилям: {moving}. Они будут перемещены. Продолжить?",
                "Прикрепление документов"))
            return;

        try
        {
            foreach (var id in selected) DocumentService.AttachToVehicle(_vehicleId, id);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            Ui.Ui.Error(ex.Message);
        }
    }
}
