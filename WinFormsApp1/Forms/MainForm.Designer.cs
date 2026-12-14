using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GAI.Ui;

namespace GAI.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        panelSidebar = new Panel();
        lblLogo = new Label();
        lblLogoSub = new Label();
        panelUser = new Panel();
        lblAvatar = new Label();
        lblUserName = new Label();
        lblUserRole = new Label();
        navFlow = new FlowLayoutPanel();
        lnkChangePassword = new LinkLabel();
        btnLogout = new Button();
        panelHeader = new Panel();
        lblPageTitle = new Label();
        lblPageSubtitle = new Label();
        lblToday = new Label();
        panelContent = new Panel();
        panelSidebar.SuspendLayout();
        panelUser.SuspendLayout();
        panelHeader.SuspendLayout();
        SuspendLayout();

        panelSidebar.BackColor = Theme.Navy;
        panelSidebar.Dock = DockStyle.Left;
        panelSidebar.Width = 260;
        panelSidebar.Controls.Add(lblLogo);
        panelSidebar.Controls.Add(lblLogoSub);
        panelSidebar.Controls.Add(panelUser);
        panelSidebar.Controls.Add(navFlow);
        panelSidebar.Controls.Add(lnkChangePassword);
        panelSidebar.Controls.Add(btnLogout);

        lblLogo.Text = "ГАИ";
        lblLogo.Font = new Font("Segoe UI Semibold", 26f);
        lblLogo.ForeColor = Color.White;
        lblLogo.AutoSize = true;
        lblLogo.Location = new Point(24, 20);

        lblLogoSub.Text = "УЧЁТ ТРАНСПОРТНЫХ СРЕДСТВ";
        lblLogoSub.Font = new Font("Segoe UI", 7.5f, FontStyle.Bold);
        lblLogoSub.ForeColor = Theme.SidebarMuted;
        lblLogoSub.AutoSize = true;
        lblLogoSub.Location = new Point(27, 72);

        panelUser.BackColor = Theme.NavyLight;
        panelUser.Location = new Point(16, 100);
        panelUser.Size = new Size(236, 76);
        panelUser.Controls.Add(lblAvatar);
        panelUser.Controls.Add(lblUserName);
        panelUser.Controls.Add(lblUserRole);

        lblAvatar.Text = "АА";
        lblAvatar.Font = new Font("Segoe UI Semibold", 12f);
        lblAvatar.ForeColor = Color.White;
        lblAvatar.BackColor = Theme.Accent;
        lblAvatar.TextAlign = ContentAlignment.MiddleCenter;
        lblAvatar.Size = new Size(42, 42);
        lblAvatar.Location = new Point(14, 17);

        lblUserName.Font = Theme.BaseBold;
        lblUserName.ForeColor = Color.White;
        lblUserName.Location = new Point(66, 16);
        lblUserName.Size = new Size(166, 20);
        lblUserName.AutoEllipsis = true;

        lblUserRole.Font = Theme.Small;
        lblUserRole.ForeColor = Theme.SidebarMuted;
        lblUserRole.Location = new Point(66, 38);
        lblUserRole.Size = new Size(166, 18);
        lblUserRole.AutoEllipsis = true;

        navFlow.FlowDirection = FlowDirection.TopDown;
        navFlow.WrapContents = false;
        navFlow.AutoScroll = true;
        navFlow.Location = new Point(12, 196);
        navFlow.Size = new Size(236, 520);
        navFlow.Padding = new Padding(0);
        navFlow.BackColor = Theme.Navy;

        lnkChangePassword.Text = "Сменить пароль";
        lnkChangePassword.Font = Theme.Small;
        lnkChangePassword.LinkColor = Theme.SidebarMuted;
        lnkChangePassword.VisitedLinkColor = Theme.SidebarMuted;
        lnkChangePassword.ActiveLinkColor = Color.White;
        lnkChangePassword.ForeColor = Theme.SidebarMuted;
        lnkChangePassword.AutoSize = true;
        lnkChangePassword.Location = new Point(26, 776);
        lnkChangePassword.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

        btnLogout.Text = "Выйти из учётной записи";
        btnLogout.Font = Theme.Base;
        btnLogout.ForeColor = Theme.SidebarText;
        btnLogout.BackColor = Theme.Navy;
        btnLogout.FlatStyle = FlatStyle.Flat;
        btnLogout.FlatAppearance.BorderSize = 0;
        btnLogout.FlatAppearance.MouseOverBackColor = Theme.NavyLight;
        btnLogout.TextAlign = ContentAlignment.MiddleLeft;
        btnLogout.Padding = new Padding(12, 0, 0, 0);
        btnLogout.Size = new Size(232, 40);
        btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnLogout.Location = new Point(12, 806);
        btnLogout.Cursor = Cursors.Hand;

        panelHeader.BackColor = Theme.Card;
        panelHeader.Dock = DockStyle.Top;
        panelHeader.Height = 82;
        panelHeader.Controls.Add(lblPageTitle);
        panelHeader.Controls.Add(lblPageSubtitle);
        panelHeader.Controls.Add(lblToday);

        lblPageTitle.Text = "Панель управления";
        lblPageTitle.Font = Theme.H2;
        lblPageTitle.ForeColor = Theme.Text;
        lblPageTitle.AutoSize = true;
        lblPageTitle.Location = new Point(28, 18);

        lblPageSubtitle.Text = "";
        lblPageSubtitle.Font = Theme.Small;
        lblPageSubtitle.ForeColor = Theme.Muted;
        lblPageSubtitle.AutoSize = true;
        lblPageSubtitle.Location = new Point(28, 48);

        lblToday.Font = Theme.Base;
        lblToday.ForeColor = Theme.Muted;
        lblToday.AutoSize = true;
        lblToday.Location = new Point(900, 32);
        lblToday.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        panelContent.BackColor = Theme.Background;
        panelContent.Dock = DockStyle.Fill;
        panelContent.Padding = new Padding(20);

        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Theme.Background;
        ClientSize = new Size(1400, 860);
        Font = Theme.Base;
        MinimumSize = new Size(1180, 740);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "ГАИ — Учёт транспортных средств";
        Controls.Add(panelContent);
        Controls.Add(panelHeader);
        Controls.Add(panelSidebar);
        panelSidebar.ResumeLayout(false);
        panelSidebar.PerformLayout();
        panelUser.ResumeLayout(false);
        panelHeader.ResumeLayout(false);
        panelHeader.PerformLayout();
        ResumeLayout(false);
    }

    private Panel panelSidebar;
    private Label lblLogo;
    private Label lblLogoSub;
    private Panel panelUser;
    private Label lblAvatar;
    private Label lblUserName;
    private Label lblUserRole;
    private FlowLayoutPanel navFlow;
    private LinkLabel lnkChangePassword;
    private Button btnLogout;
    private Panel panelHeader;
    private Label lblPageTitle;
    private Label lblPageSubtitle;
    private Label lblToday;
    private Panel panelContent;
}
