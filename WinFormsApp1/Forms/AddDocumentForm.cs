using System.Data;
using GAI.Services;
using GAI.Ui;

namespace GAI.Forms;

public partial class AddDocumentForm : Form
{
    private readonly int? _ownerId;
    private readonly int? _vehicleId;
    private readonly int? _applicationId;
    private readonly int _documentId;
    private readonly DataRow _document;

    public AddDocumentForm(int? ownerId, int? vehicleId, int? applicationId = null, int documentId = 0)
    {
        _ownerId = ownerId;
        _vehicleId = vehicleId;
        _applicationId = applicationId;
        _documentId = documentId;
        InitializeComponent();
        btnBrowse.Click += (_, _) => Browse();
        btnOk.Click += (_, _) => Save();
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        AcceptButton = btnOk;
        CancelButton = btnCancel;

        if (_documentId > 0)
        {
            _document = DocumentService.Get(_documentId);
            Text = "Редактирование документа";
            lblTitle.Text = "Редактирование документа";
            lblHint.Text = "Измените реквизиты документа. Выбранный новый файл заменит текущий.";
            btnOk.Text = "Сохранить";
        }

        LoadOwners();
        LoadTypes();
        if (_document != null) FillFields();
        // Кнопки ставим после возможного свёртывания строки владельца (меняет высоту окна).
        Ui.Ui.PlaceDialogButtons(this, btnOk, btnCancel);
    }

    private void LoadOwners()
    {
        if (_ownerId != null)
        {
            CollapseOwnerRow();
            return;
        }

        var owners = new List<LookupItem>();
        foreach (DataRow r in OwnerService.Search().Rows)
            owners.Add(new LookupItem { Id = Convert.ToInt32(r["OwnerID"]), Name = Convert.ToString(r["FullName"]) });

        int? selected = _document != null && _document["OwnerID"] != DBNull.Value
            ? Convert.ToInt32(_document["OwnerID"])
            : _vehicleId is int vehicleId ? DocumentService.VehicleOwnerId(vehicleId) : null;
        Ui.Ui.Bind(cboOwner, owners, selected, allowEmpty: true, emptyText: "Выберите владельца");
    }

    /// <summary>Владелец уже известен из карточки — убираем его поле и подтягиваем поля вверх.</summary>
    private void CollapseOwnerRow()
    {
        const int ownerRowHeight = 62; // от метки владельца до метки вида документа
        lblOwner.Visible = false;
        cboOwner.Visible = false;

        foreach (var control in new Control[]
                 {
                     lblType, cboType, lblNumber, txtNumber, lblSeries, txtSeries,
                     lblIssuedBy, txtIssuedBy, lblIssuedDate, dtIssued, lblExpiry, dtExpiry,
                     lblNotes, txtNotes, lblFile, txtFile, btnBrowse
                 })
        {
            control.Top -= ownerRowHeight;
        }

        ClientSize = new Size(ClientSize.Width, ClientSize.Height - ownerRowHeight);
    }

    private void LoadTypes()
    {
        var all = LookupService.DocumentTypes();
        var types = all
            .Where(t => (_ownerId == null || t.AppliesToOwner) && (_vehicleId == null || t.AppliesToVehicle))
            .ToList();
        if (types.Count == 0 && (_ownerId != null || _vehicleId != null))
        {
            // Документ может относиться и к владельцу, и к автомобилю: показываем
            // виды, подходящие хотя бы к одной из этих сущностей.
            types = all
                .Where(t => (_ownerId != null && t.AppliesToOwner) || (_vehicleId != null && t.AppliesToVehicle))
                .ToList();
        }
        if (types.Count == 0) types = all;

        int? selected = null;
        if (_document != null)
        {
            selected = Convert.ToInt32(_document["DocumentTypeID"]);
            if (types.All(t => t.Id != selected.Value))
            {
                var current = all.FirstOrDefault(t => t.Id == selected.Value);
                if (current != null) types.Insert(0, current);
            }
        }
        Ui.Ui.Bind(cboType, types, selected);
    }

    private void FillFields()
    {
        txtNumber.Text = Convert.ToString(_document["DocumentNumber"]);
        txtSeries.Text = Convert.ToString(_document["Series"]);
        txtIssuedBy.Text = Convert.ToString(_document["IssuedBy"]);
        if (_document["IssuedDate"] != DBNull.Value) dtIssued.Value = Convert.ToDateTime(_document["IssuedDate"]);
        dtExpiry.Checked = _document["ExpiryDate"] != DBNull.Value;
        if (dtExpiry.Checked) dtExpiry.Value = Convert.ToDateTime(_document["ExpiryDate"]);
        txtNotes.Text = Convert.ToString(_document["Notes"]);
        txtFile.Text = Convert.ToString(_document["FileName"]);
    }

    private void Browse()
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "Документы|*.pdf;*.jpg;*.jpeg;*.png;*.bmp;*.tif;*.tiff;*.doc;*.docx|Все файлы|*.*",
            Title = "Выберите файл документа"
        };
        if (dialog.ShowDialog(this) == DialogResult.OK) txtFile.Text = dialog.FileName;
    }

    private void Save()
    {
        try
        {
            if (cboType.SelectedItem is not DocumentTypeItem type)
            {
                Ui.Ui.Warning("Выберите вид документа.");
                return;
            }
            var ownerId = _ownerId ?? (cboOwner.SelectedItem is LookupItem o && o.Id > 0 ? o.Id : null);
            var linkedToVehicle = _vehicleId != null ||
                                  (_document != null && _document["VehicleID"] != DBNull.Value);
            if (!linkedToVehicle && ownerId == null)
            {
                Ui.Ui.Warning("Выберите владельца документа.");
                return;
            }

            var issuedDate = dtIssued.Value.Date;
            var expiryDate = dtExpiry.Checked ? dtExpiry.Value.Date : (DateTime?)null;
            // При редактировании в поле файла показано имя текущего файла —
            // копируем только реально выбранный новый файл.
            var sourceFile = File.Exists(txtFile.Text) ? txtFile.Text : null;

            if (_documentId > 0)
            {
                DocumentService.Update(_documentId, type.Id, ownerId, _vehicleId, txtNumber.Text, txtSeries.Text,
                    txtIssuedBy.Text, issuedDate, expiryDate, txtNotes.Text, sourceFile);
            }
            else
            {
                var id = DocumentService.Create(
                    type.Id, ownerId, _vehicleId, txtNumber.Text, txtSeries.Text, txtIssuedBy.Text,
                    issuedDate, expiryDate, txtNotes.Text, sourceFile);

                if (_applicationId is int app) DocumentService.AttachToApplication(app, id);
            }
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            Ui.Ui.Error(ex.Message);
        }
    }
}
