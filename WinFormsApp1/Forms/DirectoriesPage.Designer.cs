using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GAI.Ui;

namespace GAI.Forms;

partial class DirectoriesPage
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        split = new SplitContainer();
        lstDirectories = new ListBox();
        panelRight = new Panel();
        toolbar = Ui.Ui.ToolBar();
        btnAdd = Ui.Ui.Button("+ Добавить", null, true, 115);
        btnEdit = Ui.Ui.Button("Изменить", null, false, 95);
        btnDelete = Ui.Ui.DangerButton("Удалить", null, 85);
        btnRefresh = Ui.Ui.Button("Обновить", null, false, 100);
        grid = new DataGridView();
        lblCount = Ui.Ui.CountLabel();
        ((System.ComponentModel.ISupportInitialize)split).BeginInit();
        split.Panel1.SuspendLayout();
        split.Panel2.SuspendLayout();
        split.SuspendLayout();
        panelRight.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        SuspendLayout();

        split.Dock = DockStyle.Fill;
        split.Size = new Size(1100, 700);
        split.SplitterWidth = 1;
        split.FixedPanel = FixedPanel.Panel1;
        split.IsSplitterFixed = true;
        split.Panel1MinSize = 180;
        split.SplitterDistance = 250;
        split.Panel1.BackColor = Theme.Card;
        split.Panel1.Controls.Add(lstDirectories);
        split.Panel2.BackColor = Theme.Card;
        split.Panel2.Controls.Add(panelRight);

        lstDirectories.Dock = DockStyle.Fill;
        lstDirectories.BorderStyle = BorderStyle.None;
        lstDirectories.BackColor = Theme.Card;
        lstDirectories.ForeColor = Theme.Text;
        lstDirectories.Font = Theme.Base;
        lstDirectories.ItemHeight = 32;
        lstDirectories.IntegralHeight = false;
        lstDirectories.Padding = new Padding(8);

        panelRight.Dock = DockStyle.Fill;
        panelRight.Padding = new Padding(12);
        panelRight.Paint += (_, e) => { using var pen = new Pen(Theme.Border); e.Graphics.DrawRectangle(pen, 0, 0, panelRight.Width - 1, panelRight.Height - 1); };
        toolbar.Padding = new Padding(0, 10, 0, 10);
        toolbar.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnRefresh });
        Ui.Ui.AlignToolBar(toolbar);
        Ui.Ui.StyleGrid(grid);
        panelRight.Controls.Add(grid);
        panelRight.Controls.Add(lblCount);
        panelRight.Controls.Add(toolbar);

        BackColor = Theme.Background;
        Controls.Add(split);
        Name = "DirectoriesPage";
        Size = new Size(1100, 700);
        ((System.ComponentModel.ISupportInitialize)split).EndInit();
        split.Panel1.ResumeLayout(false);
        split.Panel2.ResumeLayout(false);
        split.ResumeLayout(false);
        panelRight.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
    }

    private SplitContainer split;
    private ListBox lstDirectories;
    private Panel panelRight;
    private FlowLayoutPanel toolbar;
    private Button btnAdd;
    private Button btnEdit;
    private Button btnDelete;
    private Button btnRefresh;
    private DataGridView grid;
    private Label lblCount;
}
