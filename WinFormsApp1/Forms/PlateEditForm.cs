using GAI.Models;
using GAI.Services;
using GAI.Ui;

namespace GAI.Forms;

public partial class PlateEditForm : Form
{
    private readonly int _plateId;
    private LicensePlate _plate;
    private List<VehicleLookupItem> _vehicles = new();
    private bool _syncing;

    public PlateEditForm(int plateId, int? ownerId = null, int? vehicleId = null)
    {
        _plateId = plateId;
        InitializeComponent();
        Ui.Ui.PlaceDialogButtons(this, btnSave, btnCancel);
        _plate = plateId > 0 ? PlateService.Get(plateId) : new LicensePlate();
        if (_plate == null) throw new InvalidOperationException("Номерной знак не найден.");

        if (plateId == 0)
        {
            _plate.OwnerID = ownerId;
            _plate.VehicleID = vehicleId;
        }

        Text = plateId > 0 ? "Государственный номер" : "Новый государственный номер";
        lblHeader.Text = plateId > 0 ? "Государственный номер №" + plateId : "Регистрация государственного номера";

        Ui.Ui.Bind(cboType, LookupService.PlateTypes(), _plate.PlateTypeID > 0 ? _plate.PlateTypeID : 1);
        Ui.Ui.Bind(cboStatus, LookupService.PlateStatuses(), _plate.PlateStatusID > 0 ? _plate.PlateStatusID : 2);
        LoadRegions();
        LoadOwners();
        LoadVehicles();

        txtNumber.Text = _plate.PlateNumber;
        txtIssuedBy.Text = _plate.IssuedBy;
        txtNotes.Text = _plate.Notes;
        dtIssue.Checked = _plate.IssueDate.HasValue;
        if (_plate.IssueDate.HasValue) dtIssue.Value = _plate.IssueDate.Value;
        dtExpiry.Checked = _plate.ExpiryDate.HasValue;
        if (_plate.ExpiryDate.HasValue) dtExpiry.Value = _plate.ExpiryDate.Value;

        cboVehicle.SelectedIndexChanged += (_, _) => SyncOwnerFromVehicle();
        btnGenerate.Click += (_, _) => GenerateNumber();
        btnSave.Click += (_, _) => Save();
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        AcceptButton = btnSave;
        CancelButton = btnCancel;

        if (!(Session.Current.IsOperator || Session.Current.IsAdmin))
        {
            btnSave.Enabled = false;
            btnGenerate.Enabled = false;
        }
    }

    private void LoadRegions()
    {
        var regions = RegionService.All;
        cboRegion.DataSource = null;
        cboRegion.DisplayMember = nameof(RegionInfo.Display);
        cboRegion.Items.Clear();
        foreach (var region in regions) cboRegion.Items.Add(region);

        var current = PlateService.NormalizeRegion(_plate.RegionCode);
        if (current.Length == 1) current = current.PadLeft(2, '0');
        var selected = regions.FirstOrDefault(r => r.Code == current)
                       ?? regions.FirstOrDefault(r => r.Code == "77");
        if (selected != null) cboRegion.SelectedItem = selected;
        else if (regions.Count > 0) cboRegion.SelectedIndex = 0;
    }

    private void LoadOwners()
    {
        var list = LookupService.Owners();
        Ui.Ui.Bind(cboOwner, list, _plate.OwnerID, allowEmpty: true, emptyText: "Не указан");
    }

    private void LoadVehicles()
    {
        _vehicles = LookupService.Vehicles();
        var list = new List<LookupItem>();
        foreach (var v in _vehicles) list.Add(v);
        Ui.Ui.Bind(cboVehicle, list, _plate.VehicleID, allowEmpty: true, emptyText: "Не привязан к автомобилю");
    }

    private void SyncOwnerFromVehicle()
    {
        if (_syncing) return;
        var vehicleId = Ui.Ui.SelectedId(cboVehicle);
        if (vehicleId <= 0) return;
        var vehicle = _vehicles.FirstOrDefault(v => v.Id == vehicleId);
        if (vehicle == null || vehicle.OwnerId <= 0) return;

        var currentOwner = Ui.Ui.SelectedId(cboOwner);
        if (currentOwner == 0)
        {
            _syncing = true;
            SelectOwner(vehicle.OwnerId);
            _syncing = false;
        }
    }

    private void SelectOwner(int ownerId)
    {
        foreach (var item in cboOwner.Items)
        {
            if (item is LookupItem li && li.Id == ownerId)
            {
                cboOwner.SelectedItem = item;
                return;
            }
        }
    }

    private void GenerateNumber()
    {
        try
        {
            var region = SelectedRegionCode();
            if (string.IsNullOrWhiteSpace(region))
            {
                Ui.Ui.Warning("Сначала выберите регион.");
                return;
            }
            txtNumber.Text = PlateService.GenerateUniqueNumber(region, _plate.PlateID);
        }
        catch (Exception ex)
        {
            Ui.Ui.Error(ex.Message);
        }
    }

    private string SelectedRegionCode()
    {
        if (cboRegion.SelectedItem is RegionInfo info) return info.Code;
        return PlateService.NormalizeRegion(cboRegion.Text);
    }

    private void Save()
    {
        try
        {
            _plate.PlateNumber = txtNumber.Text;
            _plate.RegionCode = SelectedRegionCode();
            _plate.PlateTypeID = Ui.Ui.SelectedId(cboType);
            _plate.PlateStatusID = Ui.Ui.SelectedId(cboStatus);
            var ownerId = Ui.Ui.SelectedId(cboOwner);
            var vehicleId = Ui.Ui.SelectedId(cboVehicle);
            _plate.OwnerID = ownerId > 0 ? ownerId : null;
            _plate.VehicleID = vehicleId > 0 ? vehicleId : null;
            if (_plate.OwnerID is null && _plate.VehicleID is int vid)
            {
                var vehicle = _vehicles.FirstOrDefault(v => v.Id == vid);
                if (vehicle != null && vehicle.OwnerId > 0) _plate.OwnerID = vehicle.OwnerId;
            }
            if (_plate.OwnerID is null)
                throw new InvalidOperationException("Выберите владельца номера или автомобиль с указанным владельцем.");
            _plate.IssueDate = dtIssue.Checked ? dtIssue.Value.Date : null;
            _plate.ExpiryDate = dtExpiry.Checked ? dtExpiry.Value.Date : null;
            _plate.IssuedBy = txtIssuedBy.Text;
            _plate.Notes = txtNotes.Text;

            _plate.PlateID = PlateService.Save(_plate);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            Ui.Ui.Error(ex.Message);
        }
    }
}
