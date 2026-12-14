using GAI.Models;
using GAI.Services;
using GAI.Ui;

namespace GAI.Forms;

public partial class ChangePasswordForm : Form
{
    public ChangePasswordForm()
    {
        InitializeComponent();
        Ui.Ui.PlaceDialogButtons(this, btnSave, btnCancel);
        btnSave.Click += (_, _) => Save();
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        AcceptButton = btnSave;
        CancelButton = btnCancel;
    }

    private void Save()
    {
        try
        {
            if (txtNew.Text != txtConfirm.Text)
                throw new InvalidOperationException("Новый пароль и подтверждение не совпадают.");
            AuthService.ChangePassword(Session.Current.UserID, txtOld.Text, txtNew.Text);
            Ui.Ui.Info("Пароль изменён.");
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) { Ui.Ui.Error(ex.Message); }
    }
}
