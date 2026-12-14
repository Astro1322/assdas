using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GAI.Ui;

namespace GAI.Forms;

partial class OwnersPage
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
        txtSearch = Ui.Ui.SearchBox("ФИО, телефон, паспорт, ИНН...", 280);
        btnFind = Ui.Ui.Button("Найти", null, true, 80);
        btnAdd = Ui.Ui.Button("+ Владелец", null, true, 115);
        btnEdit = Ui.Ui.Button("Изменить", null, false, 95);
        btnDelete = Ui.Ui.DangerButton("Удалить", null, 85);
        btnRefresh = Ui.Ui.Button("Обновить", null, false, 100);
        body = Ui.Ui.CardPanel();
        grid = new DataGridView();
        lblCount = Ui.Ui.CountLabel();
        body.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        SuspendLayout();

        
        toolbar.Controls.AddRange(new Control[] { txtSearch, btnFind, btnRefresh, btnAdd, btnEdit, btnDelete });
        Ui.Ui.AlignToolBar(toolbar);
        Ui.Ui.StyleGrid(grid);
        body.Controls.Add(grid);
        body.Controls.Add(lblCount);

        BackColor = Theme.Background;
        Controls.Add(body);
        Controls.Add(toolbar);
        Name = "OwnersPage";
        Size = new Size(1100, 700);
        body.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
    }

    private FlowLayoutPanel toolbar;
    private TextBox txtSearch;
    private Button btnFind;
    private Button btnAdd;
    private Button btnEdit;
    private Button btnDelete;
    private Button btnRefresh;
    private Panel body;
    private DataGridView grid;
    private Label lblCount;
}
