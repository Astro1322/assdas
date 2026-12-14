using System.Data;
using GAI.Data;
using GAI.Models;
using GAI.Services;
using GAI.Ui;

namespace GAI.Forms;

public partial class ApplicationDetailsForm : Form
{
    private readonly int _appId;
    private DataRow _app;
    private string _statusCode = "";
    private string _stage = "OPERATOR";
    private bool _locked;
    private bool _canEdit;
    private bool _canOperator;
    private bool _canInspector;
    private int _checkCount;
    private bool _checksDirty;
    private bool _restrictionsDirty;
    private bool _inspectionDirty;

    public ApplicationDetailsForm(int appId)
    {
        _appId = appId;
        InitializeComponent();
        Ui.Ui.PlaceDialogButtons(this, btnOk, null);
        Ui.Ui.StyleTabs(tabs);
        Text = "Заявление — карточка обработки";
        btnOk.Text = "Закрыть";
        btnOk.Click += (_, _) => { DialogResult = DialogResult.OK; Close(); };

        btnTransfer.Click += (_, _) => Transfer();
        btnWithdraw.Click += (_, _) => Withdraw();
        btnAttach.Click += (_, _) => AttachDocument();
        btnPull.Click += (_, _) => PullDocuments();
        btnAddDoc.Click += (_, _) => AddDocument();
        btnDetach.Click += (_, _) => DetachDocument();
        btnOpenDoc.Click += (_, _) => OpenDocument();
        btnReturn.Click += (_, _) => Decide("RETURN");
        btnDecide.Click += (_, _) => DecideSelected();
        btnSaveChecks.Click += (_, _) => SaveChecks();
        btnSaveRestrictions.Click += (_, _) => SaveRestrictions();
        btnSaveInspection.Click += (_, _) => SaveInspection();
        FormClosing += (_, _) => SaveResultsSilently();

        // Скрытие вкладок по роли применяем после создания окна: до создания
        // дескриптора TabControl свойство TabPage.Visible игнорируется.
        Shown += (_, _) => ApplyPermissions();

        // Отмечаем изменения, чтобы при закрытии сохранять только реально введённые данные
        // и не плодить одинаковые записи в журнале.
        gridChecks.CellValueChanged += (_, _) => _checksDirty = true;
        gridChecks.CurrentCellDirtyStateChanged += (_, _) =>
        {
            if (gridChecks.IsCurrentCellDirty) gridChecks.CommitEdit(DataGridViewDataErrorContexts.Commit);
        };
        gridRestrictions.CellValueChanged += (_, _) => _restrictionsDirty = true;
        gridRestrictions.CurrentCellDirtyStateChanged += (_, _) =>
        {
            if (gridRestrictions.IsCurrentCellDirty) gridRestrictions.CommitEdit(DataGridViewDataErrorContexts.Commit);
        };
        foreach (var combo in new[] { cmbVin, cmbMarkings, cmbAltered, cmbConstruction, cmbConstructionLegal, cmbMatchesDocs })
        {
            combo.SelectedIndexChanged += (_, _) =>
            {
                _inspectionDirty = true;
                UpdateInspectionResult();
            };
        }
        cmbConstruction.SelectedIndexChanged += (_, _) => UpdateConstructionState();
        cmbConstructionLegal.SelectedIndexChanged += (_, _) => UpdateConstructionState();
        txtConstructionDoc.TextChanged += (_, _) =>
        {
            _inspectionDirty = true;
            UpdateInspectionResult();
        };
        txtInspNotes.TextChanged += (_, _) => _inspectionDirty = true;
        rdoApprove.CheckedChanged += (_, _) => UpdateDecisionState();
        rdoReject.CheckedChanged += (_, _) => UpdateDecisionState();

        var inspectors = LookupService.Employees(true);
        inspectors.Insert(0, new LookupItem { Id = 0, Name = "Не назначен" });
        cboInspector.DataSource = null;
        cboInspector.DisplayMember = nameof(LookupItem.Name);
        cboInspector.Items.Clear();
        foreach (var item in inspectors) cboInspector.Items.Add(item);
        cboInspector.SelectedIndex = 0;
        Ui.Ui.Bind(cboReason, LookupService.RejectionReasons(), allowEmpty: true, emptyText: "Выберите причину");

        BuildCheckColumns();
        BuildRestrictionColumns();
        Reload();
    }

