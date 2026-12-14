using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GAI.Ui;

namespace GAI.Forms;

partial class PlateEditForm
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
        table = new TableLayoutPanel();
        lblHint = new Label();
        btnSave = Ui.Ui.Button("Сохранить", null, true, 150, 38);
        btnCancel = Ui.Ui.Button("Закрыть", null, false, 120, 38);

        txtNumber = Ui.Ui.TextBox();
        txtNumber.Width = 140;
        btnGenerate = Ui.Ui.Button("Сгенерировать", null, false, 110, 30);
        panelNumber = new FlowLayoutPanel();
        cboRegion = Ui.Ui.Combo(null, 120);
        cboType = Ui.Ui.Combo(null, 300);
        cboStatus = Ui.Ui.Combo(null, 300);
        cboOwner = Ui.Ui.Combo(null, 300);
        cboVehicle = Ui.Ui.Combo(null, 300);
        dtIssue = Ui.Ui.Date(null, true);
        dtExpiry = Ui.Ui.Date(null, true);
        txtIssuedBy = Ui.Ui.TextBox();
        txtNotes = Ui.Ui.TextBox(multiline: true, height: 70);

        table.SuspendLayout();
        SuspendLayout();

        lblHeader.Text = "Государственный номер";
        lblHeader.Font = Theme.H1;
        lblHeader.ForeColor = Theme.Text;
        lblHeader.AutoSize = true;
        lblHeader.Location = new Point(24, 20);

        lblHint.Text = "Номер можно закрепить за владельцем (человеком) и/или за автомобилем. Для персонального номера достаточно указать владельца. Формат РФ: А123ВС, допустимые буквы АВЕКМНОРСТУХ; регион выбирается отдельно. Генератор подбирает уникальный номер.";
        lblHint.Font = Theme.Small;
        lblHint.ForeColor = Theme.Muted;
        lblHint.Location = new Point(24, 52);
        lblHint.MaximumSize = new Size(860, 0);
        lblHint.AutoSize = true;

        panelNumber.AutoSize = true;
        panelNumber.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        panelNumber.WrapContents = false;
        panelNumber.FlowDirection = FlowDirection.LeftToRight;
        panelNumber.BackColor = Theme.Card;
        panelNumber.Margin = new Padding(0);
        panelNumber.Padding = new Padding(0);
        panelNumber.Controls.Add(txtNumber);
        panelNumber.Controls.Add(btnGenerate);
        txtNumber.Margin = new Padding(0, 0, 8, 0);
        btnGenerate.Margin = new Padding(0, 0, 0, 0);

        table.Location = new Point(20, 90);
        table.Size = new Size(900, 470);
        table.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        table.ColumnCount = 2;
        table.AutoSize = false;
        table.Padding = new Padding(0, 8, 0, 8);
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        var row = 0;
        FormLayout.Pair(table, ref row, "Номер *", panelNumber, "Регион", cboRegion);
        FormLayout.Pair(table, ref row, "Тип знака *", cboType, "Статус *", cboStatus);
        FormLayout.Pair(table, ref row, "Владелец (человек) *", cboOwner, "Автомобиль", cboVehicle);
        FormLayout.Pair(table, ref row, "Дата выдачи", dtIssue, "Действует до", dtExpiry);
        FormLayout.Wide(table, ref row, "Кем выдан", txtIssuedBy);
        FormLayout.Wide(table, ref row, "Примечание", txtNotes, 78, 90);

        btnSave.Location = new Point(634, 584);
        btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnCancel.Location = new Point(796, 584);
        btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

        BackColor = Theme.Card;
        ClientSize = new Size(940, 640);
        MinimumSize = new Size(940, 680);
        Font = Theme.Base;
        Name = "PlateEditForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Государственный номер";
        Controls.AddRange(new Control[] { lblHeader, lblHint, table, btnSave, btnCancel });
        table.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblHeader;
    private Label lblHint;
    private TableLayoutPanel table;
    private TextBox txtNumber;
    private FlowLayoutPanel panelNumber;
    private Button btnGenerate;
    private ComboBox cboRegion;
    private ComboBox cboType;
    private ComboBox cboStatus;
    private ComboBox cboOwner;
    private ComboBox cboVehicle;
    private DateTimePicker dtIssue;
    private DateTimePicker dtExpiry;
    private TextBox txtIssuedBy;
    private TextBox txtNotes;
    private Button btnSave;
    private Button btnCancel;
}
