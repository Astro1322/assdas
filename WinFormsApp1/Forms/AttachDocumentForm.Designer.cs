using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GAI.Ui;

namespace GAI.Forms;

partial class AttachDocumentForm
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
        grid = new DataGridView();
        btnAttach = Ui.Ui.Button("Прикрепить", null, true, 130);
        btnCancel = Ui.Ui.Button("Отмена", null, false, 110);
        ((ISupportInitialize)grid).BeginInit();
        SuspendLayout();

        lblTitle.Text = "Документы владельца и автомобиля";
        lblTitle.Font = Theme.H1;
        lblTitle.ForeColor = Theme.Text;
        lblTitle.AutoSize = true;
        lblTitle.Location = new Point(24, 20);
        lblHint.Text = "Выберите документ из карточки владельца или автомобиля. Уже прикреплённые документы не отображаются.";
        lblHint.Font = Theme.Small;
        lblHint.ForeColor = Theme.Muted;
        lblHint.AutoSize = false;
        lblHint.Size = new Size(802, 30);
        lblHint.Location = new Point(24, 64);
        Ui.Ui.StyleGrid(grid, softSelection: true);
        grid.Dock = DockStyle.None;
        grid.Location = new Point(24, 100);
        grid.Size = new Size(802, 350);
        btnAttach.Location = new Point(576, 468);
        btnCancel.Location = new Point(716, 468);

        BackColor = Theme.Card;
        ClientSize = new Size(850, 520);
        Font = Theme.Base;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "AttachDocumentForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Прикрепление документа";
        Controls.AddRange(new Control[] { lblTitle, lblHint, grid, btnAttach, btnCancel });
        ((ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblTitle;
    private Label lblHint;
    private DataGridView grid;
    private Button btnAttach;
    private Button btnCancel;
}