    private void Reload()
    {
        try
        {
            var table = ApplicationService.Get(_appId);
            if (table.Rows.Count == 0) throw new InvalidOperationException("Заявление не найдено.");
            _app = table.Rows[0];
            _statusCode = Ui.Ui.Display(_app["StatusCode"]);
            _stage = ResolveStage();
            lblStage.Text = _stage == "INSPECTOR"
                ? "Этап: финальные проверки (инспектор)"
                : "Этап: предварительные проверки (оператор)";
            // Блокируем только завершённые заявления. Статусы «передано инспектору»
            // и «на проверке» в БД помечены IsLocked=1, но с ними ещё нужно работать.
            _locked = _statusCode is ApplicationService.StatusApproved or ApplicationService.StatusRejected
                or ApplicationService.StatusWithdrawn;
            _canOperator = Session.Current.IsOperator || Session.Current.IsAdmin;
            _canInspector = Session.Current.IsInspector || Session.Current.IsAdmin;
            _canEdit = !_locked && (_canOperator || _canInspector);

            // Форма решения заполняется заново при каждом открытии и обновлении карточки.
            rdoApprove.Checked = rdoReject.Checked = false;
            txtDecisionComment.Text = "";
            if (cboReason.Items.Count > 0) cboReason.SelectedIndex = 0;
            UpdateDecisionState();

            lblTitle.Text = "Заявление " + Ui.Ui.Display(_app["ApplicationNumber"]);
            lblStatus.Text = "Статус: " + Ui.Ui.Display(_app["StatusName"]);
            lblStatus.ForeColor = _statusCode switch
            {
                "APPROVED" => Theme.Success,
                "REJECTED" => Theme.Danger,
                "WITHDRAWN" => Theme.Warning,
                _ => Theme.Accent
            };

            ShowGeneral();
            LoadDocuments();
            LoadChecks();
            LoadRestrictions();
            LoadInspection();
            LoadDecisions();
            LoadHistory();

            ApplyPermissions();
        }
        catch (Exception ex)
        {
            Ui.Ui.Error(ex.Message);
        }
    }

    /// <summary>Видимость и доступность вкладок и кнопок по роли и статусу заявления.</summary>
    private void ApplyPermissions()
    {
        btnTransfer.Enabled = _canOperator && !_locked && _statusCode == ApplicationService.StatusInWork;
        btnWithdraw.Enabled = _canOperator && !_locked;
        btnAttach.Enabled = btnPull.Enabled = btnAddDoc.Enabled = btnDetach.Enabled = !_locked && _canEdit;
        btnSaveChecks.Enabled = CanEditChecks;
        gridChecks.ReadOnly = !CanEditChecks;
        btnSaveRestrictions.Enabled = !_locked && _canInspector;
        gridRestrictions.ReadOnly = _locked || !_canInspector;

        // Решение и осмотр — только финальный этап и только для инспектора (и администратора).
        var canDecide = _statusCode == ApplicationService.StatusInspection;
        // Осмотр виден инспектору всегда, но менять его можно только на финальной проверке.
        SetTabVisible(tabInspection, _canInspector);
        var inspectionEditable = CanEditInspection;
        foreach (var combo in new[] { cmbVin, cmbMarkings, cmbAltered, cmbConstruction, cmbMatchesDocs })
            combo.Enabled = inspectionEditable;
        txtInspNotes.ReadOnly = !inspectionEditable;
        btnSaveInspection.Enabled = inspectionEditable;
        UpdateConstructionState();
        SetTabVisible(tabDecision, _canInspector && (canDecide || _statusCode is ApplicationService.StatusApproved
            or ApplicationService.StatusRejected));
        // На закрытых заявлениях форма решения не нужна — остаётся только журнал решений.
        panelDecision.Visible = canDecide && _canInspector;
        btnDecide.Enabled = btnReturn.Enabled = canDecide && !_locked && _canInspector;
        if (_locked) lblLock.Visible = true;
    }

