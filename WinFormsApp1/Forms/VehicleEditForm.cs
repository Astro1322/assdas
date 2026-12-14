using System.Data;
using GAI.Models;
using GAI.Services;
using GAI.Ui;

namespace GAI.Forms;

public partial class VehicleEditForm : Form
{
    private readonly int _vehicleId;
    private Vehicle _vehicle;

    /// <summary>Идентификатор сохранённого автомобиля — для выбора в вызывающей форме.</summary>
    public int VehicleId => _vehicle.VehicleID;

    /// <summary>Владелец автомобиля после сохранения (0 — не указан).</summary>
    public int OwnerId => _vehicle.CurrentOwnerID ?? 0;

    public VehicleEditForm(int vehicleId, int ownerId = 0)
    {
        _vehicleId = vehicleId;
        InitializeComponent();
        Ui.Ui.PlaceDialogButtons(this, btnSave, btnCancel);
        Ui.Ui.StyleTabs(tabs);
        _vehicle = vehicleId > 0
            ? VehicleService.Get(vehicleId)
            : new Vehicle { CurrentOwnerID = ownerId > 0 ? ownerId : null };
        if (_vehicle == null) throw new InvalidOperationException("Автомобиль не найден.");

        Text = vehicleId > 0 ? "Карточка автомобиля" : "Новый автомобиль";
        lblHeader.Text = vehicleId > 0 ? "Автомобиль №" + vehicleId : "Добавление автомобиля";

        Ui.Ui.Bind(cboBrand, LookupService.Brands(), _vehicle.BrandID > 0 ? _vehicle.BrandID : null);
        cboBrand.SelectedIndexChanged += (_, _) =>
        {
            if (cboBrand.SelectedItem is LookupItem brand)
                Ui.Ui.Bind(cboModel, LookupService.Models(brand.Id), _vehicle.ModelID > 0 ? _vehicle.ModelID : null);
        };
        if (cboBrand.SelectedItem is LookupItem initialBrand)
            Ui.Ui.Bind(cboModel, LookupService.Models(initialBrand.Id), _vehicle.ModelID > 0 ? _vehicle.ModelID : null);

        Ui.Ui.Bind(cboColor, LookupService.Colors(), _vehicle.ColorID, allowEmpty: true, emptyText: "Не указан");
        Ui.Ui.Bind(cboCategory, LookupService.Categories(), _vehicle.CategoryID, allowEmpty: true);
        Ui.Ui.Bind(cboType, LookupService.VehicleTypes(), _vehicle.VehicleTypeID, allowEmpty: true);
        LoadOwners();

        txtVin.Text = _vehicle.VIN;
        txtBody.Text = _vehicle.BodyNumber;
        txtChassis.Text = _vehicle.ChassisNumber;
        txtEngine.Text = _vehicle.EngineNumber;
        txtRegNumber.Text = _vehicle.RegistrationNumber;
        txtYear.Text = _vehicle.ManufactureYear?.ToString() ?? "";
        txtMileage.Text = _vehicle.Mileage?.ToString() ?? "";
        chkDisposed.Checked = _vehicle.IsDisposed;

        btnSave.Click += (_, _) => Save();
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        btnAddDoc.Click += (_, _) => AddDocument();
        btnAttachDoc.Click += (_, _) => AttachDocuments();
        btnOpenDoc.Click += (_, _) => OpenDocument();
        btnEditDoc.Click += (_, _) => EditDocument();
        gridDocuments.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) EditDocument(); };
        btnAddPlate.Click += (_, _) => AddPlate();
        btnEditPlate.Click += (_, _) => EditPlate();
        gridPlates.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) EditPlate(); };
        AcceptButton = btnSave;
        CancelButton = btnCancel;

        if (!(Session.Current.IsOperator || Session.Current.IsAdmin))
        {
            btnSave.Enabled = false;
            btnAddPlate.Enabled = btnEditPlate.Enabled = false;
        }
        if (_vehicleId > 0) LoadRelated();
    }

    private void LoadOwners()
    {
        var list = new List<LookupItem>();
        foreach (System.Data.DataRow r in OwnerService.Search().Rows)
            list.Add(new LookupItem { Id = Convert.ToInt32(r["OwnerID"]), Name = Convert.ToString(r["FullName"]) });
        Ui.Ui.Bind(cboOwner, list, _vehicle.CurrentOwnerID, allowEmpty: true, emptyText: "Не указан");
    }

    private void LoadRelated()
    {
        gridDocuments.DataSource = DocumentService.ForVehicle(_vehicleId);
        Ui.Ui.HideColumns(gridDocuments, "DocumentID", "DocumentTypeID", "DocumentStatusID", "OwnerID", "VehicleID", "FilePath", "OwnerName");
        gridApplications.DataSource = VehicleService.Applications(_vehicleId);
        gridOwnership.DataSource = OwnershipService.VehicleOwners(_vehicleId);
        Ui.Ui.HideColumns(gridOwnership, "OwnershipID", "OwnerID");
        Ui.Ui.DateColumns(gridOwnership, "OwnershipFrom", "OwnershipTo");
        gridPlates.DataSource = PlateService.ForVehicle(_vehicleId);
        Ui.Ui.HideColumns(gridPlates, "PlateID", "PlateTypeID", "PlateStatusID", "OwnerID", "VehicleID",
            "OwnerName", "VehicleDisplay", "VehicleRegNumber", "Notes");
        Ui.Ui.DateColumns(gridPlates, "IssueDate", "ExpiryDate");
    }

    private void Save()
    {
        try
        {
            if (cboBrand.SelectedItem is not LookupItem brand) throw new InvalidOperationException("Выберите марку.");
            if (cboModel.SelectedItem is not LookupItem model) throw new InvalidOperationException("Выберите модель.");

            _vehicle.BrandID = brand.Id;
            _vehicle.ModelID = model.Id;
            _vehicle.VIN = txtVin.Text.Trim().ToUpperInvariant();
            _vehicle.BodyNumber = txtBody.Text.Trim();
            _vehicle.ChassisNumber = txtChassis.Text.Trim();
            _vehicle.EngineNumber = txtEngine.Text.Trim();
            _vehicle.RegistrationNumber = txtRegNumber.Text.Trim().ToUpperInvariant();
            _vehicle.ColorID = NullableId(cboColor);
            _vehicle.CategoryID = NullableId(cboCategory);
            _vehicle.VehicleTypeID = NullableId(cboType);
            _vehicle.CurrentOwnerID = NullableId(cboOwner);
            _vehicle.ManufactureYear = string.IsNullOrWhiteSpace(txtYear.Text) ? null : int.Parse(txtYear.Text.Trim());
            _vehicle.Mileage = string.IsNullOrWhiteSpace(txtMileage.Text) ? null : int.Parse(txtMileage.Text.Trim());
            _vehicle.IsDisposed = chkDisposed.Checked;

            _vehicle.VehicleID = VehicleService.Save(_vehicle);
            if (_vehicleId == 0)
            {
                DialogResult = DialogResult.OK;
                Close();
                return;
            }
            lblHeader.Text = "Автомобиль №" + _vehicle.VehicleID;
            LoadRelated();
            Ui.Ui.Info("Данные автомобиля сохранены.");
        }
        catch (FormatException)
        {
            Ui.Ui.Error("Год выпуска и пробег должны быть целыми числами.");
        }
        catch (Exception ex)
        {
            Ui.Ui.Error(ex.Message);
        }
    }

    private static int? NullableId(ComboBox combo) =>
        combo.SelectedItem is LookupItem item && item.Id > 0 ? item.Id : null;

    private void AddDocument()
    {
        if (_vehicle.VehicleID == 0)
        {
            Ui.Ui.Warning("Сначала сохраните автомобиль.");
            return;
        }
        using var form = new AddDocumentForm(null, _vehicle.VehicleID);
        if (form.ShowDialog(this) == DialogResult.OK) LoadRelated();
    }

    private void OpenDocument()
    {
        if (gridDocuments.CurrentRow?.DataBoundItem is not DataRowView view) return;
        try { DocumentService.Open(Ui.Ui.Display(view["FilePath"])); }
        catch (Exception ex) { Ui.Ui.Error(ex.Message); }
    }

    private void AttachDocuments()
    {
        if (_vehicle.VehicleID == 0)
        {
            Ui.Ui.Warning("Сначала сохраните автомобиль.");
            return;
        }
        using var form = new AttachVehicleDocumentForm(_vehicle.VehicleID);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            // Владелец мог подхватиться из документа — обновляем карточку целиком.
            _vehicle = VehicleService.Get(_vehicleId) ?? _vehicle;
            LoadOwners();
            LoadRelated();
        }
    }

    private void EditDocument()
    {
        if (gridDocuments.CurrentRow?.DataBoundItem is not DataRowView view)
        {
            Ui.Ui.Warning("Выберите документ в списке.");
            return;
        }
        using var form = new AddDocumentForm(null, _vehicle.VehicleID, null, Convert.ToInt32(view["DocumentID"]));
        if (form.ShowDialog(this) == DialogResult.OK) LoadRelated();
    }

    private void AddPlate()
    {
        if (_vehicle.VehicleID == 0)
        {
            Ui.Ui.Warning("Сначала сохраните автомобиль.");
            return;
        }
        using var form = new PlateEditForm(0, _vehicle.CurrentOwnerID, _vehicle.VehicleID);
        if (form.ShowDialog(this) == DialogResult.OK) LoadRelated();
    }

    private void EditPlate()
    {
        if (gridPlates.CurrentRow?.DataBoundItem is not DataRowView view)
        {
            Ui.Ui.Warning("Выберите номер в списке.");
            return;
        }
        using var form = new PlateEditForm(Convert.ToInt32(view["PlateID"]));
        if (form.ShowDialog(this) == DialogResult.OK) LoadRelated();
    }
}
