using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GAI.Ui;

namespace GAI.Forms;

partial class DirectoryEditForm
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
        lblCode = new Label();
        txtCode = Ui.Ui.TextBox();
        lblName = new Label();
        txtName = Ui.Ui.TextBox();
        lblParent = new Label();
        cboParent = Ui.Ui.Combo(null, 420);
        lblAddress = new Label();
        txtAddress = Ui.Ui.TextBox();
        lblPhone = new Label();
        txtPhone = Ui.Ui.TextBox();
        btnOk = Ui.Ui.Button("Сохранить", null, true, 130, 36);
        btnCancel = Ui.Ui.Button("Отмена", null, false, 110, 36);
        SuspendLayout();

        lblTitle.Font = Theme.H1;
        lblTitle.ForeColor = Theme.Text;
        lblTitle.AutoSize = true;
        lblTitle.Location = new Point(24, 20);

        SetLabel(lblCode, "Код *", 24, 66);
        txtCode.Location = new Point(24, 86); txtCode.Width = 432;
        SetLabel(lblName, "Наименование *", 24, 126);
        txtName.Location = new Point(24, 146); txtName.Width = 432;
        SetLabel(lblParent, "Родительская запись", 24, 186);
        cboParent.Location = new Point(24, 206); cboParent.Width = 432;
        SetLabel(lblAddress, "Адрес", 24, 246);
        txtAddress.Location = new Point(24, 266); txtAddress.Width = 432;
        SetLabel(lblPhone, "Телефон", 24, 306);
        txtPhone.Location = new Point(24, 326); txtPhone.Width = 432;

        btnOk.Location = new Point(206, 406);
        btnCancel.Location = new Point(346, 406);

        BackColor = Theme.Card;
        ClientSize = new Size(480, 460);
        Font = Theme.Base;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "DirectoryEditForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Справочник";
        Controls.AddRange(new Control[] { lblTitle, lblCode, txtCode, lblName, txtName, lblParent, cboParent,
            lblAddress, txtAddress, lblPhone, txtPhone, btnOk, btnCancel });
        ResumeLayout(false);
        PerformLayout();
    }

    private static void SetLabel(Label label, string text, int x, int y)
    {
        label.Text = text;
        label.Font = Theme.Small;
        label.ForeColor = Theme.Muted;
        label.AutoSize = true;
        label.Location = new Point(x, y);
    }

    private Label lblTitle;
    private Label lblCode;
    private TextBox txtCode;
    private Label lblName;
    private TextBox txtName;
    private Label lblParent;
    private ComboBox cboParent;
    private Label lblAddress;
    private TextBox txtAddress;
    private Label lblPhone;
    private TextBox txtPhone;
    private Button btnOk;
    private Button btnCancel;
}