    /// <summary>Показывает или скрывает вкладку, сохраняя исходный порядок вкладок.</summary>
    private void SetTabVisible(TabPage page, bool visible)
    {
        var presented = tabs.TabPages.Contains(page);
        if (visible && !presented)
        {
            var order = new[] { tabGeneral, tabDocs, tabChecks, tabRestrictions, tabInspection, tabDecision, tabHistory };
            var index = 0;
            foreach (var candidate in order)
            {
                if (candidate == page) break;
                if (tabs.TabPages.Contains(candidate)) index++;
            }
            tabs.TabPages.Insert(index, page);
        }
        else if (!visible && presented)
        {
            // Не оставляем выбранной удаляемую вкладку.
            if (tabs.SelectedTab == page) tabs.SelectedIndex = 0;
            tabs.TabPages.Remove(page);
        }
    }

    private void ShowGeneral()
    {
        var rows = new[]
        {
            ("Номер заявления", _app["ApplicationNumber"]),
            ("Дата подачи", _app["ApplicationDate"]),
            ("Статус", _app["StatusName"]),
            ("Действие", _app["ActionName"]),
            ("Владелец", _app["OwnerName"]),
            ("Телефон владельца", _app["OwnerPhone"]),
            ("Адрес", _app["OwnerAddress"]),
            ("Паспорт", Ui.Ui.Display(_app["PassportSeries"]) + " " + Ui.Ui.Display(_app["PassportNumber"])),
            ("Автомобиль", Ui.Ui.Display(_app["BrandName"]) + " " + Ui.Ui.Display(_app["ModelName"])),
            ("VIN", _app["VIN"]),
            ("Номер кузова", _app["BodyNumber"]),
            ("Госномер", _app["RegistrationNumber"]),
            ("Год выпуска", _app["ManufactureYear"]),
            ("Цвет", _app["ColorName"]),
            ("Категория", _app["CategoryCode"]),
            ("Оператор", _app["OperatorName"]),
            ("Инспектор", _app["InspectorName"]),
            ("Комментарий", _app["Comment"]),
            ("Дата передачи", _app["SubmittedAt"]),
            ("Дата решения", _app["DecidedAt"])
        };

        gridGeneral.Rows.Clear();
        foreach (var (name, value) in rows)
        {
            var text = value is DBNull or null ? "" : Convert.ToString(value);
            gridGeneral.Rows.Add(name, string.IsNullOrWhiteSpace(text) ? "—" : text);
        }
        gridGeneral.Columns[0].FillWeight = 30;
        gridGeneral.Columns[1].FillWeight = 70;

        var inspectorId = _app["InspectorID"] is DBNull ? 0 : Convert.ToInt32(_app["InspectorID"]);
        foreach (LookupItem item in cboInspector.Items)
            if (item.Id == inspectorId) { cboInspector.SelectedItem = item; break; }
        txtComment.Text = Ui.Ui.Display(_app["Comment"]);
    }

    private void LoadDocuments()
    {
        // Документы владельца и автомобиля подхватываются автоматически:
        // ручное прикрепление нужно только для файлов из других карточек.
        if (!_locked)
        {
            try { DocumentService.AttachOwnerAndVehicleDocuments(_appId); }
            catch { /* карточка должна открываться даже без автоподхвата */ }
        }
        gridDocs.DataSource = DocumentService.ForApplication(_appId);
        Ui.Ui.HideColumns(gridDocs, "DocumentID", "DocumentTypeID", "DocumentStatusID", "OwnerID", "VehicleID", "FilePath", "OwnerName", "DocumentScope");
    }

