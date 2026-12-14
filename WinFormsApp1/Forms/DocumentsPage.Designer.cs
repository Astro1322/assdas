using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GAI.Ui;

namespace GAI.Forms;

partial class DocumentsPage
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
        txtSearch = Ui.Ui.SearchBox("Номер, серия, владелец, VIN...", 240);
        lblStatus = new Label();
        cboStatus = Ui.Ui.Combo(null, 140);
        lblType = new Label();
        cboType = Ui.Ui.Combo(null, 280);
        cboType.DropDownWidth = 320;
        btnFind = Ui.Ui.Button("Найти", null, true, 80);
        btnAdd = Ui.Ui.Button("+ Документ", null, true, 110);
        btnEdit = Ui.Ui.Button("Изменить", null, false, 100);
        btnOpen = Ui.Ui.Button("Открыть файл", null, false, 110);
        btnStatus = Ui.Ui.Button("Сменить статус", null, false, 120);
        btnRefresh = Ui.Ui.Button("Обновить", null, false, 100);
        body = Ui.Ui.CardPanel();
        grid = new DataGridView();
        lblCount = Ui.Ui.CountLabel();
        body.SuspendLayout();
        ((ISupportInitialize)grid).BeginInit();
        SuspendLayout();

        
        Ui.Ui.StyleFilterLabel(lblStatus, "Статус:");
        Ui.Ui.StyleFilterLabel(lblType, "Вид:");
        toolbar.Controls.AddRange(new Control[]
        {
            txtSearch, lblStatus, cboStatus, lblType, cboType, btnFind, btnRefresh, btnAdd, btnEdit, btnOpen, btnStatus
        });
        Ui.Ui.AlignToolBar(toolbar);

        Ui.Ui.StyleGrid(grid);
        body.Controls.Add(grid);
        body.Controls.Add(lblCount);

        BackColor = Theme.Background;
        Controls.Add(body);
        Controls.Add(toolbar);
        Name = "DocumentsPage";
        Size = new Size(1100, 700);
        body.ResumeLayout(false);
        ((ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
    }

    private FlowLayoutPanel toolbar;
    private TextBox txtSearch;
    private Label lblStatus;
    private ComboBox cboStatus;
    private Label lblType;
    private ComboBox cboType;
    private Button btnFind;
    private Button btnAdd;
    private Button btnEdit;
    private Button btnOpen;
    private Button btnStatus;
    private Button btnRefresh;
    private Panel body;
    private DataGridView grid;
    private Label lblCount;
}
