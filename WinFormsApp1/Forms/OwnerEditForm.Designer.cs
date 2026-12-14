using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GAI.Ui;

namespace GAI.Forms;

partial class OwnerEditForm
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
        tabData = Ui.Ui.Tab("Данные владельца");
        scroll = new Panel();
        table = new TableLayoutPanel();
        tabDocuments = Ui.Ui.Tab("Документы");
        gridDocuments = new DataGridView();
        panelDocButtons = new FlowLayoutPanel();
        btnAddDocument = Ui.Ui.Button("+ Добавить документ", null, true, 160);
        btnOpenDocument = Ui.Ui.Button("Открыть файл", null, false, 120);
        btnEditDocument = Ui.Ui.Button("Изменить документ", null, false, 140);
        btnDeleteDocument = Ui.Ui.DangerButton("Удалить", null, 100);
        tabVehicles = Ui.Ui.Tab("Автомобили");
        gridVehicles = new DataGridView();
        tabOwnership = Ui.Ui.Tab("История автомобилей");
        gridOwnership = new DataGridView();
        tabPlates = Ui.Ui.Tab("Гос. номера");
        gridPlates = new DataGridView();
        plateButtons = new FlowLayoutPanel();
        btnAddPlate = Ui.Ui.Button("+ Номер", null, true, 95);
        btnEditPlate = Ui.Ui.Button("Изменить", null, false, 95);
        btnSave = Ui.Ui.Button("Сохранить", null, true, 150, 38);
        btnCancel = Ui.Ui.Button("Закрыть", null, false, 120, 38);

        cboOwnerType = Ui.Ui.Combo(null, 280);
        cboOwnershipType = Ui.Ui.Combo(null, 280);
        txtFullName = Ui.Ui.TextBox();
        dtBirth = Ui.Ui.Date(null, true);
        txtInn = Ui.Ui.TextBox();
        txtSeries = Ui.Ui.TextBox();
        txtNumber = Ui.Ui.TextBox();
        txtIssuedBy = Ui.Ui.TextBox();
        dtIssued = Ui.Ui.Date(null, true);
        txtAddress = Ui.Ui.TextBox();
        txtPhone = Ui.Ui.TextBox();
        txtEmail = Ui.Ui.TextBox();
        txtRepresentative = Ui.Ui.TextBox();
        txtPoaNumber = Ui.Ui.TextBox();
        dtPoa = Ui.Ui.Date(null, true);
        dtPoaExpiry = Ui.Ui.Date(null, true);
        chkActive = Ui.Ui.Check("Активен", true);

        tabs.SuspendLayout();
        tabData.SuspendLayout();
        scroll.SuspendLayout();
        table.SuspendLayout();
        tabDocuments.SuspendLayout();
        tabVehicles.SuspendLayout();
        tabOwnership.SuspendLayout();
        tabPlates.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridDocuments).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridVehicles).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridOwnership).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridPlates).BeginInit();
        SuspendLayout();

        lblHeader.Text = "Владелец";
        lblHeader.Font = Theme.H1;
        lblHeader.ForeColor = Theme.Text;
        lblHeader.AutoSize = true;
        lblHeader.Location = new Point(24, 20);

        tabs.Location = new Point(20, 70);
        tabs.Size = new Size(900, 602);
        tabs.Font = Theme.Base;
        tabs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        tabs.Controls.Add(tabData);
        tabs.Controls.Add(tabDocuments);
        tabs.Controls.Add(tabVehicles);
        tabs.Controls.Add(tabOwnership);
        tabs.Controls.Add(tabPlates);
        tabData.Controls.Add(scroll);
        scroll.Dock = DockStyle.Fill;
        scroll.AutoScroll = true;
        scroll.Padding = new Padding(0, 0, 20, 0);
        scroll.Controls.Add(table);
        table.Dock = DockStyle.Top;
        table.ColumnCount = 2;
        table.AutoSize = true;
        table.Padding = new Padding(0, 8, 0, 8);
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        var row = 0;
        FormLayout.Pair(table, ref row, "Тип владельца", cboOwnerType, "Тип собственности", cboOwnershipType);
        FormLayout.Wide(table, ref row, "ФИО / наименование организации *", txtFullName, rowHeight: 36);
        FormLayout.Pair(table, ref row, "Дата рождения", dtBirth, "ИНН / УНП", txtInn);
        FormLayout.Pair(table, ref row, "Серия паспорта", txtSeries, "Номер паспорта", txtNumber);
        FormLayout.Wide(table, ref row, "Кем выдан паспорт", txtIssuedBy, rowHeight: 36);
        FormLayout.Pair(table, ref row, "Дата выдачи", dtIssued, "Статус", chkActive);
        FormLayout.Wide(table, ref row, "Адрес регистрации", txtAddress, rowHeight: 36);
        FormLayout.Pair(table, ref row, "Телефон", txtPhone, "E-mail", txtEmail);
        FormLayout.Wide(table, ref row, "Представитель (доверенное лицо действует от имени)", txtRepresentative, rowHeight: 36);
        FormLayout.Pair(table, ref row, "Номер доверенности", txtPoaNumber, "Дата выдачи доверенности", dtPoa);
        FormLayout.Pair(table, ref row, "Доверенность действует до", dtPoaExpiry, "", new Panel());
        Ui.Ui.StyleGrid(gridDocuments, softSelection: true);
        panelDocButtons.Dock = DockStyle.Top;
        panelDocButtons.Height = 44;
        panelDocButtons.Controls.AddRange(new Control[] { btnAddDocument, btnOpenDocument, btnEditDocument, btnDeleteDocument });
        tabDocuments.Controls.Add(gridDocuments);
        tabDocuments.Controls.Add(panelDocButtons);
        Ui.Ui.StyleGrid(gridVehicles, softSelection: true);
        tabVehicles.Controls.Add(gridVehicles);
        Ui.Ui.StyleGrid(gridOwnership, softSelection: true);
        tabOwnership.Controls.Add(gridOwnership);
        Ui.Ui.StyleGrid(gridPlates, softSelection: true);
        plateButtons.Dock = DockStyle.Top;
        plateButtons.Height = 44;
        plateButtons.Padding = new Padding(0, 4, 0, 4);
        plateButtons.Controls.AddRange(new Control[] { btnAddPlate, btnEditPlate });
        tabPlates.Controls.Add(gridPlates);
        tabPlates.Controls.Add(plateButtons);

        btnSave.Location = new Point(634, 694);
        btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnCancel.Location = new Point(796, 694);
        btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

        BackColor = Theme.Card;
        ClientSize = new Size(940, 750);
        Font = Theme.Base;
        MinimumSize = new Size(880, 700);
        Name = "OwnerEditForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Карточка владельца";
        Controls.AddRange(new Control[] { lblHeader, tabs, btnSave, btnCancel });
        tabs.ResumeLayout(false);
        tabData.ResumeLayout(false);
        scroll.ResumeLayout(false);
        table.ResumeLayout(false);
        table.PerformLayout();
        tabDocuments.ResumeLayout(false);
        tabVehicles.ResumeLayout(false);
        tabOwnership.ResumeLayout(false);
        tabPlates.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridDocuments).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridVehicles).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridOwnership).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridPlates).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblHeader;
    private TabControl tabs;
    private TabPage tabData;
    private Panel scroll;
    private TableLayoutPanel table;
    private TabPage tabDocuments;
    private DataGridView gridDocuments;
    private FlowLayoutPanel panelDocButtons;
    private Button btnAddDocument;
    private Button btnOpenDocument;
    private Button btnEditDocument;
    private Button btnDeleteDocument;
    private TabPage tabVehicles;
    private DataGridView gridVehicles;
    private TabPage tabOwnership;
    private DataGridView gridOwnership;
    private TabPage tabPlates;
    private DataGridView gridPlates;
    private FlowLayoutPanel plateButtons;
    private Button btnAddPlate;
    private Button btnEditPlate;
    private Button btnSave;
    private Button btnCancel;
    private ComboBox cboOwnerType;
    private ComboBox cboOwnershipType;
    private TextBox txtFullName;
    private DateTimePicker dtBirth;
    private TextBox txtInn;
    private TextBox txtSeries;
    private TextBox txtNumber;
    private TextBox txtIssuedBy;
    private DateTimePicker dtIssued;
    private TextBox txtAddress;
    private TextBox txtPhone;
    private TextBox txtEmail;
    private TextBox txtRepresentative;
    private TextBox txtPoaNumber;
    private DateTimePicker dtPoa;
    private DateTimePicker dtPoaExpiry;
    private CheckBox chkActive;
}

