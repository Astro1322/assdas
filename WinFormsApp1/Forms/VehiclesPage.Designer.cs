using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GAI.Ui;

namespace GAI.Forms;

partial class VehiclesPage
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
        txtSearch = Ui.Ui.SearchBox("VIN, госномер, кузов, владелец...", 220);
        lblBrand = new Label();
        cboBrand = Ui.Ui.Combo(null, 145);
        lblModel = new Label();
        cboModel = Ui.Ui.Combo(null, 145);
        btnFind = Ui.Ui.Button("Найти", null, true, 80);
        btnAdd = Ui.Ui.Button("+ Автомобиль", null, true, 115);
        btnEdit = Ui.Ui.Button("Изменить", null, false, 85);
        btnDispose = Ui.Ui.Button("Утилизация", null, false, 95);
        btnRefresh = Ui.Ui.Button("Обновить", null, false, 100);
        body = Ui.Ui.CardPanel();
        grid = new DataGridView();
        lblCount = Ui.Ui.CountLabel();
        body.SuspendLayout();
        ((ISupportInitialize)grid).BeginInit();
        SuspendLayout();

        
        Ui.Ui.StyleFilterLabel(lblBrand, "Марка:");
        Ui.Ui.StyleFilterLabel(lblModel, "Модель:");
        toolbar.Controls.AddRange(new Control[]
        {
            txtSearch, lblBrand, cboBrand, lblModel, cboModel, btnFind, btnRefresh, btnAdd, btnEdit, btnDispose
        });
        Ui.Ui.AlignToolBar(toolbar);
        Ui.Ui.StyleGrid(grid);
        body.Controls.Add(grid);
        body.Controls.Add(lblCount);

        BackColor = Theme.Background;
        Controls.Add(body);
        Controls.Add(toolbar);
        Name = "VehiclesPage";
        Size = new Size(1100, 700);
        body.ResumeLayout(false);
        ((ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
    }

    private FlowLayoutPanel toolbar;
    private TextBox txtSearch;
    private Label lblBrand;
    private ComboBox cboBrand;
    private Label lblModel;
    private ComboBox cboModel;
    private Button btnFind;
    private Button btnAdd;
    private Button btnEdit;
    private Button btnDispose;
    private Button btnRefresh;
    private Panel body;
    private DataGridView grid;
    private Label lblCount;
}