    private void AttachDocument()
    {
        using var form = new AttachDocumentForm(_appId);
        if (form.ShowDialog(this) == DialogResult.OK) LoadDocuments();
    }

    private void PullDocuments()
    {
        try
        {
            var count = DocumentService.AttachOwnerAndVehicleDocuments(_appId);
            LoadDocuments();
            if (count > 0) Ui.Ui.Info("Автоматически прикреплено документов: " + count + ".");
            else Ui.Ui.Info("Новых документов владельца или автомобиля не найдено.");
        }
        catch (Exception ex) { Ui.Ui.Error(ex.Message); }
    }

    private void AddDocument()
    {
        int? ownerId = Db.Int(_app["OwnerID"]);
        int? vehicleId = Db.Int(_app["VehicleID"]);
        using var form = new AddDocumentForm(ownerId, vehicleId, _appId);
        if (form.ShowDialog(this) == DialogResult.OK) LoadDocuments();
    }

    private void DetachDocument()
    {
        if (gridDocs.CurrentRow?.DataBoundItem is not DataRowView view) return;
        DocumentService.DetachFromApplication(_appId, Convert.ToInt32(view["DocumentID"]));
        LoadDocuments();
    }

    private void OpenDocument()
    {
        if (gridDocs.CurrentRow?.DataBoundItem is not DataRowView view) return;
        try { DocumentService.Open(Ui.Ui.Display(view["FilePath"])); }
        catch (Exception ex) { Ui.Ui.Error(ex.Message); }
    }

    private void BuildCheckColumns()
    {
        gridChecks.Columns.Clear();
        gridChecks.Columns.Add(new DataGridViewTextBoxColumn { Name = "CheckTypeID", HeaderText = "ID", Visible = false });
        gridChecks.Columns.Add(new DataGridViewTextBoxColumn { Name = "CheckName", HeaderText = "Проверка", ReadOnly = true, Width = 290 });
        gridChecks.Columns.Add(new DataGridViewTextBoxColumn { Name = "Mandatory", HeaderText = "Обяз.", ReadOnly = true, Width = 55 });
        var results = new DataGridViewComboBoxColumn
        {
            Name = "Result",
            HeaderText = "Результат",
            Width = 165,
            // DropDown + автоподстановка, чтобы можно было вводить текст.
            DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox,
            FlatStyle = FlatStyle.Standard,
            DataSource = CheckResults(),
            DisplayMember = nameof(CheckResultOption.Name),
            ValueMember = nameof(CheckResultOption.Code),
            ValueType = typeof(string)
        };
        gridChecks.Columns.Add(results);
        gridChecks.Columns.Add(new DataGridViewTextBoxColumn { Name = "Comment", HeaderText = "Комментарий", Width = 280 });
        gridChecks.Columns.Add(new DataGridViewTextBoxColumn { Name = "CheckedBy", HeaderText = "Проверил", ReadOnly = true, Width = 150 });
        gridChecks.Columns["CheckName"].FillWeight = 230;
        gridChecks.Columns["Mandatory"].FillWeight = 55;
        gridChecks.Columns["Result"].FillWeight = 170;
        gridChecks.Columns["Comment"].FillWeight = 240;
        gridChecks.Columns["CheckedBy"].FillWeight = 130;

        // Для редактируемого комбобокса в гриде включаем автоподстановку и чёрный текст.
        gridChecks.EditingControlShowing -= GridChecks_EditingControlShowing;
        gridChecks.EditingControlShowing += GridChecks_EditingControlShowing;
        gridChecks.CellValidating -= GridChecks_CellValidating;
        gridChecks.CellValidating += GridChecks_CellValidating;
    }

    private void GridChecks_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
    {
        if (gridChecks.CurrentCell?.OwningColumn?.Name != "Result" || e.Control is not ComboBox combo)
            return;
        combo.DropDownStyle = ComboBoxStyle.DropDown;
        combo.AutoCompleteMode = AutoCompleteMode.Suggest;
        combo.AutoCompleteSource = AutoCompleteSource.ListItems;
        combo.ForeColor = Color.Black;
        combo.BackColor = Color.White;
    }

