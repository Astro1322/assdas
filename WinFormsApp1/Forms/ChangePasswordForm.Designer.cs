using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GAI.Ui;

namespace GAI.Forms;

partial class ChangePasswordForm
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
        lblOld = new Label();
        txtOld = Ui.Ui.TextBox();
        lblNew = new Label();
        txtNew = Ui.Ui.TextBox();
        lblConfirm = new Label();
        txtConfirm = Ui.Ui.TextBox();
        btnSave = Ui.Ui.Button("Сохранить", null, true, 130, 36);
        btnCancel = Ui.Ui.Button("Отмена", null, false, 110, 36);
        SuspendLayout();

        lblHeader.Text = "Смена пароля";
        lblHeader.Font = Theme.H1;
        lblHeader.ForeColor = Theme.Text;
        lblHeader.AutoSize = true;
        lblHeader.Location = new Point(24, 20);
        SetLabel(lblOld, "Текущий пароль", 24, 66);
        txtOld.Location = new Point(24, 86); txtOld.Width = 382; txtOld.UseSystemPasswordChar = true;
        SetLabel(lblNew, "Новый пароль (не менее 6 символов)", 24, 126);
        txtNew.Location = new Point(24, 146); txtNew.Width = 382; txtNew.UseSystemPasswordChar = true;
        SetLabel(lblConfirm, "Повторите новый пароль", 24, 186);
        txtConfirm.Location = new Point(24, 206); txtConfirm.Width = 382; txtConfirm.UseSystemPasswordChar = true;
        btnSave.Location = new Point(156, 266);
        btnCancel.Location = new Point(296, 266);

        BackColor = Theme.Card;
        ClientSize = new Size(430, 320);
        Font = Theme.Base;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ChangePasswordForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Смена пароля";
        Controls.AddRange(new Control[] { lblHeader, lblOld, txtOld, lblNew, txtNew, lblConfirm, txtConfirm, btnSave, btnCancel });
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

    private Label lblHeader;
    private Label lblOld;
    private TextBox txtOld;
    private Label lblNew;
    private TextBox txtNew;
    private Label lblConfirm;
    private TextBox txtConfirm;
    private Button btnSave;
    private Button btnCancel;
}
