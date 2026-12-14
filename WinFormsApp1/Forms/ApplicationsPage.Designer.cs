using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GAI.Ui;

namespace GAI.Forms;

partial class ApplicationsPage
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        filters = Ui.Ui.ToolBar();
        txtSearch = Ui.Ui.SearchBox("Номер, владелец, VIN...", 200);
        lblStatus = new Label();
        cboStatus = Ui.Ui.Combo(null, 150);
        lblEmployee = new Label();
        cboEmployee = Ui.Ui.Combo(null, 160);
        lblPeriod = new Label();
        dtFrom = Ui.Ui.Date(null, true);
        dtTo = Ui.Ui.Date(null, true);
        btnFind = Ui.Ui.Button("Найти", null, true, 80);
        toolbar = Ui.Ui.ToolBar(soft: true);
        btnNew = Ui.Ui.Button("+ Новое заявление", null, true, 160);
        btnOpen = Ui.Ui.Button("Открыть", null, false, 90);
        btnWithdraw = Ui.Ui.Button("Отозвать", null, false, 90);
        btnRefresh = Ui.Ui.Button("Обновить", null, false, 100);
        body = Ui.Ui.CardPanel();
        grid = new DataGridView();
        lblCount = Ui.Ui.CountLabel();
        body.SuspendLayout();
        ((ISupportInitialize)grid).BeginInit();
        SuspendLayout();

        
        Ui.Ui.StyleFilterLabel(lblStatus, "Статус:");
        Ui.Ui.StyleFilterLabel(lblEmployee, "Сотрудник:");
        Ui.Ui.StyleFilterLabel(lblPeriod, "Период:");
        dtFrom.Width = 120;
        dtTo.Width = 120;
        filters.Controls.AddRange(new Control[]
        {
            txtSearch, lblStatus, cboStatus, lblEmployee, cboEmployee, lblPeriod, dtFrom, dtTo, btnFind
        });
        Ui.Ui.AlignToolBar(filters);
        toolbar.Controls.AddRange(new Control[] { btnNew, btnOpen, btnWithdraw, btnRefresh });
        Ui.Ui.AlignToolBar(toolbar);
        Ui.Ui.StyleGrid(grid);
        body.Controls.Add(grid);
        body.Controls.Add(lblCount);

        BackColor = Theme.Background;
        Controls.Add(body);
        Controls.Add(toolbar);
        Controls.Add(filters);
        Name = "ApplicationsPage";
        Size = new Size(1100, 700);
        body.ResumeLayout(false);
        ((ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
    }

    private FlowLayoutPanel filters;
    private TextBox txtSearch;
    private Label lblStatus;
    private ComboBox cboStatus;
    private Label lblEmployee;
    private ComboBox cboEmployee;
    private Label lblPeriod;
    private DateTimePicker dtFrom;
    private DateTimePicker dtTo;
    private Button btnFind;
    private FlowLayoutPanel toolbar;
    private Button btnNew;
    private Button btnOpen;
    private Button btnWithdraw;
    private Button btnRefresh;
    private Panel body;
    private DataGridView grid;
    private Label lblCount;
}
