using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GAI.Ui;

namespace GAI.Forms;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        panelLeft = new Panel();
        lblVersion = new Label();
        lblAbout = new Label();
        panelLine = new Panel();
        lblBrandSub = new Label();
        lblBrand = new Label();
        panelRight = new Panel();
        lblHint = new Label();
        btnSubmit = new Button();
        lblError = new Label();
        txtPassword = new TextBox();
        lblPassword = new Label();
        txtLogin = new TextBox();
        lblLogin = new Label();
        lblSubtitle = new Label();
        lblTitle = new Label();
        panelLeft.SuspendLayout();
        panelRight.SuspendLayout();
        SuspendLayout();

        panelLeft.Controls.Add(lblVersion);
        panelLeft.Controls.Add(lblAbout);
        panelLeft.Controls.Add(panelLine);
        panelLeft.Controls.Add(lblBrandSub);
        panelLeft.Controls.Add(lblBrand);
        panelLeft.Dock = DockStyle.Left;
        panelLeft.BackColor = Theme.Navy;
        panelLeft.Location = new Point(0, 0);
        panelLeft.Name = "panelLeft";
        panelLeft.Size = new Size(430, 620);
        panelLeft.TabIndex = 0;

        // Список возможностей системы: точки-маркеры и подписи создаются одним циклом.
        var features = new[]
        {
            "Двухэтапная обработка заявлений",
            "Разграничение ролей оператора и инспектора",
            "Журнал всех действий сотрудников",
            "Аналитические отчёты и экспорт"
        };
        for (var i = 0; i < features.Length; i++)
        {
            var y = 300 + i * 32;
            panelLeft.Controls.Add(new Label
            {
                Text = "●",
                AutoSize = true,
                Font = new Font("Segoe UI", 8F),
                ForeColor = Theme.Accent,
                Location = new Point(50, y + 2),
                Name = "lblDot" + (i + 1),
                TabIndex = 4 + i * 2
            });
            panelLeft.Controls.Add(new Label
            {
                Text = features[i],
                AutoSize = true,
                Font = Theme.Base,
                ForeColor = Theme.SidebarText,
                Location = new Point(72, y),
                Name = "lblFeature" + (i + 1),
                TabIndex = 5 + i * 2
            });
        }

        lblVersion.AutoSize = true;
        lblVersion.Font = Theme.Small;
        lblVersion.ForeColor = Theme.SidebarMuted;
        lblVersion.Location = new Point(50, 540);
        lblVersion.Name = "lblVersion";
        lblVersion.Size = new Size(173, 15);
        lblVersion.TabIndex = 12;
        lblVersion.Text = "MSSQL • C# WinForms • .NET 8";

        lblAbout.AutoSize = true;
        lblAbout.Font = new Font("Segoe UI", 10.5F);
        lblAbout.ForeColor = Theme.SidebarText;
        lblAbout.Location = new Point(50, 196);
        lblAbout.Name = "lblAbout";
        lblAbout.Size = new Size(282, 76);
        lblAbout.TabIndex = 3;
        lblAbout.Text = "Информационная система постановки\r\nтранспортных средств на государственный\r\nучёт: заявления, документы, проверки,\r\nосмотр, решения и отчётность.";

        panelLine.BackColor = Theme.Accent;
        panelLine.Location = new Point(50, 178);
        panelLine.Name = "panelLine";
        panelLine.Size = new Size(64, 4);
        panelLine.TabIndex = 2;

        lblBrandSub.AutoSize = true;
        lblBrandSub.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblBrandSub.ForeColor = Theme.SidebarMuted;
        lblBrandSub.Location = new Point(50, 146);
        lblBrandSub.Name = "lblBrandSub";
        lblBrandSub.Size = new Size(190, 15);
        lblBrandSub.TabIndex = 1;
        lblBrandSub.Text = "УЧЁТ ТРАНСПОРТНЫХ СРЕДСТВ";

        lblBrand.AutoSize = true;
        lblBrand.Font = new Font("Segoe UI Semibold", 46F);
        lblBrand.ForeColor = Color.White;
        lblBrand.Location = new Point(46, 56);
        lblBrand.Name = "lblBrand";
        lblBrand.Size = new Size(151, 84);
        lblBrand.TabIndex = 0;
        lblBrand.Text = "ГАИ";

        panelRight.BackColor = Theme.Card;
        panelRight.Controls.Add(lblHint);
        panelRight.Controls.Add(btnSubmit);
        panelRight.Controls.Add(lblError);
        panelRight.Controls.Add(txtPassword);
        panelRight.Controls.Add(lblPassword);
        panelRight.Controls.Add(txtLogin);
        panelRight.Controls.Add(lblLogin);
        panelRight.Controls.Add(lblSubtitle);
        panelRight.Controls.Add(lblTitle);
        panelRight.Dock = DockStyle.Fill;
        panelRight.Location = new Point(430, 0);
        panelRight.Name = "panelRight";
        panelRight.Size = new Size(534, 620);
        panelRight.TabIndex = 1;

        lblHint.Font = Theme.Small;
        lblHint.ForeColor = Theme.Muted;
        lblHint.Location = new Point(66, 438);
        lblHint.Name = "lblHint";
        lblHint.Size = new Size(400, 96);
        lblHint.TabIndex = 8;
        lblHint.Text = "Демонстрационные учётные записи:\r\nadmin / admin\r\noperator / operator\r\ninspector / inspector\r\nmanager / manager";

        btnSubmit.BackColor = Theme.Accent;
        btnSubmit.FlatAppearance.BorderSize = 0;
        btnSubmit.FlatAppearance.MouseOverBackColor = Theme.AccentDark;
        btnSubmit.FlatStyle = FlatStyle.Flat;
        btnSubmit.Cursor = Cursors.Hand;
        btnSubmit.Font = Theme.BaseBold;
        btnSubmit.ForeColor = Color.White;
        btnSubmit.Location = new Point(66, 378);
        btnSubmit.Name = "btnSubmit";
        btnSubmit.Size = new Size(400, 42);
        btnSubmit.TabIndex = 7;
        btnSubmit.Text = "Войти в систему";
        btnSubmit.UseVisualStyleBackColor = false;

        lblError.Font = Theme.Base;
        lblError.ForeColor = Theme.Danger;
        lblError.Location = new Point(66, 334);
        lblError.Name = "lblError";
        lblError.Size = new Size(400, 40);
        lblError.TabIndex = 6;

        txtPassword.BorderStyle = BorderStyle.FixedSingle;
        txtPassword.Font = Theme.Base;
        txtPassword.BackColor = Theme.Card;
        txtPassword.ForeColor = Theme.Text;
        txtPassword.Location = new Point(66, 290);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(400, 24);
        txtPassword.TabIndex = 5;
        txtPassword.UseSystemPasswordChar = true;

        lblPassword.AutoSize = true;
        lblPassword.Font = Theme.Small;
        lblPassword.ForeColor = Theme.Muted;
        lblPassword.Location = new Point(66, 268);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(49, 15);
        lblPassword.TabIndex = 4;
        lblPassword.Text = "Пароль";

        txtLogin.BorderStyle = BorderStyle.FixedSingle;
        txtLogin.Font = Theme.Base;
        txtLogin.BackColor = Theme.Card;
        txtLogin.ForeColor = Theme.Text;
        txtLogin.Location = new Point(66, 218);
        txtLogin.Name = "txtLogin";
        txtLogin.Size = new Size(400, 24);
        txtLogin.TabIndex = 3;

        lblLogin.AutoSize = true;
        lblLogin.Font = Theme.Small;
        lblLogin.ForeColor = Theme.Muted;
        lblLogin.Location = new Point(66, 196);
        lblLogin.Name = "lblLogin";
        lblLogin.Size = new Size(41, 15);
        lblLogin.TabIndex = 2;
        lblLogin.Text = "Логин";

        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = Theme.Base;
        lblSubtitle.ForeColor = Theme.Muted;
        lblSubtitle.Location = new Point(66, 140);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(254, 17);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Введите учётные данные сотрудника ГАИ";

        lblTitle.AutoSize = true;
        lblTitle.Font = Theme.H1;
        lblTitle.ForeColor = Theme.Text;
        lblTitle.Location = new Point(66, 96);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(210, 37);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Вход в систему";

        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Theme.Card;
        ClientSize = new Size(964, 620);
        Controls.Add(panelRight);
        Controls.Add(panelLeft);
        Font = Theme.Base;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimumSize = new Size(980, 620);
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "ГАИ — Учёт транспортных средств — Вход";
        panelLeft.ResumeLayout(false);
        panelLeft.PerformLayout();
        panelRight.ResumeLayout(false);
        panelRight.PerformLayout();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Panel panelLeft;
    private System.Windows.Forms.Panel panelRight;
    private System.Windows.Forms.Label lblBrand;
    private System.Windows.Forms.Label lblBrandSub;
    private System.Windows.Forms.Panel panelLine;
    private System.Windows.Forms.Label lblAbout;
    private System.Windows.Forms.Label lblVersion;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblSubtitle;
    private System.Windows.Forms.Label lblLogin;
    private System.Windows.Forms.TextBox txtLogin;
    private System.Windows.Forms.Label lblPassword;
    private System.Windows.Forms.TextBox txtPassword;
    private System.Windows.Forms.Label lblError;
    private System.Windows.Forms.Button btnSubmit;
    private System.Windows.Forms.Label lblHint;
}