    private void GridChecks_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
    {
        if (gridChecks.Columns[e.ColumnIndex].Name != "Result") return;
        var text = Convert.ToString(e.FormattedValue)?.Trim();
        if (string.IsNullOrEmpty(text)) return;
        var options = (List<CheckResultOption>)((DataGridViewComboBoxColumn)gridChecks.Columns["Result"]).DataSource;
        var match = options.FirstOrDefault(o => string.Equals(o.Name, text, StringComparison.CurrentCultureIgnoreCase))
                    ?? options.FirstOrDefault(o => o.Name.StartsWith(text, StringComparison.CurrentCultureIgnoreCase));
        if (match != null)
        {
            gridChecks.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = match.Code;
            e.Cancel = false;
        }
    }

    private sealed class CheckResultOption
    {
        public string Code { get; init; } = "";
        public string Name { get; init; } = "";
        public override string ToString() => Name;
    }

    private static List<CheckResultOption> CheckResults()
    {
        var list = new List<CheckResultOption>();
        var t = Db.Query("SELECT ResultCode, Name FROM dbo.CheckResultValues ORDER BY ResultCode");
        foreach (DataRow r in t.Rows)
            list.Add(new CheckResultOption
            {
                Code = Convert.ToString(r["ResultCode"]),
                Name = Convert.ToString(r["Name"])
            });
        return list;
    }

    /// <summary>Проверки редактирует только роль, отвечающая за текущий этап.</summary>
    private bool CanEditChecks =>
        !_locked && (_stage == "INSPECTOR" ? _canInspector : _canOperator);

    /// <summary>Осмотр заполняет инспектор только на финальной проверке.</summary>
    private bool CanEditInspection =>
        !_locked && _canInspector && _statusCode == ApplicationService.StatusInspection;

