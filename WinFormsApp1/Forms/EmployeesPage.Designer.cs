using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GAI.Ui;

namespace GAI.Forms;

partial class EmployeesPage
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
        txtSearch = Ui.Ui.SearchBox("Логин, ФИО, должность...", 230);
        btnFind = Ui.Ui.Button("Найти", null, true, 80);
        btnAdd = Ui.Ui.Button("+ Сотрудник", null, true, 110);
        btnEdit = Ui.Ui.Button("Изменить", null, false, 90);
        btnReset = Ui.Ui.Button("Сброс пароля", null, false, 110);
        btnBlock = Ui.Ui.Button("Блокировать", null, false, 100);
        btnRefresh = Ui.Ui.Button("Обновить", null, false, 100);
        body = Ui.Ui.CardPanel();
        grid = new DataGridView();
        lblCount = Ui.Ui.CountLabel();
        body.SuspendLayout();
        ((ISupportInitialize)grid).BeginInit();
        SuspendLayout();

        
        toolbar.Controls.AddRange(new Control[]
        {
            txtSearch, btnFind, btnRefresh, btnAdd, btnEdit, btnReset, btnBlock
        });
        Ui.Ui.AlignToolBar(toolbar);
        Ui.Ui.StyleGrid(grid);
        body.Controls.Add(grid);
        body.Controls.Add(lblCount);

        BackColor = Theme.Background;
        Controls.Add(body);
        Controls.Add(toolbar);
        Name = "EmployeesPage";
        Size = new Size(1100, 700);
        body.ResumeLayout(false);
        ((ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
    }

    private FlowLayoutPanel toolbar;
    private TextBox txtSearch;
    private Button btnFind;
    private Button btnAdd;
    private Button btnEdit;
    private Button btnReset;
    private Button btnBlock;
    private Button btnRefresh;
    private Panel body;
    private DataGridView grid;
    private Label lblCount;
}
