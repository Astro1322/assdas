using GAI.Models;
using System.Data;
using GAI.Services;
using GAI.Ui;

namespace GAI.Forms;

public partial class ApplicationsPage : UserControl, IPageRefresh
{
    public ApplicationsPage()
    {
        InitializeComponent();
        txtSearch.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) Reload(); };
        btnFind.Click += (_, _) => Reload();
        btnRefresh.Click += (_, _) => Reload();
        btnNew.Click += (_, _) => NewApplication();
        btnOpen.Click += (_, _) => OpenSelected();
        btnWithdraw.Click += (_, _) => WithdrawSelected();
        grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) OpenSelected(); };
        grid.SelectionChanged += (_, _) => UpdateActions();

        Ui.Ui.Bind(cboStatus, LookupService.Statuses(), allowEmpty: true);
        var employees = LookupService.Employees();
        employees.Insert(0, new LookupItem { Id = 0, Name = "Все сотрудники" });
        cboEmployee.DataSource = employees;
        cboEmployee.DisplayMember = nameof(LookupItem.Name);
        cboEmployee.ValueMember = nameof(LookupItem.Id);

        if (!(Session.Current.IsOperator || Session.Current.IsAdmin))
            btnNew.Enabled = false;
        Reload();
    }

    public void Reload()
    {
        try
        {
            var from = dtFrom.Checked ? dtFrom.Value.Date : (DateTime?)null;
            var to = dtTo.Checked ? dtTo.Value.Date : (DateTime?)null;
            var table = ApplicationService.Search(
                txtSearch.Text,
                Ui.Ui.SelectedId(cboStatus),
                Ui.Ui.SelectedId(cboEmployee),
                from, to);
            grid.DataSource = table;
            Ui.Ui.HideColumns(grid, "ApplicationID", "StatusCode");
            Ui.Ui.Weight(grid, "ApplicationNumber", 140);
            Ui.Ui.Weight(grid, "ApplicationDate", 90);
            Ui.Ui.Weight(grid, "StatusName", 110);
            Ui.Ui.Weight(grid, "OwnerName", 170);
            Ui.Ui.Weight(grid, "RegistrationNumber", 90);
            Ui.Ui.Weight(grid, "VIN", 120);
            Ui.Ui.Weight(grid, "VehicleName", 160);
            Ui.Ui.Weight(grid, "ActionName", 130);
            Ui.Ui.Weight(grid, "OperatorName", 120);
            Ui.Ui.Weight(grid, "InspectorName", 110);
            lblCount.Text = "Найдено заявлений: " + table.Rows.Count;
            UpdateActions();
        }
        catch (Exception ex)
        {
            Ui.Ui.Error(ex.Message);
        }
    }

    private void UpdateActions()
    {
        var row = grid.CurrentRow?.DataBoundItem as DataRowView;
        var code = row == null ? "" : Convert.ToString(row["StatusCode"]);
        var open = code is not (ApplicationService.StatusApproved or ApplicationService.StatusRejected
            or ApplicationService.StatusWithdrawn);
        btnOpen.Enabled = row != null;
        btnWithdraw.Enabled = row != null && open && (Session.Current.IsOperator || Session.Current.IsAdmin);
    }


    private int SelectedId() => Ui.Ui.SelectedId(grid, "ApplicationID");

    private void NewApplication()
    {
        using var form = new ApplicationCreateForm();
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            Reload();
            if (form.ApplicationId > 0)
            {
                using var details = new ApplicationDetailsForm(form.ApplicationId);
                details.ShowDialog(this);
                Reload();
            }
        }
    }

    private void OpenSelected()
    {
        var id = SelectedId();
        if (id == 0) { Ui.Ui.Warning("Выберите заявление."); return; }
        using var form = new ApplicationDetailsForm(id);
        if (form.ShowDialog(this) == DialogResult.OK) Reload();
    }

    private void WithdrawSelected()
    {
        var id = SelectedId();
        if (id == 0) { Ui.Ui.Warning("Выберите заявление."); return; }
        if (!Ui.Ui.Confirm("Отозвать выбранное заявление?", "Отзыв заявления")) return;
        try
        {
            ApplicationService.Withdraw(id);
            Reload();
        }
        catch (Exception ex) { Ui.Ui.Error(ex.Message); }
    }
}