    /// <summary>Этап проверок определяется статусом заявления, выбирать его вручную не нужно.</summary>
    private string ResolveStage()
    {
        switch (_statusCode)
        {
            case ApplicationService.StatusInWork:
                return "OPERATOR";
            case ApplicationService.StatusInspection:
            case ApplicationService.StatusApproved:
            case ApplicationService.StatusRejected:
                return "INSPECTOR";
            default:
                var inspectorRows = Db.Scalar<int>(@"
SELECT COUNT(*) FROM dbo.CheckResults cr
JOIN dbo.CheckStages cs ON cs.StageID=cr.StageID
WHERE cr.ApplicationID=@a AND cs.Code='INSPECTOR'", Db.P("@a", _appId));
                return inspectorRows > 0 ? "INSPECTOR" : "OPERATOR";
        }
    }

    private void LoadChecks()
    {
        var data = CheckService.Load(_appId, _stage);
        gridChecks.Rows.Clear();
        foreach (DataRow r in data.Rows)
        {
            var code = Ui.Ui.Display(r["ResultCode"]);
            gridChecks.Rows.Add(
                Convert.ToInt32(r["CheckTypeID"]),
                Ui.Ui.Display(r["CheckName"]),
                Convert.ToBoolean(r["IsMandatory"]) ? "да" : "нет",
                code,
                Ui.Ui.Display(r["Comment"]),
                Ui.Ui.Display(r["CheckedByName"]));
        }
        _checksDirty = false;
        var progress = CheckService.Progress(_appId, _stage);
        _checkCount = progress.Total;
        lblProgress.Text = $"Обязательных проверок: {progress.Total}, пройдено: {progress.Passed}";
        lblProgress.ForeColor = progress.Total > 0 && progress.Passed == progress.Total ? Theme.Success : Theme.Warning;
        lblProblems.Text = string.Join("\n", _stage == "INSPECTOR"
            ? ApplicationService.ValidateForDecision(_appId)
            : ApplicationService.ValidateForTransfer(_appId));
    }

    private void SaveChecks()
    {
        if (!SaveChecksCore(false)) return;
        LoadChecks();
        Ui.Ui.Info("Результаты проверок сохранены.");
    }

    private bool SaveChecksCore(bool silent)
    {
        if (!CanEditChecks) return true;
        try
        {
            gridChecks.EndEdit();
            var entries = new List<CheckEntry>();
            foreach (DataGridViewRow row in gridChecks.Rows)
            {
                if (row.IsNewRow) continue;
                var code = Convert.ToString(row.Cells["Result"].Value);
                if (string.IsNullOrWhiteSpace(code)) code = "NOT_CHECKED";
                entries.Add(new CheckEntry
                {
                    CheckTypeId = Convert.ToInt32(row.Cells["CheckTypeID"].Value),
                    ResultCode = code,
                    Comment = Convert.ToString(row.Cells["Comment"].Value) ?? ""
                });
            }
            CheckService.Save(_appId, _stage, entries);
            _checksDirty = false;
            return true;
        }
        catch (Exception ex)
        {
            if (!silent) Ui.Ui.Error(ex.Message);
            return false;
        }
    }

    private void BuildRestrictionColumns()
    {
        gridRestrictions.Columns.Clear();
        gridRestrictions.Columns.Add(new DataGridViewTextBoxColumn { Name = "TypeId", Visible = false });
        gridRestrictions.Columns.Add(new DataGridViewTextBoxColumn { Name = "Name", HeaderText = "Проверка", ReadOnly = true, Width = 300 });
        gridRestrictions.Columns.Add(new DataGridViewCheckBoxColumn { Name = "Found", HeaderText = "Обнаружено", Width = 100 });
        gridRestrictions.Columns.Add(new DataGridViewTextBoxColumn { Name = "Comment", HeaderText = "Комментарий", Width = 350 });
        gridRestrictions.Columns["Name"].FillWeight = 280;
        gridRestrictions.Columns["Found"].FillWeight = 100;
        gridRestrictions.Columns["Comment"].FillWeight = 350;
    }

    private void LoadRestrictions()
    {
        gridRestrictions.Rows.Clear();
        foreach (DataRow r in CheckService.RestrictionResults(_appId).Rows)
            gridRestrictions.Rows.Add(
                Convert.ToInt32(r["RestrictionTypeID"]),
                Ui.Ui.Display(r["Name"]),
                Convert.ToBoolean(r["IsFound"]),
                Ui.Ui.Display(r["Comment"]));
        _restrictionsDirty = false;
    }

    private void SaveRestrictions()
    {
        if (!SaveRestrictionsCore(false)) return;
        Ui.Ui.Info("Результаты проверки ограничений сохранены.");
    }

    private bool SaveRestrictionsCore(bool silent)
    {
        if (_locked || !_canInspector) return true;
        try
        {
            gridRestrictions.EndEdit();
            var items = new List<(int, bool, string)>();
            foreach (DataGridViewRow row in gridRestrictions.Rows)
            {
                if (row.IsNewRow) continue;
                items.Add((Convert.ToInt32(row.Cells["TypeId"].Value),
                    Convert.ToBoolean(row.Cells["Found"].Value ?? false),
                    Convert.ToString(row.Cells["Comment"].Value) ?? ""));
            }
            CheckService.SaveRestrictions(_appId, items);
            _restrictionsDirty = false;
            return true;
        }
        catch (Exception ex)
        {
            if (!silent) Ui.Ui.Error(ex.Message);
            return false;
        }
    }

    private void LoadInspection()
    {
        var inspection = InspectionService.Get(_appId);
        if (inspection == null)
        {
            SetAnswer(cmbVin, null);
            SetAnswer(cmbMarkings, null);
            SetAnswer(cmbAltered, null);
            SetAnswer(cmbConstruction, null);
            SetAnswer(cmbConstructionLegal, null);
            txtConstructionDoc.Text = "";
            txtInspNotes.Text = "";
            lblInspectedAt.Text = "Осмотр ещё не сохранён.";
            _inspectionDirty = false;
            UpdateInspectionResult();
            return;
        }

        SetAnswer(cmbVin, inspection.VinMatches);
        SetAnswer(cmbMarkings, inspection.MarkingsReadable);
        SetAnswer(cmbAltered, inspection.MarkingsAltered);
        SetAnswer(cmbConstruction, inspection.ConstructionChanged);
        SetAnswer(cmbConstructionLegal, inspection.ConstructionLegalized);
        txtConstructionDoc.Text = inspection.ConstructionDocument;
        txtInspNotes.Text = inspection.Notes;
        lblInspectedAt.Text = inspection.InspectedAt is DateTime dt
            ? "Осмотр: " + dt.ToString("dd.MM.yyyy HH:mm")
            : "Осмотр сохранён";
        _inspectionDirty = false;
        UpdateInspectionResult();
    }

    private static void SetAnswer(ComboBox combo, bool? value) =>
        combo.SelectedIndex = value is null ? 0 : value.Value ? 1 : 2;

    private static bool? Answer(ComboBox combo) => combo.SelectedIndex switch
    {
        1 => true,
        2 => false,
        _ => null
    };

    /// <summary>Узаконивание изменений конструкции отмечают только при изменённой конструкции.</summary>
    private void UpdateConstructionState()
    {
        var editable = CanEditInspection;
        var changed = Answer(cmbConstruction) == true;
        if (!changed)
        {
            cmbConstructionLegal.SelectedIndex = 0;
            txtConstructionDoc.Text = "";
        }
        cmbConstructionLegal.Enabled = editable && changed;

        var legal = changed && Answer(cmbConstructionLegal) == true;
        if (!legal) txtConstructionDoc.Text = "";
        txtConstructionDoc.ReadOnly = !(editable && legal);
    }

    /// <summary>Итог осмотра: все пункты заполнены, несоответствий нет, изменения конструкции узаконены.</summary>
    private void UpdateInspectionResult()
    {
        var values = new[]
        {
            Answer(cmbVin), Answer(cmbMarkings), Answer(cmbAltered),
            Answer(cmbConstruction), Answer(cmbMatchesDocs)
        };
        if (Array.Exists(values, v => v is null))
        {
            lblInspectionResult.Text = "Итог: заполнены не все пункты осмотра.";
            lblInspectionResult.ForeColor = Theme.Warning;
            return;
        }

        var constructionChanged = values[3] == true;
        var legalized = Answer(cmbConstructionLegal) == true;
        var hasDocument = txtConstructionDoc.Text.Trim().Length > 0;
        if (constructionChanged && Answer(cmbConstructionLegal) is null)
        {
            lblInspectionResult.Text = "Итог: не отмечено, узаконены ли изменения конструкции.";
            lblInspectionResult.ForeColor = Theme.Warning;
            return;
        }
        if (constructionChanged && !legalized)
        {
            lblInspectionResult.Text = "Итог: изменения конструкции не узаконены — одобрение невозможно.";
            lblInspectionResult.ForeColor = Theme.Danger;
            return;
        }
        if (constructionChanged && !hasDocument)
        {
            lblInspectionResult.Text = "Итог: укажите реквизиты разрешения / свидетельства.";
            lblInspectionResult.ForeColor = Theme.Warning;
            return;
        }

        var ok = values[0] == true && values[1] == true && values[2] == false &&
                 values[4] == true && (!constructionChanged || (legalized && hasDocument));
        lblInspectionResult.Text = ok
            ? constructionChanged
                ? "Итог: изменения конструкции узаконены, автомобиль соответствует документам."
                : "Итог: автомобиль соответствует документам."
            : "Итог: выявлены несоответствия — одобрение невозможно.";
        lblInspectionResult.ForeColor = ok ? Theme.Success : Theme.Danger;
    }

    private void SaveInspection()
    {
        if (!SaveInspectionCore(false)) return;
        LoadInspection();
        Ui.Ui.Info("Результаты осмотра сохранены.");
    }

    private bool SaveInspectionCore(bool silent)
    {
        if (_locked || !_canInspector) return true;
        try
        {
            InspectionService.Save(new Inspection
            {
                ApplicationID = _appId,
                VinMatches = Answer(cmbVin),
                MarkingsReadable = Answer(cmbMarkings),
                MarkingsAltered = Answer(cmbAltered),
                ConstructionChanged = Answer(cmbConstruction),
                ConstructionLegalized = Answer(cmbConstructionLegal),
                ConstructionDocument = txtConstructionDoc.Text,
                MatchesDocuments = Answer(cmbMatchesDocs),
                Notes = txtInspNotes.Text
            });
            _inspectionDirty = false;
            return true;
        }
        catch (Exception ex)
        {
            if (!silent) Ui.Ui.Error(ex.Message);
            return false;
        }
    }

    /// <summary>Сохранение только изменённых результатов без сообщений — при закрытии, передаче и решении.</summary>
    private void SaveResultsSilently()
    {
        if (_locked || _app == null) return;
        gridChecks.EndEdit();
        gridRestrictions.EndEdit();
        if (_checksDirty) SaveChecksCore(true);
        if (!_canInspector) return;
        if (_restrictionsDirty) SaveRestrictionsCore(true);
        if (_inspectionDirty) SaveInspectionCore(true);
    }

    private void Transfer()
    {
        try
        {
            SaveResultsSilently();
            var inspectorId = Ui.Ui.SelectedId(cboInspector);
            if (inspectorId == 0) throw new InvalidOperationException("Назначьте инспектора перед передачей.");
            ApplicationService.TransferToInspector(_appId, inspectorId);
            Ui.Ui.Info("Заявление передано инспектору.");
            Reload();
        }
        catch (Exception ex) { Ui.Ui.Error(ex.Message); }
    }

    private void Withdraw()
    {
        if (!Ui.Ui.Confirm("Отозвать заявление?", "Отзыв")) return;
        try { ApplicationService.Withdraw(_appId); Reload(); }
        catch (Exception ex) { Ui.Ui.Error(ex.Message); }
    }

    /// <summary>Проверяет выбранный вариант и причину, затем принимает решение.</summary>
    private void DecideSelected()
    {
        if (!rdoApprove.Checked && !rdoReject.Checked)
        {
            Ui.Ui.Info("Выберите вариант решения: «Одобрить регистрацию» или «Отказать в регистрации».");
            return;
        }

        var reject = rdoReject.Checked;
        if (reject && Ui.Ui.SelectedId(cboReason) == 0)
        {
            Ui.Ui.Error("Для отказа выберите причину.");
            cboReason.Focus();
            return;
        }

        Decide(reject ? "REJECT" : "APPROVE");
    }

    /// <summary>Причина отказа показывается только при выборе отказа.</summary>
    private void UpdateDecisionState()
    {
        var reject = rdoReject.Checked;
        lblReason.Visible = cboReason.Visible = reject;
        panelDecision.RowStyles[1].Height = reject ? 40 : 0;
        panelDecision.Height = reject ? 236 : 196;
    }

    private void Decide(string decision)
    {
        var question = decision switch
        {
            "APPROVE" => "Одобрить регистрацию по этому заявлению?",
            "REJECT" => "Отказать в регистрации по этому заявлению?",
            _ => "Вернуть заявление оператору?"
        };
        if (!Ui.Ui.Confirm(question, "Решение")) return;
        try
        {
            SaveResultsSilently();
            var reasonId = Ui.Ui.SelectedId(cboReason);
            ApplicationService.Decide(_appId, decision, txtDecisionComment.Text,
                decision == "REJECT" && reasonId > 0 ? reasonId : null);
            Ui.Ui.Info("Решение сохранено.");
            Reload();
        }
        catch (Exception ex) { Ui.Ui.Error(ex.Message); }
    }

    private void LoadDecisions()
    {
        gridDecisions.DataSource = ApplicationService.Decisions(_appId);
    }

    private void LoadHistory()
    {
        gridHistory.DataSource = ApplicationService.History(_appId);
    }

}
