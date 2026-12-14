using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GAI.Ui;

namespace GAI.Forms;

partial class AttachVehicleDocumentForm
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
        lblVehicle = new Label();
        lblHint = new Label();
        grid = new DataGridView();
        lblCount = new Label();
        btnAttach = Ui.Ui.Button("Прикрепить", null, true, 130);
        btnCancel = Ui.Ui.Button("Отмена", null, false, 110);
        ((ISupportInitialize)grid).BeginInit();
        SuspendLayout();

        lblTitle.Text = "Прикрепление существующих документов";
        lblTitle.Font = Theme.H1;
        lblTitle.ForeColor = Theme.Text;
        lblTitle.AutoSize = true;
        lblTitle.Location = new Point(24, 20);

        lblVehicle.Text = "";
        lblVehicle.Font = Theme.Base;
        lblVehicle.ForeColor = Theme.Text;
        lblVehicle.AutoSize = true;
        lblVehicle.Location = new Point(24, 62);

        lblHint.Text = "Выберите ранее зарегистрированные документы. Владелец подставляется автоматически " +
                       "из автомобиля или документа; при необходимости документ переносится с другого автомобиля.";
        lblHint.Font = Theme.Small;
        lblHint.ForeColor = Theme.Muted;
        lblHint.AutoSize = false;
        lblHint.Size = new Size(832, 32);
        lblHint.Location = new Point(24, 90);

        Ui.Ui.StyleGrid(grid, softSelection: true);
        grid.Dock = DockStyle.None;
        grid.Location = new Point(24, 126);
        grid.Size = new Size(832, 350);

        lblCount.Dock = DockStyle.None;
        lblCount.Font = Theme.Small;
        lblCount.ForeColor = Theme.Muted;
        lblCount.AutoSize = true;
        lblCount.Location = new Point(24, 484);

        btnAttach.Location = new Point(606, 506);
        btnCancel.Location = new Point(746, 506);

        BackColor = Theme.Card;
        ClientSize = new Size(880, 558);
        Font = Theme.Base;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "AttachVehicleDocumentForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Прикрепление существующих документов";
        Controls.AddRange(new Control[] { lblTitle, lblVehicle, lblHint, grid, lblCount, btnAttach, btnCancel });
        ((ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblTitle;
    private Label lblVehicle;
    private Label lblHint;
    private DataGridView grid;
    private Label lblCount;
    private Button btnAttach;
    private Button btnCancel;
}

