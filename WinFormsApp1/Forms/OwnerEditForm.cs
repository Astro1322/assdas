using System.Data;
using GAI.Models;
using GAI.Services;
using GAI.Ui;

namespace GAI.Forms;

public partial class OwnerEditForm : Form
{
    private readonly int _ownerId;
    private Owner _owner;

    /// <summary>Идентификатор сохранённого владельца — для выбора в вызывающей форме.</summary>
    public int OwnerId => _owner.OwnerID;

    public OwnerEditForm(int ownerId)
    {
        _ownerId = ownerId;
        InitializeComponent();
        Ui.Ui.PlaceDialogButtons(this, btnSave, btnCancel);
        Ui.Ui.StyleTabs(tabs);
        _owner = ownerId > 0 ? OwnerService.Get(ownerId) : new Owner();
        if (_owner == null) throw new InvalidOperationException("Владелец не найден.");

        Text = ownerId > 0 ? "Карточка владельца" : "Новый владелец";
        lblHeader.Text = ownerId > 0 ? "Владелец №" + ownerId : "Регистрация нового владельца";

        Ui.Ui.Bind(cboOwnerType, LookupService.OwnerTypes(), _owner.OwnerTypeID > 0 ? _owner.OwnerTypeID : 1);
        Ui.Ui.Bind(cboOwnershipType, LookupService.OwnershipTypes(), _owner.OwnershipTypeID > 0 ? _owner.OwnershipTypeID : 1);

        txtFullName.Text = _owner.FullName;
        dtBirth.Checked = _owner.BirthDate.HasValue;
        if (_owner.BirthDate.HasValue) dtBirth.Value = _owner.BirthDate.Value;
        txtInn.Text = _owner.INN;
        txtSeries.Text = _owner.PassportSeries;
        txtNumber.Text = _owner.PassportNumber;
        txtIssuedBy.Text = _owner.PassportIssuedBy;
        dtIssued.Checked = _owner.PassportIssuedDate.HasValue;
        if (_owner.PassportIssuedDate.HasValue) dtIssued.Value = _owner.PassportIssuedDate.Value;
        txtAddress.Text = _owner.Address;
        txtPhone.Text = _owner.Phone;
        txtEmail.Text = _owner.Email;
        txtRepresentative.Text = _owner.RepresentativeOf;
        txtPoaNumber.Text = _owner.PowerOfAttorneyNumber;
        dtPoa.Checked = _owner.PowerOfAttorneyDate.HasValue;
        if (_owner.PowerOfAttorneyDate.HasValue) dtPoa.Value = _owner.PowerOfAttorneyDate.Value;
        dtPoaExpiry.Checked = _owner.PowerOfAttorneyExpiry.HasValue;
        if (_owner.PowerOfAttorneyExpiry.HasValue) dtPoaExpiry.Value = _owner.PowerOfAttorneyExpiry.Value;
        chkActive.Checked = _owner.IsActive;

        btnSave.Click += (_, _) => Save();
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        btnAddDocument.Click += (_, _) => AddDocument();
        btnOpenDocument.Click += (_, _) => OpenDocument();
        btnEditDocument.Click += (_, _) => EditDocument();
        btnDeleteDocument.Click += (_, _) => DeleteDocument();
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
        if (ownerId > 0) LoadRelated();
    }

    private void LoadRelated()
    {
        try
        {
            gridDocuments.DataSource = DocumentService.ForOwner(_ownerId);
            Ui.Ui.HideColumns(gridDocuments, "DocumentID", "DocumentTypeID", "DocumentStatusID", "OwnerID", "VehicleID", "FilePath", "OwnerName");
            gridVehicles.DataSource = OwnerService.Vehicles(_ownerId);
            Ui.Ui.HideColumns(gridVehicles, "VehicleID");
            gridOwnership.DataSource = OwnershipService.OwnerVehicles(_ownerId);
            Ui.Ui.HideColumns(gridOwnership, "OwnershipID", "VehicleID");
            Ui.Ui.DateColumns(gridOwnership, "OwnershipFrom", "OwnershipTo");
            gridPlates.DataSource = PlateService.ForOwner(_ownerId);
            Ui.Ui.HideColumns(gridPlates, "PlateID", "PlateTypeID", "PlateStatusID", "OwnerID", "VehicleID",
                "OwnerName", "VehicleRegNumber", "Notes");
            Ui.Ui.DateColumns(gridPlates, "IssueDate", "ExpiryDate");
        }
        catch (Exception ex)
        {
            Ui.Ui.Error(ex.Message);
        }
    }


