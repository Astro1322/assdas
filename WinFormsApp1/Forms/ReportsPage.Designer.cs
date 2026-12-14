using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GAI.Ui;

namespace GAI.Forms;

partial class ReportsPage
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        top = new Panel();
        lblReport = new Label();
        cboReport = Ui.Ui.Combo(null, 300);
        btnBuild = Ui.Ui.Button("Сформировать", null, true, 140);
        lblOwner = new Label();
        cboOwner = Ui.Ui.Combo(null, 240);
        lblDescription = new Label();
        pnlFilters = Ui.Ui.ToolBar(soft: true);
        // Высота задаётся вручную: при появлении каскадных фильтров панель переносит их на вторую строку.
        pnlFilters.AutoSize = false;
        pnlFilters.Height = 50;
        lblPeriod = new Label();
        chkPeriod = Ui.Ui.Check("За период");
        dtFrom = Ui.Ui.Date(new DateTime(DateTime.Today.Year, 1, 1));
        dtTo = Ui.Ui.Date(DateTime.Today);
        lblStatus = new Label();
        cboStatus = Ui.Ui.Combo(null, 160);
        lblEmployee = new Label();
        cboEmployee = Ui.Ui.Combo(null, 180);
        lblVariant = new Label();
        cboVariant = Ui.Ui.Combo(null, 200);
        pnlVariant = Ui.Ui.ToolBar(soft: true);
        pnlVariant.AutoSize = false;
        pnlVariant.Height = 46;
        lblSlice = new Label();
        cboSlice = Ui.Ui.Combo(null, 210);
        lblSlice1 = new Label();
        cboSlice1 = Ui.Ui.Combo(null, 190);
        lblSlice2 = new Label();
        cboSlice2 = Ui.Ui.Combo(null, 200);
        lblSubject = new Label();
        cboSubject = Ui.Ui.Combo(null, 260);
        pnlSlice = Ui.Ui.ToolBar(soft: true);
        pnlSlice.AutoSize = false;
        pnlSlice.Height = 46;
        toolbar = Ui.Ui.ToolBar();
        btnCsv = Ui.Ui.Button("Экспорт CSV", null, false, 115);
        btnExcel = Ui.Ui.Button("Экспорт Excel", null, false, 125);
        btnPrint = Ui.Ui.Button("Печать", null, false, 90);
        lblRows = new Label();
        body = Ui.Ui.CardPanel();
        grid = new DataGridView();
        top.SuspendLayout();
        body.SuspendLayout();
        ((ISupportInitialize)grid).BeginInit();
        SuspendLayout();

        top.Dock = DockStyle.Top;
        top.Height = 108;
        top.BackColor = Theme.Card;
        top.Padding = new Padding(16, 12, 16, 8);
        Ui.Ui.StyleFilterLabel(lblReport, "Отчёт");
        lblReport.Location = new Point(16, 10);
        cboReport.Location = new Point(16, 34);
        btnBuild.Location = new Point(332, 28);
        Ui.Ui.StyleFilterLabel(lblOwner, "Владелец:");
        lblOwner.Location = new Point(500, 10);
        cboOwner.Location = new Point(500, 34);
        lblDescription.Font = Theme.Base;
        lblDescription.ForeColor = Theme.Muted;
        lblDescription.AutoSize = false;
        lblDescription.AutoEllipsis = true;
        lblDescription.Size = new Size(800, 26);
        lblDescription.Location = new Point(16, 68);
        top.Controls.AddRange(new Control[] { lblReport, cboReport, btnBuild, lblOwner, cboOwner, lblDescription });

        Ui.Ui.StyleFilterLabel(lblPeriod, "Период:");
        Ui.Ui.StyleFilterLabel(lblStatus, "Статус:");
        Ui.Ui.StyleFilterLabel(lblEmployee, "Сотрудник:");
        Ui.Ui.StyleFilterLabel(lblVariant, "Разрез:");
        Ui.Ui.StyleFilterLabel(lblSlice, "Отбор:");
        Ui.Ui.StyleFilterLabel(lblSlice1, "Значение:");
        Ui.Ui.StyleFilterLabel(lblSlice2, "Вложенный:");
        Ui.Ui.StyleFilterLabel(lblSubject, "Значение:");
        pnlFilters.Controls.AddRange(new Control[]
        {
            lblPeriod, chkPeriod, dtFrom, dtTo, lblStatus, cboStatus, lblEmployee, cboEmployee,
            lblSlice, cboSlice, lblSubject, cboSubject
        });
        Ui.Ui.AlignToolBar(pnlFilters);

        // Отдельная строка разреза отчёта («Автомобили / Владельцы / Марки и модели»).
        pnlVariant.Controls.AddRange(new Control[] { lblVariant, cboVariant });
        Ui.Ui.AlignToolBar(pnlVariant);

        // Вторая строка фильтров: каскад «марка → модель» или «подразделение → сотрудник».
        pnlSlice.Controls.AddRange(new Control[] { lblSlice1, cboSlice1, lblSlice2, cboSlice2 });
        Ui.Ui.AlignToolBar(pnlSlice);

        Ui.Ui.StyleFilterLabel(lblRows, "Готово");
        toolbar.Controls.AddRange(new Control[] { btnCsv, btnExcel, btnPrint, lblRows });
        Ui.Ui.AlignToolBar(toolbar);
        Ui.Ui.StyleGrid(grid);
        body.Controls.Add(grid);

        BackColor = Theme.Background;
        Controls.Add(body);
        Controls.Add(toolbar);
        Controls.Add(pnlSlice);
        Controls.Add(pnlVariant);
        Controls.Add(pnlFilters);
        Controls.Add(top);
        Name = "ReportsPage";
        Size = new Size(1100, 700);
        top.ResumeLayout(false);
        body.ResumeLayout(false);
        ((ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
    }

    private Panel top;
    private Label lblReport;
    private ComboBox cboReport;
    private Button btnBuild;
    private Label lblOwner;
    private ComboBox cboOwner;
    private Label lblDescription;
    private FlowLayoutPanel pnlFilters;
    private Label lblPeriod;
    private CheckBox chkPeriod;
    private DateTimePicker dtFrom;
    private DateTimePicker dtTo;
    private Label lblStatus;
    private ComboBox cboStatus;
    private Label lblEmployee;
    private ComboBox cboEmployee;
    private Label lblVariant;
    private ComboBox cboVariant;
    private FlowLayoutPanel pnlVariant;
    private Label lblSlice;
    private ComboBox cboSlice;
    private Label lblSlice1;
    private ComboBox cboSlice1;
    private Label lblSlice2;
    private ComboBox cboSlice2;
    private Label lblSubject;
    private ComboBox cboSubject;
    private FlowLayoutPanel pnlSlice;
    private FlowLayoutPanel toolbar;
    private Button btnCsv;
    private Button btnExcel;
    private Button btnPrint;
    private Label lblRows;
    private Panel body;
    private DataGridView grid;
}
