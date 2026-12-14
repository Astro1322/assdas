using System.Data;
using GAI.Services;
using GAI.Ui;

namespace GAI.Forms;

public partial class EmployeesPage : UserControl, IPageRefresh
{
    public EmployeesPage()
    {
        InitializeComponent();
        txtSearch.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) Reload(); };
        btnFind.Click += (_, _) => Reload();
        btnRefresh.Click += (_, _) => Reload();
        btnAdd.Click += (_, _) => Edit(0);
        btnEdit.Click += (_, _) => EditSelected();
        btnBlock.Click += (_, _) => ToggleBlock();
        btnReset.Click += (_, _) => ResetPassword();
        grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) EditSelected(); };
        Reload();
    }

    public void Reload()
    {
        try
        {
            var table = EmployeeService.Search(txtSearch.Text);
            grid.DataSource = table;
            Ui.Ui.HideColumns(grid, "UserID", "CreatedAt");
            Ui.Ui.Weight(grid, "Login", 100);
            Ui.Ui.Weight(grid, "FullName", 180);
            Ui.Ui.Weight(grid, "Position", 150);
            Ui.Ui.Weight(grid, "DepartmentName", 150);
            Ui.Ui.Weight(grid, "Phone", 110);
            Ui.Ui.Weight(grid, "RolesText", 180);
            Ui.Ui.Weight(grid, "IsActive", 70);
            Ui.Ui.Weight(grid, "LastLoginAt", 110);
            lblCount.Text = "Сотрудников: " + table.Rows.Count;
        }
        catch (Exception ex) { Ui.Ui.Error(ex.Message); }
    }


    private int SelectedId() => Ui.Ui.SelectedId(grid, "UserID");

    private void EditSelected()
    {
        var id = SelectedId();
        if (id == 0) { Ui.Ui.Warning("Выберите сотрудника."); return; }
        Edit(id);
    }

    private void Edit(int id)
    {
        using var form = new EmployeeEditForm(id);
        if (form.ShowDialog(this) == DialogResult.OK) Reload();
    }

    private void ToggleBlock()
    {
        var id = SelectedId();
        if (id == 0) { Ui.Ui.Warning("Выберите сотрудника."); return; }
        var active = grid.CurrentRow?.DataBoundItem is DataRowView view && Convert.ToBoolean(view["IsActive"]);
        try
        {
            EmployeeService.SetActive(id, !active);
            Reload();
        }
        catch (Exception ex) { Ui.Ui.Error(ex.Message); }
    }

    private void ResetPassword()
    {
        var id = SelectedId();
        if (id == 0) { Ui.Ui.Warning("Выберите сотрудника."); return; }
        var password = Ui.Ui.Input("Новый пароль (не менее 6 символов)", "Сброс пароля", password: true);
        if (password == null) return;
        try
        {
            EmployeeService.ResetPassword(id, password);
            Ui.Ui.Info("Пароль сброшен.");
        }
        catch (Exception ex) { Ui.Ui.Error(ex.Message); }
    }
}
