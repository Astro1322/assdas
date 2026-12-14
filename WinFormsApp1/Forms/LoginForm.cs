using GAI.Services;
using GAI.Ui;

namespace GAI.Forms;

public partial class LoginForm : Form
{
    public LoginForm()
    {
        InitializeComponent();
        AcceptButton = btnSubmit;
        btnSubmit.Click += (_, _) => Submit();
        Shown += (_, _) => txtLogin.Focus();
        panelLeft.Paint += LeftPaint;
        foreach (Control control in panelLeft.Controls)
            if (control is Label) control.BackColor = Color.Transparent;
    }

    private void LeftPaint(object sender, PaintEventArgs e)
    {
        using var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
            ((Control)sender).ClientRectangle, Theme.Navy, Theme.NavyDark, 60f);
        e.Graphics.FillRectangle(brush, ((Control)sender).ClientRectangle);
    }

    private void Submit()
    {
        lblError.Text = "";
        try
        {
            btnSubmit.Enabled = false;
            AuthService.Login(txtLogin.Text, txtPassword.Text);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            lblError.Text = ex.Message;
            txtPassword.SelectAll();
            txtPassword.Focus();
        }
        finally
        {
            btnSubmit.Enabled = true;
        }
    }
}
