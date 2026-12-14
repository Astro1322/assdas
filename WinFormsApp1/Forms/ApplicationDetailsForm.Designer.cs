using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GAI.Ui;

namespace GAI.Forms;

partial class ApplicationDetailsForm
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
        lblStatus = new Label();
        lblLock = new Label();
        btnOk = Ui.Ui.Button("Закрыть", null, false, 110);
        tabs = new TabControl();

        tabGeneral = Ui.Ui.Tab("Данные заявления");
        gridGeneral = new DataGridView();
        panelGeneral = new FlowLayoutPanel();
        cboInspector = Ui.Ui.Combo(null, 200);
        txtComment = Ui.Ui.TextBox("", true, 36);
        btnTransfer = Ui.Ui.Button("Передать инспектору", null, true, 165);
        btnWithdraw = Ui.Ui.Button("Отозвать", null, false, 100);

        tabDocs = Ui.Ui.Tab("Документы");
        gridDocs = new DataGridView();
        panelDocs = new FlowLayoutPanel();
        btnAttach = Ui.Ui.Button("Прикрепить из базы", null, true, 165);
        btnPull = Ui.Ui.Button("Подтянуть документы", null, false, 175);
        btnAddDoc = Ui.Ui.Button("+ Новый документ", null, false, 155);
        btnDetach = Ui.Ui.Button("Открепить", null, false, 110);
        btnOpenDoc = Ui.Ui.Button("Открыть файл", null, false, 120);

        tabChecks = Ui.Ui.Tab("Проверки");
        panelChecks = new Panel();
        lblStage = new Label();
        lblStage.Font = Theme.BaseBold;
        lblStage.ForeColor = Theme.Text;
        lblStage.AutoSize = true;
        lblStage.Location = new Point(10, 13);
        btnSaveChecks = Ui.Ui.Button("Сохранить проверки", null, true, 165);
        btnSaveChecks.Location = new Point(340, 6);
        lblProgress = new Label();
        lblProgress.Font = Theme.BaseBold;
        lblProgress.ForeColor = Theme.Success;
        lblProgress.AutoSize = true;
        lblProgress.Location = new Point(530, 12);
        gridChecks = new DataGridView();
        lblProblems = new Label();
        lblProblems.Font = Theme.Small;
        lblProblems.ForeColor = Theme.Warning;
        lblProblems.AutoSize = false;
        lblProblems.Dock = DockStyle.Bottom;
        lblProblems.Height = 110;
        lblProblems.Padding = new Padding(10, 6, 10, 6);

        tabRestrictions = Ui.Ui.Tab("Ограничения");
        gridRestrictions = new DataGridView();
        btnSaveRestrictions = Ui.Ui.Button("Сохранить ограничения", null, true, 185);
        panelRestrictions = new FlowLayoutPanel();

        tabInspection = Ui.Ui.Tab("Осмотр ТС");
        panelInspection = new Panel();
        lblInspIntro = new Label();
        tblInspection = new TableLayoutPanel();
        cmbVin = Ui.Ui.Combo(null, 150);
        cmbMarkings = Ui.Ui.Combo(null, 150);
        cmbAltered = Ui.Ui.Combo(null, 150);
        cmbConstruction = Ui.Ui.Combo(null, 150);
        cmbConstructionLegal = Ui.Ui.Combo(null, 150);
        cmbMatchesDocs = Ui.Ui.Combo(null, 150);
        txtConstructionDoc = Ui.Ui.TextBox();
        txtInspNotes = Ui.Ui.TextBox("", true, 90);
        btnSaveInspection = Ui.Ui.Button("Сохранить осмотр", null, true, 165);
        lblInspectionResult = new Label();
        lblInspectedAt = new Label();

        tabDecision = Ui.Ui.Tab("Решение");
        panelDecision = new TableLayoutPanel();
        rdoApprove = new RadioButton();
        rdoReject = new RadioButton();
        cboReason = Ui.Ui.Combo(null, 380);
        txtDecisionComment = Ui.Ui.TextBox("", true, 70);
        btnDecide = Ui.Ui.Button("Принять решение", null, true, 170);
        btnReturn = Ui.Ui.Button("Вернуть оператору", null, false, 165);
        gridDecisions = new DataGridView();

        tabHistory = Ui.Ui.Tab("История");
        gridHistory = new DataGridView();

        tabs.SuspendLayout();
        tabGeneral.SuspendLayout();
        tabDocs.SuspendLayout();
        tabChecks.SuspendLayout();
        panelChecks.SuspendLayout();
        tabRestrictions.SuspendLayout();
        tabInspection.SuspendLayout();
        panelInspection.SuspendLayout();
        tabDecision.SuspendLayout();
        panelDecision.SuspendLayout();
        tabHistory.SuspendLayout();
        ((ISupportInitialize)gridGeneral).BeginInit();
        ((ISupportInitialize)gridDocs).BeginInit();
        ((ISupportInitialize)gridChecks).BeginInit();
        ((ISupportInitialize)gridRestrictions).BeginInit();
        ((ISupportInitialize)gridDecisions).BeginInit();
        ((ISupportInitialize)gridHistory).BeginInit();
        SuspendLayout();

        lblTitle.Font = Theme.H1;
        lblTitle.ForeColor = Theme.Text;
        lblTitle.AutoSize = true;
        lblTitle.Location = new Point(24, 16);
        lblStatus.Font = Theme.Base;
        lblStatus.AutoSize = true;
        lblStatus.Location = new Point(24, 60);
        lblLock.Text = "Заявление закрыто — изменение данных запрещено";
        lblLock.Font = Theme.Base;
        lblLock.ForeColor = Theme.Danger;
        lblLock.AutoSize = true;
        lblLock.Location = new Point(300, 60);
        lblLock.Visible = false;
        btnOk.Location = new Point(1026, 738);
        btnOk.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

        tabs.Location = new Point(20, 86);
        tabs.Size = new Size(1120, 632);
        tabs.Font = Theme.Base;
        tabs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        // Основные данные
        Ui.Ui.StyleGrid(gridGeneral, softSelection: true);
        gridGeneral.Columns.Add("Field", "Поле");
        gridGeneral.Columns.Add("Value", "Значение");
        gridGeneral.AllowUserToAddRows = false;
        gridGeneral.RowHeadersVisible = false;
        gridGeneral.Dock = DockStyle.Fill;
        panelGeneral.Dock = DockStyle.Bottom;
        panelGeneral.Height = 70;
        panelGeneral.FlowDirection = FlowDirection.LeftToRight;
        panelGeneral.Padding = new Padding(6, 12, 6, 6);
        panelGeneral.Controls.AddRange(new Control[] { btnTransfer, btnWithdraw, cboInspector, txtComment });
        cboInspector.Margin = new Padding(3, 8, 8, 3);
        tabGeneral.Controls.Add(gridGeneral);
        tabGeneral.Controls.Add(panelGeneral);

        // Документы
        Ui.Ui.StyleGrid(gridDocs, softSelection: true);
        panelDocs.Dock = DockStyle.Top;
        panelDocs.Height = 48;
        panelDocs.Padding = new Padding(0, 6, 0, 0);
        panelDocs.Controls.AddRange(new Control[] { btnAttach, btnPull, btnAddDoc, btnDetach, btnOpenDoc });
        tabDocs.Controls.Add(gridDocs);
        tabDocs.Controls.Add(panelDocs);

        // Проверки
        panelChecks.Dock = DockStyle.Top;
        panelChecks.Height = 44;
        panelChecks.Controls.AddRange(new Control[] { lblStage, btnSaveChecks, lblProgress });
        Ui.Ui.StyleGrid(gridChecks, softSelection: true);
        gridChecks.Dock = DockStyle.Fill;
        gridChecks.AllowUserToAddRows = false;
        gridChecks.RowHeadersVisible = false;
        gridChecks.ReadOnly = false;
        tabChecks.Controls.Add(gridChecks);
        tabChecks.Controls.Add(lblProblems);
        tabChecks.Controls.Add(panelChecks);

        // Ограничения
        Ui.Ui.StyleGrid(gridRestrictions, softSelection: true);
        gridRestrictions.ReadOnly = false;
        gridRestrictions.AllowUserToAddRows = false;
        gridRestrictions.RowHeadersVisible = false;
        panelRestrictions.Dock = DockStyle.Top;
        panelRestrictions.Height = 44;
        panelRestrictions.Padding = new Padding(0, 5, 0, 0);
        panelRestrictions.Controls.Add(btnSaveRestrictions);
        tabRestrictions.Controls.Add(gridRestrictions);
        tabRestrictions.Controls.Add(panelRestrictions);

        // Осмотр
        panelInspection.Dock = DockStyle.Fill;
        panelInspection.AutoScroll = true;

        lblInspIntro.Text = "Осмотр проводится на финальной проверке. Отметьте каждый пункт — «Да» или «Нет».";
        lblInspIntro.Font = Theme.Base;
        lblInspIntro.ForeColor = Theme.Muted;
        lblInspIntro.AutoSize = true;
        lblInspIntro.Location = new Point(20, 16);

        tblInspection.Location = new Point(20, 52);
        tblInspection.Size = new Size(1060, 6 * 40);
        tblInspection.ColumnCount = 3;
        tblInspection.RowCount = 6;
        tblInspection.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 330));
        tblInspection.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
        tblInspection.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (var i = 0; i < 6; i++)
            tblInspection.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));

        foreach (var combo in new[] { cmbVin, cmbMarkings, cmbAltered, cmbConstruction, cmbConstructionLegal, cmbMatchesDocs })
        {
            combo.Items.AddRange(new object[] { "Не проверено", "Да", "Нет" });
            combo.SelectedIndex = 0;
        }

        InspectionRow(0, "VIN соответствует документам", cmbVin, "Сверить с ПТС/СТС и табличкой под стеклом");
        InspectionRow(1, "Маркировка нанесена и читается", cmbMarkings, "Без следов подделки и коррозии");
        InspectionRow(2, "Признаки изменения маркировки", cmbAltered, "«Да» — вмешательство в маркировку");
        InspectionRow(3, "Конструкция изменена", cmbConstruction, "«Да» — переоборудование автомобиля");
        InspectionRow(4, "Изменения конструкции узаконены", cmbConstructionLegal, "Разрешение ГИБДД и свидетельство о соответствии");
        InspectionRow(5, "Автомобиль соответствует документам", cmbMatchesDocs, "Марка, модель, год выпуска, цвет");

        AddField(panelInspection, "Реквизиты разрешения / свидетельства", txtConstructionDoc, 20, 300, 520, 30);
        AddField(panelInspection, "Замечания по осмотру", txtInspNotes, 20, 366, 1040, 90);
        btnSaveInspection.Location = new Point(20, 484);
        lblInspectedAt.Location = new Point(200, 490);
        lblInspectedAt.Font = Theme.Small;
        lblInspectedAt.ForeColor = Theme.Muted;
        lblInspectedAt.AutoSize = true;
        lblInspectionResult.Location = new Point(20, 530);
        lblInspectionResult.Font = Theme.BaseBold;
        lblInspectionResult.AutoSize = true;
        panelInspection.Controls.Add(lblInspIntro);
        panelInspection.Controls.Add(tblInspection);
        panelInspection.Controls.Add(btnSaveInspection);
        panelInspection.Controls.Add(lblInspectedAt);
        panelInspection.Controls.Add(lblInspectionResult);
        tabInspection.Controls.Add(panelInspection);

        // Решение
        panelDecision.Dock = DockStyle.Top;
        panelDecision.Height = 236;
        panelDecision.Padding = new Padding(10, 4, 10, 0);
        panelDecision.ColumnCount = 2;
        panelDecision.RowCount = 4;
        panelDecision.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 330));
        panelDecision.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panelDecision.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        panelDecision.RowStyles.Add(new RowStyle(SizeType.Absolute, 0));
        panelDecision.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));
        panelDecision.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));

        var variantLabel = Ui.Ui.FieldLabel("Вариант решения *");
        variantLabel.AutoSize = false;
        variantLabel.Dock = DockStyle.Fill;
        variantLabel.TextAlign = ContentAlignment.MiddleLeft;
        variantLabel.Margin = new Padding(0, 6, 10, 0);

        var variants = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Margin = new Padding(0)
        };
        rdoApprove.Text = "Одобрить регистрацию";
        rdoApprove.AutoSize = true;
        rdoApprove.Font = Theme.Base;
        rdoApprove.ForeColor = Theme.Text;
        rdoApprove.Margin = new Padding(0, 12, 28, 0);
        rdoReject.Text = "Отказать в регистрации";
        rdoReject.AutoSize = true;
        rdoReject.Font = Theme.Base;
        rdoReject.ForeColor = Theme.Text;
        rdoReject.Margin = new Padding(0, 12, 0, 0);
        variants.Controls.AddRange(new Control[] { rdoApprove, rdoReject });

        lblReason = Ui.Ui.FieldLabel("Причина отказа *");
        lblReason.AutoSize = false;
        lblReason.Dock = DockStyle.Fill;
        lblReason.TextAlign = ContentAlignment.MiddleLeft;
        lblReason.Margin = new Padding(0, 4, 10, 0);
        lblReason.Visible = false;

        var commentLabel = Ui.Ui.FieldLabel("Комментарий к решению");
        commentLabel.AutoSize = false;
        commentLabel.Dock = DockStyle.Fill;
        commentLabel.TextAlign = ContentAlignment.TopLeft;
        commentLabel.Margin = new Padding(0, 8, 10, 0);

        cboReason.Dock = DockStyle.Fill;
        cboReason.Margin = new Padding(0, 4, 0, 4);
        cboReason.Visible = false;
        txtDecisionComment.Dock = DockStyle.Fill;
        txtDecisionComment.Margin = new Padding(0, 8, 0, 8);

        var decisionButtons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            Margin = new Padding(0),
            Padding = new Padding(0, 8, 0, 0)
        };
        decisionButtons.Controls.AddRange(new Control[] { btnDecide, btnReturn });
        btnDecide.Margin = new Padding(0);
        btnReturn.Margin = new Padding(0, 0, 10, 0);

        panelDecision.Controls.Add(variantLabel, 0, 0);
        panelDecision.Controls.Add(variants, 1, 0);
        panelDecision.Controls.Add(lblReason, 0, 1);
        panelDecision.Controls.Add(cboReason, 1, 1);
        panelDecision.Controls.Add(commentLabel, 0, 2);
        panelDecision.Controls.Add(txtDecisionComment, 1, 2);
        panelDecision.Controls.Add(decisionButtons, 0, 3);
        panelDecision.SetColumnSpan(decisionButtons, 2);

        Ui.Ui.StyleGrid(gridDecisions, softSelection: true);
        tabDecision.Controls.Add(gridDecisions);
        tabDecision.Controls.Add(panelDecision);

        // История
        Ui.Ui.StyleGrid(gridHistory, softSelection: true);
        gridHistory.Dock = DockStyle.Fill;
        tabHistory.Controls.Add(gridHistory);

        tabs.TabPages.Add(tabGeneral);
        tabs.TabPages.Add(tabDocs);
        tabs.TabPages.Add(tabChecks);
        tabs.TabPages.Add(tabRestrictions);
        tabs.TabPages.Add(tabInspection);
        tabs.TabPages.Add(tabDecision);
        tabs.TabPages.Add(tabHistory);

        // Дополнительное окно оформляется тем же белым фоном, что и панель кнопок.
        BackColor = Theme.Card;
        ClientSize = new Size(1160, 790);
        MinimumSize = new Size(1050, 700);
        Font = Theme.Base;
        Name = "ApplicationDetailsForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Заявление";
        Controls.Add(btnOk);
        Controls.Add(lblLock);
        Controls.Add(lblStatus);
        Controls.Add(lblTitle);
        Controls.Add(tabs);
        tabs.ResumeLayout(false);
        tabGeneral.ResumeLayout(false);
        tabDocs.ResumeLayout(false);
        tabChecks.ResumeLayout(false);
        panelChecks.ResumeLayout(false);
        tabRestrictions.ResumeLayout(false);
        tabInspection.ResumeLayout(false);
        panelInspection.ResumeLayout(false);
        tabDecision.ResumeLayout(false);
        panelDecision.ResumeLayout(false);
        tabHistory.ResumeLayout(false);
        ((ISupportInitialize)gridGeneral).EndInit();
        ((ISupportInitialize)gridDocs).EndInit();
        ((ISupportInitialize)gridChecks).EndInit();
        ((ISupportInitialize)gridRestrictions).EndInit();
        ((ISupportInitialize)gridDecisions).EndInit();
        ((ISupportInitialize)gridHistory).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private static void AddField(Panel parent, string caption, Control control, int x, int y, int width, int height)
    {
        var label = Ui.Ui.FieldLabel(caption);
        label.Location = new Point(x, y);
        control.Location = new Point(x, y + 20);
        control.Width = width;
        control.Height = height;
        parent.Controls.Add(label);
        parent.Controls.Add(control);
    }

    /// <summary>Строка осмотра: критерий, ответ «Да/Нет» и пояснение.</summary>
    private void InspectionRow(int index, string caption, ComboBox combo, string hint)
    {
        var label = Ui.Ui.FieldLabel(caption);
        label.AutoSize = false;
        label.Dock = DockStyle.Fill;
        label.TextAlign = ContentAlignment.MiddleLeft;
        label.Margin = new Padding(0, 0, 10, 0);

        combo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        combo.Margin = new Padding(0, 7, 16, 7);

        var note = new Label
        {
            Text = hint,
            Font = Theme.Small,
            ForeColor = Theme.Muted,
            AutoSize = false,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(0)
        };

        tblInspection.Controls.Add(label, 0, index);
        tblInspection.Controls.Add(combo, 1, index);
        tblInspection.Controls.Add(note, 2, index);
    }

    private Label lblTitle;
    private Label lblStatus;
    private Label lblLock;
    private Button btnOk;
    private TabControl tabs;
    private TabPage tabGeneral;
    private DataGridView gridGeneral;
    private FlowLayoutPanel panelGeneral;
    private ComboBox cboInspector;
    private TextBox txtComment;
    private Button btnTransfer;
    private Button btnWithdraw;
    private TabPage tabDocs;
    private DataGridView gridDocs;
    private FlowLayoutPanel panelDocs;
    private Button btnAttach;
    private Button btnPull;
    private Button btnAddDoc;
    private Button btnDetach;
    private Button btnOpenDoc;
    private TabPage tabChecks;
    private Panel panelChecks;
    private Label lblStage;
    private Button btnSaveChecks;
    private Label lblProgress;
    private DataGridView gridChecks;
    private Label lblProblems;
    private TabPage tabRestrictions;
    private DataGridView gridRestrictions;
    private Button btnSaveRestrictions;
    private FlowLayoutPanel panelRestrictions;
    private TabPage tabInspection;
    private Panel panelInspection;
    private Label lblInspIntro;
    private TableLayoutPanel tblInspection;
    private ComboBox cmbVin;
    private ComboBox cmbMarkings;
    private ComboBox cmbAltered;
    private ComboBox cmbConstruction;
    private ComboBox cmbConstructionLegal;
    private ComboBox cmbMatchesDocs;
    private TextBox txtConstructionDoc;
    private TextBox txtInspNotes;
    private Button btnSaveInspection;
    private Label lblInspectionResult;
    private Label lblInspectedAt;
    private TabPage tabDecision;
    private TableLayoutPanel panelDecision;
    private RadioButton rdoApprove;
    private RadioButton rdoReject;
    private Label lblReason;
    private ComboBox cboReason;
    private TextBox txtDecisionComment;
    private Button btnDecide;
    private Button btnReturn;
    private DataGridView gridDecisions;
    private TabPage tabHistory;
    private DataGridView gridHistory;
}

