using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GAI.Ui;

namespace GAI.Forms;

partial class EmployeeEditForm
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
        txtLogin = Ui.Ui.TextBox();
        txtFullName = Ui.Ui.TextBox();
        txtPosition = Ui.Ui.TextBox();
        txtPhone = Ui.Ui.TextBox();
        txtPassword = Ui.Ui.TextBox();
        cboDepartment = Ui.Ui.Combo(null, 300);
        chkActive = Ui.Ui.Check("Учётная запись активна", true);
        lblPasswordHint = new Label();
        lblRoles = new Label();
        panelRoles = new FlowLayoutPanel();
        btnSave = Ui.Ui.Button("Сохранить", null, true, 140, 38);
        btnCancel = Ui.Ui.Button("Отмена", null, false, 110, 38);
        table.SuspendLayout();
        SuspendLayout();

        lblHeader.Text = "Сотрудник";
        lblHeader.Font = Theme.H1;
        lblHeader.ForeColor = Theme.Text;
        lblHeader.AutoSize = true;
        lblHeader.Location = new Point(24, 20);

        table.Location = new Point(24, 70);
        table.Size = new Size(632, 240);
        table.ColumnCount = 2;
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Row(0, "Логин *", txtLogin);
        Row(1, "ФИО *", txtFullName);
        Row(2, "Должность", txtPosition);
        Row(3, "Телефон", txtPhone);
        Row(4, "Подразделение", cboDepartment);
        Row(5, "Пароль", txtPassword);
        txtPassword.UseSystemPasswordChar = true;

        chkActive.Location = new Point(174, 320);
        lblPasswordHint.Text = "Для нового сотрудника пароль обязателен (не менее 6 символов).";
        lblPasswordHint.Font = Theme.Small;
        lblPasswordHint.ForeColor = Theme.Muted;
        lblPasswordHint.AutoSize = false;
        lblPasswordHint.Size = new Size(482, 30);
        lblPasswordHint.Location = new Point(174, 348);

        lblRoles.Text = "Роли сотрудника *";
        lblRoles.Font = Theme.BaseBold;
        lblRoles.ForeColor = Theme.Text;
        lblRoles.AutoSize = true;
        lblRoles.Location = new Point(24, 388);
        panelRoles.Location = new Point(24, 414);
        panelRoles.Size = new Size(632, 70);
        panelRoles.BackColor = Theme.Card;
        panelRoles.Padding = new Padding(10, 2, 10, 2);
        panelRoles.Paint += (_, e) => { using var pen = new Pen(Theme.Border); e.Graphics.DrawRectangle(pen, 0, 0, panelRoles.Width - 1, panelRoles.Height - 1); };

        btnSave.Location = new Point(396, 514);
        btnCancel.Location = new Point(546, 514);

        BackColor = Theme.Card;
        ClientSize = new Size(680, 570);
        Font = Theme.Base;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "EmployeeEditForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Сотрудник";
        Controls.AddRange(new Control[] { lblHeader, table, chkActive, lblPasswordHint, lblRoles, panelRoles, btnSave, btnCancel });
        table.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    private void Row(int index, string caption, Control control)
    {
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        var label = Ui.Ui.FieldLabel(caption);
        label.AutoSize = false;
        label.Dock = DockStyle.Fill;
        label.TextAlign = ContentAlignment.MiddleLeft;
        label.Margin = new Padding(0, 0, 10, 0);
        table.Controls.Add(label, 0, index);
        control.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        control.Margin = new Padding(0, 8, 0, 8);
        table.Controls.Add(control, 1, index);
    }

    private Label lblHeader;
    private TableLayoutPanel table;
    private TextBox txtLogin;
    private TextBox txtFullName;
    private TextBox txtPosition;
    private TextBox txtPhone;
    private TextBox txtPassword;
    private ComboBox cboDepartment;
    private CheckBox chkActive;
    private Label lblPasswordHint;
    private Label lblRoles;
    private FlowLayoutPanel panelRoles;
    private Button btnSave;
    private Button btnCancel;
}