    private void Save()
    {
        try
        {
            _owner.OwnerTypeID = Ui.Ui.SelectedId(cboOwnerType);
            _owner.OwnershipTypeID = Ui.Ui.SelectedId(cboOwnershipType);
            _owner.FullName = txtFullName.Text;
            _owner.BirthDate = dtBirth.Checked ? dtBirth.Value.Date : null;
            _owner.INN = txtInn.Text;
            _owner.PassportSeries = txtSeries.Text;
            _owner.PassportNumber = txtNumber.Text;
            _owner.PassportIssuedBy = txtIssuedBy.Text;
            _owner.PassportIssuedDate = dtIssued.Checked ? dtIssued.Value.Date : null;
            _owner.Address = txtAddress.Text;
            _owner.Phone = txtPhone.Text;
            _owner.Email = txtEmail.Text;
            _owner.RepresentativeOf = txtRepresentative.Text;
            _owner.PowerOfAttorneyNumber = txtPoaNumber.Text;
            _owner.PowerOfAttorneyDate = dtPoa.Checked ? dtPoa.Value.Date : null;
            _owner.PowerOfAttorneyExpiry = dtPoaExpiry.Checked ? dtPoaExpiry.Value.Date : null;
            _owner.IsActive = chkActive.Checked;

            _owner.OwnerID = OwnerService.Save(_owner);
            if (_ownerId == 0)
            {
                DialogResult = DialogResult.OK;
                Close();
                return;
            }
            lblHeader.Text = "Владелец №" + _owner.OwnerID;
            LoadRelated();
            Ui.Ui.Info("Данные владельца сохранены.");
        }
        catch (Exception ex)
        {
            Ui.Ui.Error(ex.Message);
        }
    }

    private void AddDocument()
    {
        if (_owner.OwnerID == 0)
        {
            Ui.Ui.Warning("Сначала сохраните владельца, затем добавляйте документы.");
            return;
        }
        using var form = new AddDocumentForm(_owner.OwnerID, null);
        if (form.ShowDialog(this) == DialogResult.OK) LoadRelated();
    }

    private void OpenDocument()
    {
        if (gridDocuments.CurrentRow?.DataBoundItem is not DataRowView view) return;
        try { DocumentService.Open(Ui.Ui.Display(view["FilePath"])); }
        catch (Exception ex) { Ui.Ui.Error(ex.Message); }
    }

    private void EditDocument()
    {
        if (gridDocuments.CurrentRow?.DataBoundItem is not DataRowView view)
        {
            Ui.Ui.Warning("Выберите документ в списке.");
            return;
        }
        using var form = new AddDocumentForm(_owner.OwnerID, null, null, Convert.ToInt32(view["DocumentID"]));
        if (form.ShowDialog(this) == DialogResult.OK) LoadRelated();
    }

    private void DeleteDocument()
    {
        if (gridDocuments.CurrentRow?.DataBoundItem is not DataRowView view) return;
        if (!Ui.Ui.Confirm("Удалить документ?", "Удаление")) return;
        try
        {
            DocumentService.Delete(Convert.ToInt32(view["DocumentID"]));
            LoadRelated();
        }
        catch (Exception ex) { Ui.Ui.Error(ex.Message); }
    }

    private void AddPlate()
    {
        if (_owner.OwnerID == 0)
        {
            Ui.Ui.Warning("Сначала сохраните владельца, затем добавляйте номера.");
            return;
        }
        using var form = new PlateEditForm(0, _owner.OwnerID);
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
