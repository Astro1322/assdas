using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GAI.Ui;

namespace GAI.Forms;

partial class AuditPage
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        toolbar = Ui.Ui.ToolBar();
        txtSearch = Ui.Ui.SearchBox("Действие, сотрудник, подробности...", 280);
        lblPeriod = new Label();
        dtFrom = Ui.Ui.Date(DateTime.Today.AddDays(-30));
        dtTo = Ui.Ui.Date(DateTime.Today);
        btnFind = Ui.Ui.Button("Найти", null, true, 80);
        btnRefresh = Ui.Ui.Button("Обновить", null, false, 90);
        body = Ui.Ui.CardPanel();
        grid = new DataGridView();
        lblCount = Ui.Ui.CountLabel();
        body.SuspendLayout();
        ((ISupportInitialize)grid).BeginInit();
        SuspendLayout();

        
        Ui.Ui.StyleFilterLabel(lblPeriod, "Период:");
        toolbar.Controls.AddRange(new Control[]
        {
            txtSearch, lblPeriod, dtFrom, dtTo, btnFind, btnRefresh
        });
        Ui.Ui.AlignToolBar(toolbar);
        Ui.Ui.StyleGrid(grid);
        body.Controls.Add(grid);
        body.Controls.Add(lblCount);

        BackColor = Theme.Background;
        Controls.Add(body);
        Controls.Add(toolbar);
        Name = "AuditPage";
        Size = new Size(1100, 700);
        body.ResumeLayout(false);
        ((ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
    }

    private FlowLayoutPanel toolbar;
    private TextBox txtSearch;
    private Label lblPeriod;
    private DateTimePicker dtFrom;
    private DateTimePicker dtTo;
    private Button btnFind;
    private Button btnRefresh;
    private Panel body;
    private DataGridView grid;
    private Label lblCount;
}
