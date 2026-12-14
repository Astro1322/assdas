using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GAI.Ui;

namespace GAI.Forms;

partial class AddDocumentForm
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
        lblHint = new Label();
        lblOwner = new Label();
        cboOwner = Ui.Ui.Combo(null, 560);
        lblType = new Label();
        cboType = Ui.Ui.Combo(null, 560);
        lblNumber = new Label();
        txtNumber = Ui.Ui.TextBox();
        lblSeries = new Label();
        txtSeries = Ui.Ui.TextBox();
        lblIssuedBy = new Label();
        txtIssuedBy = Ui.Ui.TextBox();
        lblIssuedDate = new Label();
        dtIssued = Ui.Ui.Date(DateTime.Today);
        lblExpiry = new Label();
        dtExpiry = Ui.Ui.Date(DateTime.Today.AddYears(1), true);
        lblNotes = new Label();
        txtNotes = Ui.Ui.TextBox("", true, 50);
        lblFile = new Label();
        txtFile = Ui.Ui.TextBox();
        btnBrowse = Ui.Ui.Button("Обзор...", null, false, 100);
        btnOk = Ui.Ui.Button("Добавить", null, true, 130);
        btnCancel = Ui.Ui.Button("Отмена", null, false, 120);
        SuspendLayout();

        lblTitle.Text = "Новый документ";
        lblTitle.Font = Theme.H1;
        lblTitle.ForeColor = Theme.Text;
        lblTitle.AutoSize = true;
        lblTitle.Location = new Point(24, 20);
        lblHint.Text = "Файл копируется в папку документов приложения, в базе сохраняются путь и метаданные.";
        lblHint.ForeColor = Theme.Muted;
        lblHint.Font = Theme.Small;
        lblHint.Location = new Point(24, 62);
        lblHint.Size = new Size(592, 32);

        SetFieldLabel(lblOwner, "Владелец документа", 24, 104);
        cboOwner.Location = new Point(24, 124); cboOwner.Width = 592;
        SetFieldLabel(lblType, "Вид документа *", 24, 166);
        cboType.Location = new Point(24, 186); cboType.Width = 592;
        SetFieldLabel(lblNumber, "Номер документа", 24, 228);
        txtNumber.Location = new Point(24, 248); txtNumber.Width = 288;
        SetFieldLabel(lblSeries, "Серия", 328, 228);
        txtSeries.Location = new Point(328, 248); txtSeries.Width = 288;
        SetFieldLabel(lblIssuedBy, "Кем выдан", 24, 290);
        txtIssuedBy.Location = new Point(24, 310); txtIssuedBy.Width = 592;
        SetFieldLabel(lblIssuedDate, "Дата выдачи", 24, 352);
        dtIssued.Location = new Point(24, 372); dtIssued.Width = 288;
        SetFieldLabel(lblExpiry, "Действителен до (если применимо)", 328, 352);
        dtExpiry.Location = new Point(328, 372); dtExpiry.Width = 288;
        SetFieldLabel(lblNotes, "Примечание", 24, 414);
        txtNotes.Location = new Point(24, 434); txtNotes.Width = 592;
        SetFieldLabel(lblFile, "Файл (скан / PDF / изображение)", 24, 496);
        txtFile.Location = new Point(24, 516); txtFile.Width = 484; txtFile.ReadOnly = true;
        btnBrowse.Location = new Point(516, 516);
        btnBrowse.Height = 30;

        btnOk.Location = new Point(356, 568);
        btnCancel.Location = new Point(496, 568);

        BackColor = Theme.Card;
        ClientSize = new Size(640, 620);
        Font = Theme.Base;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "AddDocumentForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Добавление документа";
        Controls.AddRange(new Control[] { lblTitle, lblHint, lblOwner, cboOwner, lblType, cboType, lblNumber, txtNumber,
            lblSeries, txtSeries, lblIssuedBy, txtIssuedBy, lblIssuedDate, dtIssued, lblExpiry, dtExpiry, lblNotes,
            txtNotes, lblFile, txtFile, btnBrowse, btnOk, btnCancel });
        ResumeLayout(false);
    }

    private static void SetFieldLabel(Label label, string text, int x, int y)
    {
        label.Text = text;
        label.Font = Theme.Small;
        label.ForeColor = Theme.Muted;
        label.AutoSize = true;
        label.Location = new Point(x, y);
    }

    private Label lblTitle;
    private Label lblHint;
    private Label lblOwner;
    private ComboBox cboOwner;
    private Label lblType;
    private ComboBox cboType;
    private Label lblNumber;
    private TextBox txtNumber;
    private Label lblSeries;
    private TextBox txtSeries;
    private Label lblIssuedBy;
    private TextBox txtIssuedBy;
    private Label lblIssuedDate;
    private DateTimePicker dtIssued;
    private Label lblExpiry;
    private DateTimePicker dtExpiry;
    private Label lblNotes;
    private TextBox txtNotes;
    private Label lblFile;
    private TextBox txtFile;
    private Button btnBrowse;
    private Button btnOk;
    private Button btnCancel;
}
