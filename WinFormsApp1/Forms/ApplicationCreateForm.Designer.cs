using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GAI.Ui;

namespace GAI.Forms;

partial class ApplicationCreateForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblNumber = new Label();
        table = new TableLayoutPanel();
        cboOwner = Ui.Ui.Combo(null, 500);
        cboVehicle = Ui.Ui.Combo(null, 500);
        cboAction = Ui.Ui.Combo(null, 500);
        cboInspector = Ui.Ui.Combo(null, 500);
        lblHint = new Label();
        btnOk = Ui.Ui.Button("Создать заявление", null, true, 170, 38);
        btnCancel = Ui.Ui.Button("Отмена", null, false, 120, 38);
        btnNewOwner = Ui.Ui.Button("Новый владелец", null, false, 150, 38);
        btnNewVehicle = Ui.Ui.Button("Новый автомобиль", null, false, 160, 38);
        table.SuspendLayout();
        SuspendLayout();

        lblTitle.Text = "Новое заявление";
        lblTitle.Font = Theme.H1;
        lblTitle.ForeColor = Theme.Text;
        lblTitle.AutoSize = true;
        lblTitle.Location = new Point(24, 20);
        lblNumber.Text = "Номер:";
        lblNumber.Font = Theme.Base;
        lblNumber.ForeColor = Theme.Muted;
        lblNumber.AutoSize = true;
        lblNumber.Location = new Point(24, 62);

        table.Location = new Point(24, 96);
        table.Size = new Size(612, 184);
        table.ColumnCount = 2;
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 176));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Row(0, "Владелец *", cboOwner);
        Row(1, "Автомобиль *", cboVehicle);
        Row(2, "Регистрационное действие *", cboAction);
        Row(3, "Инспектор", cboInspector);

        lblHint.Text = "";
        lblHint.ForeColor = Theme.Muted;
        lblHint.Font = Theme.Small;
        lblHint.Location = new Point(24, 288);
        lblHint.Size = new Size(612, 40);

        btnOk.Location = new Point(336, 360);
        btnCancel.Location = new Point(516, 360);
        btnNewOwner.Location = new Point(24, 360);
        btnNewVehicle.Location = new Point(182, 360);

        BackColor = Theme.Card;
        ClientSize = new Size(660, 416);
        Font = Theme.Base;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ApplicationCreateForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Новое заявление";
        Controls.AddRange(new Control[] { lblTitle, lblNumber, table, lblHint, btnNewOwner, btnNewVehicle, btnOk, btnCancel });
        table.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    private void Row(int index, string caption, Control control)
    {
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        var label = Ui.Ui.FieldLabel(caption);
        label.AutoSize = false;
        label.Dock = DockStyle.Fill;
        label.TextAlign = ContentAlignment.MiddleLeft;
        label.Margin = new Padding(0, 0, 10, 0);
        table.Controls.Add(label, 0, index);
        control.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        control.Margin = new Padding(0, 10, 0, 10);
        table.Controls.Add(control, 1, index);
    }

    private Label lblTitle;
    private Label lblNumber;
    private TableLayoutPanel table;
    private ComboBox cboOwner;
    private ComboBox cboVehicle;
    private ComboBox cboAction;
    private ComboBox cboInspector;
    private Label lblHint;
    private Button btnOk;
    private Button btnCancel;
    private Button btnNewOwner;
    private Button btnNewVehicle;
}
