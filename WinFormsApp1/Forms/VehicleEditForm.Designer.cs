using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GAI.Ui;

namespace GAI.Forms;

partial class VehicleEditForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblHeader = new Label();
        tabs = new TabControl();
        tabData = Ui.Ui.Tab("Данные автомобиля");
        table = new TableLayoutPanel();
        tabDocs = Ui.Ui.Tab("Документы");
        gridDocuments = new DataGridView();
        docButtons = new FlowLayoutPanel();
        btnAddDoc = Ui.Ui.Button("+ Документ", null, true, 110);
        btnAttachDoc = Ui.Ui.Button("Прикрепить существующий", null, false, 180);
        btnOpenDoc = Ui.Ui.Button("Открыть файл", null, false, 120);
        btnEditDoc = Ui.Ui.Button("Изменить документ", null, false, 140);
        tabApps = Ui.Ui.Tab("Заявления");
        gridApplications = new DataGridView();
        tabOwnership = Ui.Ui.Tab("История владения");
        gridOwnership = new DataGridView();
        tabPlates = Ui.Ui.Tab("Гос. номера");
        gridPlates = new DataGridView();
        plateButtons = new FlowLayoutPanel();
        btnAddPlate = Ui.Ui.Button("+ Номер", null, true, 95);
        btnEditPlate = Ui.Ui.Button("Изменить", null, false, 95);
        btnSave = Ui.Ui.Button("Сохранить", null, true, 150, 38);
        btnCancel = Ui.Ui.Button("Закрыть", null, false, 120, 38);

        cboBrand = Ui.Ui.Combo(null, 300);
        cboModel = Ui.Ui.Combo(null, 300);
        cboColor = Ui.Ui.Combo(null, 300);
        cboCategory = Ui.Ui.Combo(null, 300);
        cboType = Ui.Ui.Combo(null, 300);
        cboOwner = Ui.Ui.Combo(null, 300);
        txtVin = Ui.Ui.TextBox();
        txtBody = Ui.Ui.TextBox();
        txtChassis = Ui.Ui.TextBox();
        txtEngine = Ui.Ui.TextBox();
        txtRegNumber = Ui.Ui.TextBox();
        txtYear = Ui.Ui.TextBox();
        txtMileage = Ui.Ui.TextBox();
        chkDisposed = Ui.Ui.Check("Снят с учёта / утилизирован");

        tabs.SuspendLayout();
        tabData.SuspendLayout();
        table.SuspendLayout();
        tabDocs.SuspendLayout();
        tabApps.SuspendLayout();
        tabOwnership.SuspendLayout();
        tabPlates.SuspendLayout();
        ((ISupportInitialize)gridDocuments).BeginInit();
        ((ISupportInitialize)gridApplications).BeginInit();
        ((ISupportInitialize)gridOwnership).BeginInit();
        ((ISupportInitialize)gridPlates).BeginInit();
        SuspendLayout();

        lblHeader.Text = "Автомобиль";
        lblHeader.Font = Theme.H1;
        lblHeader.ForeColor = Theme.Text;
        lblHeader.AutoSize = true;
        lblHeader.Location = new Point(24, 20);

        tabs.Location = new Point(20, 70);
        tabs.Size = new Size(900, 582);
        tabs.Font = Theme.Base;
        tabs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        tabs.Controls.Add(tabData);
        tabs.Controls.Add(tabDocs);
        tabs.Controls.Add(tabApps);
        tabs.Controls.Add(tabOwnership);
        tabs.Controls.Add(tabPlates);
        tabData.AutoScroll = true;
        table.ColumnCount = 2;
        table.Dock = DockStyle.Top;
        table.AutoSize = true;
        table.Padding = new Padding(0, 8, 0, 8);
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        var row = 0;
        FormLayout.Pair(table, ref row, "Марка *", cboBrand, "Модель *", cboModel);
        FormLayout.Pair(table, ref row, "Цвет", cboColor, "Категория", cboCategory);
        FormLayout.Pair(table, ref row, "Тип ТС", cboType, "Текущий владелец", cboOwner);
        FormLayout.Pair(table, ref row, "VIN", txtVin, "Номер кузова", txtBody);
        FormLayout.Pair(table, ref row, "Номер шасси", txtChassis, "Номер двигателя", txtEngine);
        FormLayout.Pair(table, ref row, "Госномер", txtRegNumber, "Год выпуска", txtYear);
        FormLayout.Pair(table, ref row, "Пробег, км", txtMileage, "Статус", chkDisposed);
        tabData.Controls.Add(table);
        Ui.Ui.StyleGrid(gridDocuments, softSelection: true);
        docButtons.Dock = DockStyle.Top;
        docButtons.Height = 44;
        docButtons.Controls.AddRange(new Control[] { btnAddDoc, btnAttachDoc, btnOpenDoc, btnEditDoc });
        tabDocs.Controls.Add(gridDocuments);
        tabDocs.Controls.Add(docButtons);
        Ui.Ui.StyleGrid(gridApplications, softSelection: true);
        tabApps.Controls.Add(gridApplications);
        Ui.Ui.StyleGrid(gridOwnership, softSelection: true);
        tabOwnership.Controls.Add(gridOwnership);
        Ui.Ui.StyleGrid(gridPlates, softSelection: true);
        plateButtons.Dock = DockStyle.Top;
        plateButtons.Height = 44;
        plateButtons.Padding = new Padding(0, 4, 0, 4);
        plateButtons.Controls.AddRange(new Control[] { btnAddPlate, btnEditPlate });
        tabPlates.Controls.Add(gridPlates);
        tabPlates.Controls.Add(plateButtons);

        btnSave.Location = new Point(634, 674);
        btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnCancel.Location = new Point(796, 674);
        btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

        BackColor = Theme.Card;
        ClientSize = new Size(940, 730);
        MinimumSize = new Size(880, 680);
        Font = Theme.Base;
        Name = "VehicleEditForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Карточка автомобиля";
        Controls.AddRange(new Control[] { lblHeader, tabs, btnSave, btnCancel });
        tabs.ResumeLayout(false);
        tabData.ResumeLayout(false);
        table.ResumeLayout(false);
        tabDocs.ResumeLayout(false);
        tabApps.ResumeLayout(false);
        tabOwnership.ResumeLayout(false);
        tabPlates.ResumeLayout(false);
        ((ISupportInitialize)gridDocuments).EndInit();
        ((ISupportInitialize)gridApplications).EndInit();
        ((ISupportInitialize)gridOwnership).EndInit();
        ((ISupportInitialize)gridPlates).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblHeader;
    private TabControl tabs;
    private TabPage tabData;
    private TableLayoutPanel table;
    private TabPage tabDocs;
    private DataGridView gridDocuments;
    private FlowLayoutPanel docButtons;
    private Button btnAddDoc;
    private Button btnAttachDoc;
    private Button btnOpenDoc;
    private Button btnEditDoc;
    private TabPage tabApps;
    private DataGridView gridApplications;
    private TabPage tabOwnership;
    private DataGridView gridOwnership;
    private TabPage tabPlates;
    private DataGridView gridPlates;
    private FlowLayoutPanel plateButtons;
    private Button btnAddPlate;
    private Button btnEditPlate;
    private Button btnSave;
    private Button btnCancel;
    private ComboBox cboBrand;
    private ComboBox cboModel;
    private ComboBox cboColor;
    private ComboBox cboCategory;
    private ComboBox cboType;
    private ComboBox cboOwner;
    private TextBox txtVin;
    private TextBox txtBody;
    private TextBox txtChassis;
    private TextBox txtEngine;
    private TextBox txtRegNumber;
    private TextBox txtYear;
    private TextBox txtMileage;
    private CheckBox chkDisposed;
}

