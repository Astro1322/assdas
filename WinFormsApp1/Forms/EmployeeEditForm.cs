using GAI.Models;
using GAI.Services;
using GAI.Ui;

namespace GAI.Forms;

public partial class EmployeeEditForm : Form
{
    private readonly int _userId;
    private readonly Employee _employee;
    private readonly List<(int RoleId, CheckBox Box)> _roleBoxes = new();

    public EmployeeEditForm(int userId)
    {
        _userId = userId;
        InitializeComponent();
        Ui.Ui.PlaceDialogButtons(this, btnSave, btnCancel);
        _employee = userId > 0 ? EmployeeService.Get(userId) : new Employee();
        if (_employee == null) throw new InvalidOperationException("Сотрудник не найден.");

        Text = userId > 0 ? "Карточка сотрудника" : "Новый сотрудник";
        lblHeader.Text = userId > 0 ? "Сотрудник: " + _employee.FullName : "Новый сотрудник";
        txtLogin.Text = _employee.Login;
        txtFullName.Text = _employee.FullName;
        txtPosition.Text = _employee.Position;
        txtPhone.Text = _employee.Phone;
        chkActive.Checked = _employee.IsActive;

        Ui.Ui.Bind(cboDepartment, LookupService.Departments(), _employee.DepartmentID, allowEmpty: true,
            emptyText: "Не указано");

        foreach (var role in LookupService.Roles())
        {
            var box = Ui.Ui.Check(role.Name, _employee.RoleIDs.Contains(role.Id));
            box.Margin = new Padding(0, 6, 24, 6);
            _roleBoxes.Add((role.Id, box));
            panelRoles.Controls.Add(box);
        }

        if (userId > 0) lblPasswordHint.Text = "Оставьте поле пустым, чтобы не менять пароль.";
        btnSave.Click += (_, _) => Save();
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        AcceptButton = btnSave;
        CancelButton = btnCancel;
    }

    private void Save()
    {
        try
        {
            _employee.Login = txtLogin.Text.Trim();
            _employee.FullName = txtFullName.Text.Trim();
            _employee.Position = txtPosition.Text.Trim();
            _employee.Phone = txtPhone.Text.Trim();
            _employee.IsActive = chkActive.Checked;
            _employee.DepartmentID = cboDepartment.SelectedItem is LookupItem dep && dep.Id > 0 ? dep.Id : null;
            _employee.RoleIDs = _roleBoxes.Where(r => r.Box.Checked).Select(r => r.RoleId).ToList();

            EmployeeService.Save(_employee, string.IsNullOrWhiteSpace(txtPassword.Text) ? null : txtPassword.Text);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) { Ui.Ui.Error(ex.Message); }
    }
}
