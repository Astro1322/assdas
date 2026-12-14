using System.Data;
using GAI.Services;
using GAI.Ui;

namespace GAI.Forms;

public partial class ApplicationCreateForm : Form
{
    public int ApplicationId { get; private set; }

    public ApplicationCreateForm()
    {
        InitializeComponent();
        Ui.Ui.PlaceDialogButtons(this, btnOk, btnCancel);
        Text = "Новое заявление на регистрацию";
        lblNumber.Text = "Номер: " + ApplicationService.NextNumber();

        Ui.Ui.Bind(cboAction, LookupService.ActionTypes());
        Ui.Ui.Bind(cboInspector, LookupService.Employees(true), allowEmpty: true, emptyText: "Не назначен");
        LoadOwners();

        cboOwner.SelectedIndexChanged += (_, _) => LoadVehicles();
        btnNewOwner.Click += (_, _) => AddOwner();
        btnNewVehicle.Click += (_, _) => AddVehicle();
        btnOk.Click += (_, _) => Save();
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        AcceptButton = btnOk;
        CancelButton = btnCancel;
    }

    /// <summary>Список владельцев; при необходимости сразу выбирает нужного и его автомобиль.</summary>
    private void LoadOwners(int selectedOwnerId = 0, int selectedVehicleId = 0)
    {
        var owners = new List<LookupItem>();
        foreach (DataRow r in OwnerService.Search().Rows)
            owners.Add(new LookupItem { Id = Convert.ToInt32(r["OwnerID"]), Name = Convert.ToString(r["FullName"]) });
        Ui.Ui.Bind(cboOwner, owners, selectedOwnerId > 0 ? selectedOwnerId : null);
        LoadVehicles(selectedVehicleId);
        if (owners.Count == 0)
            lblHint.Text = "В базе нет владельцев. Нажмите «Новый владелец».";
    }

    private void LoadVehicles(int selectedVehicleId = 0)
    {
        var ownerId = Ui.Ui.SelectedId(cboOwner);
        var vehicles = new List<LookupItem>();
        foreach (DataRow r in VehicleService.Search().Rows)
        {
            var vehicleOwnerId = r["CurrentOwnerID"] is DBNull ? 0 : Convert.ToInt32(r["CurrentOwnerID"]);
            if (ownerId > 0 && vehicleOwnerId != ownerId) continue;
            var name = Ui.Ui.Display(r["RegistrationNumber"]) + "  " +
                       Ui.Ui.Display(r["BrandName"]) + " " + Ui.Ui.Display(r["ModelName"]) +
                       "  VIN " + Ui.Ui.Display(r["VIN"]);
            vehicles.Add(new LookupItem { Id = Convert.ToInt32(r["VehicleID"]), Name = name });
        }
        Ui.Ui.Bind(cboVehicle, vehicles, selectedVehicleId > 0 ? selectedVehicleId : null);
        if (vehicles.Count == 0)
            lblHint.Text = "У выбранного владельца нет автомобилей. Нажмите «Новый автомобиль».";
        else
            lblHint.Text = "Заявление будет создано в статусе «В работе». Обязательные документы и проверки заполняются в карточке заявления.";
    }

    /// <summary>Создание владельца без выхода из заявления.</summary>
    private void AddOwner()
    {
        using var form = new OwnerEditForm(0);
        if (form.ShowDialog(this) != DialogResult.OK) return;
        LoadOwners(form.OwnerId);
    }

    /// <summary>Создание автомобиля сразу для выбранного владельца.</summary>
    private void AddVehicle()
    {
        var currentOwnerId = Ui.Ui.SelectedId(cboOwner);
        using var form = new VehicleEditForm(0, currentOwnerId);
        if (form.ShowDialog(this) != DialogResult.OK) return;
        var ownerId = form.OwnerId > 0 ? form.OwnerId : currentOwnerId;
        LoadOwners(ownerId, form.VehicleId);
    }

    private void Save()
    {
        try
        {
            var ownerId = Ui.Ui.SelectedId(cboOwner);
            var vehicleId = Ui.Ui.SelectedId(cboVehicle);
            var actionId = Ui.Ui.SelectedId(cboAction);
            var inspectorId = Ui.Ui.SelectedId(cboInspector);
            ApplicationId = ApplicationService.Create(ownerId, vehicleId, actionId, null,
                inspectorId > 0 ? inspectorId : null);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            Ui.Ui.Error(ex.Message);
        }
    }
}
