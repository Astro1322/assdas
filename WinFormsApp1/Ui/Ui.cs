using System.Data;
using GAI.Services;

namespace GAI.Ui;

/// <summary>Фабрика элементов интерфейса и вспомогательные методы.</summary>
public static class Ui
{
    public static Button Button(string text, EventHandler onClick, bool primary = false, int width = 0, int height = 34)
    {
        var b = new Button
        {
            Text = text,
            AutoSize = false,
            Height = height,
            Width = width > 0 ? width : TextRenderer.MeasureText(text, Theme.BaseBold).Width + 36,
            FlatStyle = FlatStyle.Flat,
            Font = Theme.BaseBold,
            Cursor = Cursors.Hand,
            BackColor = primary ? Theme.Accent : Theme.Card,
            ForeColor = primary ? Color.White : Theme.Text,
            Padding = new Padding(6, 0, 6, 0),
            UseVisualStyleBackColor = false
        };
        if (width > 0)
        {
            // Явно заданная ширина не должна обрезать текст кнопки.
            var minWidth = b.GetPreferredSize(Size.Empty).Width;
            if (b.Width < minWidth) b.Width = minWidth;
        }

        b.FlatAppearance.BorderSize = primary ? 0 : 1;
        b.FlatAppearance.BorderColor = Theme.Border;
        b.FlatAppearance.MouseOverBackColor = primary ? Theme.AccentDark : Theme.HoverBg;
        b.Click += onClick;
        return b;
    }

    public static Button DangerButton(string text, EventHandler onClick, int width = 0)
    {
        var b = Button(text, onClick, false, width);
        b.ForeColor = Theme.Danger;
        b.FlatAppearance.BorderColor = Theme.DangerBorder;
        return b;
    }

    public static Label Label(string text, Font font = null, Color? color = null)
    {
        return new Label
        {
            Text = text,
            Font = font ?? Theme.Base,
            ForeColor = color ?? Theme.Text,
            AutoSize = true,
            BackColor = Color.Transparent
        };
    }

    public static Label FieldLabel(string text) => new()
    {
        Text = text,
        Font = Theme.Small,
        ForeColor = Theme.Muted,
        AutoSize = true,
        Margin = new Padding(0, 8, 0, 2)
    };

    public static TextBox TextBox(string text = "", bool multiline = false, int height = 30)
    {
        return new TextBox
        {
            Text = text ?? "",
            Font = Theme.Base,
            BorderStyle = BorderStyle.FixedSingle,
            Multiline = multiline,
            Height = multiline ? height : 30,
            Width = 240,
            BackColor = Theme.Card,
            ForeColor = Theme.Text
        };
    }

    public static ComboBox Combo(object items = null, int width = 240)
    {
        var c = new ComboBox
        {
            Font = Theme.Base,
            // DropDown, а не DropDownList: в список можно печатать.
            // Suggest, а не SuggestAppend: хвост автоподстановки не выделяется в тексте
            // (при белом фоне он становился невидимым), а показывается списком.
            DropDownStyle = ComboBoxStyle.DropDown,
            AutoCompleteMode = AutoCompleteMode.Suggest,
            AutoCompleteSource = AutoCompleteSource.ListItems,
            Width = width,
            Height = 30,
            // Standard, а не Flat: у Flat выбранный элемент при фокусе рисуется
            // системным светло-синим цветом с белым текстом — текст «исчезает».
            FlatStyle = FlatStyle.Standard,
            BackColor = Theme.Card,
            ForeColor = Color.Black
        };
        // Enter фиксирует набранный текст как выбранный элемент; уход фокуса — тоже.
        c.KeyDown += ComboKeyDown;
        c.Leave += (_, _) => CommitComboText(c);
        c.SelectionChangeCommitted += (_, _) => ClearSelection(c);
        c.DropDownClosed += (_, _) => ClearSelection(c);
        c.GotFocus += (_, _) => ClearSelection(c);
        c.MouseUp += (_, _) => ClearSelection(c);
        if (items != null) c.DataSource = items;
        return c;
    }

    /// <summary>Фиксирует текст автоподстановки как выбранный элемент списка.</summary>
    private static void ComboKeyDown(object sender, KeyEventArgs e)
    {
        if (sender is not ComboBox combo || e.KeyCode != Keys.Enter || combo.DroppedDown) return;
        CommitComboText(combo);
        e.SuppressKeyPress = true;
        e.Handled = true;
    }

    /// <summary>Находит элемент по набранному тексту и делает его выбранным.</summary>
    private static void CommitComboText(ComboBox combo)
    {
        var text = combo.Text.Trim();
        if (text.Length == 0 || combo.Items.Count == 0) return;

        if (combo.SelectedItem != null && string.Equals(Display(combo, combo.SelectedItem), text,
                StringComparison.CurrentCultureIgnoreCase))
        {
            ClearSelection(combo);
            return;
        }

        var match = -1;
        for (var i = 0; i < combo.Items.Count; i++)
        {
            if (string.Equals(Display(combo, combo.Items[i]), text, StringComparison.CurrentCultureIgnoreCase))
            {
                match = i;
                break;
            }
        }

        if (match < 0)
        {
            for (var i = 0; i < combo.Items.Count; i++)
            {
                if (Display(combo, combo.Items[i]).StartsWith(text, StringComparison.CurrentCultureIgnoreCase))
                {
                    match = i;
                    break;
                }
            }
        }

        if (match >= 0)
        {
            combo.SelectedIndex = match;
            ClearSelection(combo);
        }
        else if (combo.SelectedItem != null)
        {
            combo.Text = Display(combo, combo.SelectedItem);
            ClearSelection(combo);
        }
    }

    /// <summary>Убирает выделение текста, чтобы оно не перекрывало введённое значение.</summary>
    private static void ClearSelection(ComboBox combo)
    {
        if (!combo.IsHandleCreated) return;
        combo.BeginInvoke(() =>
        {
            if (combo.IsDisposed) return;
            combo.SelectionStart = combo.Text?.Length ?? 0;
            combo.SelectionLength = 0;
        });
    }

    private static string Display(ComboBox combo, object item) => combo.GetItemText(item) ?? "";

    public static DateTimePicker Date(DateTime? value = null, bool allowNull = false)
    {
        var d = new DateTimePicker
        {
            Format = DateTimePickerFormat.Short,
            Font = Theme.Base,
            Width = 140,
            BackColor = Theme.Card,
            ForeColor = Theme.Text,
            ShowCheckBox = allowNull,
            Checked = value.HasValue || !allowNull
        };
        if (value.HasValue) d.Value = value.Value;
        return d;
    }

    public static CheckBox Check(string text, bool value = false)
    {
        return new CheckBox
        {
            Text = text,
            Checked = value,
            Font = Theme.Base,
            AutoSize = true,
            ForeColor = Theme.Text
        };
    }

    /// <summary>Панель инструментов, которая переносит элементы на новую строку при нехватке ширины.</summary>
    public static FlowLayoutPanel ToolBar(bool soft = false)
    {
        return new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = true,
            FlowDirection = FlowDirection.LeftToRight,
            BackColor = soft ? Theme.SoftBg : Theme.Card,
            Padding = new Padding(12, 10, 12, 10),
            Margin = new Padding(0)
        };
    }

    /// <summary>Единые отступы и вертикальное выравнивание элементов панели инструментов.</summary>
    public static void AlignToolBar(FlowLayoutPanel bar)
    {
        foreach (Control control in bar.Controls)
        {
            var top = control switch
            {
                System.Windows.Forms.TextBox => 5,
                System.Windows.Forms.ComboBox => 4,
                System.Windows.Forms.DateTimePicker => 4,
                System.Windows.Forms.CheckBox => 9,
                System.Windows.Forms.Label => 10,
                _ => 0
            };
            control.Margin = new Padding(0, top, 8, 0);
        }
    }

    /// <summary>Единое оформление модального окна: белый фон, базовый шрифт, центр родителя.</summary>
    public static void StyleDialog(Form form)
    {
        form.BackColor = Theme.Card;
        form.Font = Theme.Base;
        form.StartPosition = FormStartPosition.CenterParent;
    }

    /// <summary>Ставит кнопки диалога в правый нижний угол с едиными отступами.</summary>
    public static void PlaceDialogButtons(Form form, Button primary, Button secondary,
        int right = 24, int bottom = 18, int gap = 12)
    {
        if (primary != null) primary.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        if (secondary != null) secondary.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

        void Place()
        {
            var height = Math.Max(primary?.Height ?? 0, secondary?.Height ?? 0);
            var y = form.ClientSize.Height - bottom - height;

            if (secondary != null)
            {
                secondary.Location = new Point(form.ClientSize.Width - right - secondary.Width,
                    y + (height - secondary.Height) / 2);
            }

            if (primary != null)
            {
                var primaryRight = secondary != null
                    ? secondary.Left - gap
                    : form.ClientSize.Width - right;
                primary.Location = new Point(primaryRight - primary.Width,
                    y + (height - primary.Height) / 2);
            }
        }

        Place();
        form.Load += (_, _) => Place();
    }

    /// <summary>Вкладка карточки: белый фон и одинаковые внутренние отступы.</summary>
    public static TabPage Tab(string text) => new()
    {
        Text = text,
        BackColor = Theme.Card,
        Padding = new Padding(12)
    };

    /// <summary>Поле поиска в верхней панели списка.</summary>
    public static TextBox SearchBox(string placeholder, int width = 200)
    {
        var box = TextBox();
        box.Width = width;
        box.PlaceholderText = placeholder;
        return box;
    }

    /// <summary>Белая карточка со списком: рамка и одинаковые отступы.</summary>
    public static Panel CardPanel()
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Theme.Card,
            Padding = new Padding(12)
        };
        panel.Paint += (_, e) =>
        {
            using var pen = new Pen(Theme.Border);
            e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
        };
        return panel;
    }

    /// <summary>Строка «Найдено записей: N» под списком.</summary>
    public static Label CountLabel() => new()
    {
        Dock = DockStyle.Bottom,
        Height = 26,
        Font = Theme.Small,
        ForeColor = Theme.Muted
    };

    /// <summary>Подпись фильтра в панели инструментов.</summary>
    public static void StyleFilterLabel(Label label, string text)
    {
        label.Text = text;
        label.Font = Theme.Small;
        label.ForeColor = Theme.Muted;
        label.AutoSize = true;
    }

    public static void StyleTabs(TabControl tabs)
    {
        tabs.BackColor = Theme.HeaderBg;
        tabs.DrawMode = TabDrawMode.OwnerDrawFixed;
        tabs.Padding = new Point(14, 6);
        tabs.DrawItem += (_, e) =>
        {
            var rect = e.Bounds;
            if (rect.Width <= 0 || rect.Height <= 0) return;
            var selected = (e.State & DrawItemState.Selected) != 0;
            using (var back = new SolidBrush(selected ? Theme.Card : Theme.HeaderBg))
                e.Graphics.FillRectangle(back, rect);
            using (var pen = new Pen(Theme.Border))
                e.Graphics.DrawRectangle(pen, rect.X, rect.Y, rect.Width - 1, rect.Height - 1);
            TextRenderer.DrawText(e.Graphics, tabs.TabPages[e.Index].Text, Theme.BaseBold, rect,
                selected ? Theme.Accent : Theme.Muted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        };
    }

    /// <summary>Русские заголовки для колонок, приходящих из SQL-запросов.</summary>
    private static readonly Dictionary<string, string> ColumnTitles = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ID"] = "ID",
        ["Name"] = "Наименование",
        ["Code"] = "Код",
        ["FullName"] = "ФИО / наименование",
        ["BirthDate"] = "Дата рождения",
        ["INN"] = "ИНН",
        ["PassportSeries"] = "Серия паспорта",
        ["PassportNumber"] = "Номер паспорта",
        ["PassportIssuedBy"] = "Кем выдан паспорт",
        ["PassportIssuedDate"] = "Дата выдачи паспорта",
        ["Address"] = "Адрес",
        ["Phone"] = "Телефон",
        ["Email"] = "Эл. почта",
        ["RepresentativeOf"] = "Представитель",
        ["PowerOfAttorneyNumber"] = "Номер доверенности",
        ["PowerOfAttorneyDate"] = "Дата доверенности",
        ["PowerOfAttorneyExpiry"] = "Доверенность действует до",
        ["IsActive"] = "Активен",
        ["CreatedAt"] = "Создано",
        ["OwnerTypeName"] = "Тип владельца",
        ["OwnershipTypeName"] = "Форма владения",
        ["VehiclesCount"] = "Автомобилей",
        ["OwnershipFrom"] = "Владеет с",
        ["OwnershipTo"] = "Владеет по",
        ["OwnershipReason"] = "Основание",
        ["OwnershipCurrent"] = "Текущий",
        ["BrandName"] = "Марка",
        ["ModelName"] = "Модель",
        ["ColorName"] = "Цвет",
        ["TypeName"] = "Тип ТС",
        ["CategoryCode"] = "Категория",
        ["Category"] = "Категория",
        ["OwnerName"] = "Владелец",
        ["DocumentScope"] = "Относится к",
        ["VehicleName"] = "Автомобиль",
        ["VehicleDisplay"] = "Автомобиль",
        ["VehicleRegNumber"] = "Госномер ТС",
        ["RegistrationNumber"] = "Госномер",
        ["VIN"] = "VIN",
        ["BodyNumber"] = "Номер кузова",
        ["ChassisNumber"] = "Номер шасси",
        ["EngineNumber"] = "Номер двигателя",
        ["ManufactureYear"] = "Год выпуска",
        ["Mileage"] = "Пробег",
        ["IsDisposed"] = "Утилизирован",
        ["ApplicationID"] = "ID заявления",
        ["ApplicationNumber"] = "Номер заявления",
        ["ApplicationDate"] = "Дата заявления",
        ["StatusName"] = "Статус",
        ["StatusCode"] = "Код статуса",
        ["ActionName"] = "Действие",
        ["OperatorName"] = "Оператор",
        ["InspectorName"] = "Инспектор",
        ["ChangedAt"] = "Дата изменения",
        ["NewStatus"] = "Новый статус",
        ["OldStatus"] = "Прежний статус",
        ["ChangedByName"] = "Кто изменил",
        ["DecisionDate"] = "Дата решения",
        ["DecisionType"] = "Решение",
        ["DecisionComment"] = "Комментарий",
        ["ReasonName"] = "Причина отказа",
        ["DocumentTypeName"] = "Вид документа",
        ["DocumentNumber"] = "Номер документа",
        ["Series"] = "Серия",
        ["IssuedBy"] = "Кем выдан",
        ["IssuedDate"] = "Дата выдачи",
        ["IssueDate"] = "Дата выдачи",
        ["ExpiryDate"] = "Действителен до",
        ["Notes"] = "Примечания",
        ["UploadedAt"] = "Загружен",
        ["UploadedByName"] = "Загрузил",
        ["FilePath"] = "Путь к файлу",
        ["FileName"] = "Файл",
        ["PlateNumber"] = "Номер",
        ["RegionCode"] = "Регион",
        ["PlateTypeName"] = "Тип номера",
        ["PlateStatusName"] = "Статус номера",
        ["Login"] = "Логин",
        ["Position"] = "Должность",
        ["DepartmentName"] = "Подразделение",
        ["RolesText"] = "Роли",
        ["LastLoginAt"] = "Последний вход",
        ["CheckName"] = "Проверка",
        ["IsMandatory"] = "Обязательная",
        ["ResultCode"] = "Код результата",
        ["ResultName"] = "Результат",
        ["CheckDate"] = "Дата проверки",
        ["CheckedByName"] = "Проверил",
        ["IsFound"] = "Обнаружено",
        ["Comment"] = "Комментарий",
        ["Action"] = "Действие",
        ["Entity"] = "Объект",
        ["Details"] = "Подробности",
        ["UserName"] = "Сотрудник",
        ["OwnerID"] = "ID владельца",
        ["OwnerTypeID"] = "ID типа владельца",
        ["OwnershipTypeID"] = "ID формы владения",
        ["VehicleID"] = "ID автомобиля",
        ["BrandID"] = "ID марки",
        ["ModelID"] = "ID модели",
        ["ColorID"] = "ID цвета",
        ["CategoryID"] = "ID категории",
        ["VehicleTypeID"] = "ID типа ТС",
        ["CurrentOwnerID"] = "ID владельца",
        ["PlateID"] = "ID номера",
        ["PlateTypeID"] = "ID типа номера",
        ["PlateStatusID"] = "ID статуса номера",
        ["DocumentID"] = "ID документа",
        ["DocumentTypeID"] = "ID вида документа",
        ["DocumentStatusID"] = "ID статуса документа",
        ["UserID"] = "ID сотрудника",
        ["CheckTypeID"] = "ID проверки",
        ["RestrictionTypeID"] = "ID ограничения"
    };

    public static string ColumnTitle(string name) =>
        !string.IsNullOrWhiteSpace(name) && ColumnTitles.TryGetValue(name, out var title) ? title : name;

    /// <summary>Переводит технические имена колонок на русский, не трогая заданные вручную заголовки.</summary>
    public static void LocalizeHeaders(DataGridView grid)
    {
        foreach (DataGridViewColumn column in grid.Columns)
        {
            if (string.IsNullOrEmpty(column.HeaderText) ||
                string.Equals(column.HeaderText, column.Name, StringComparison.Ordinal))
                column.HeaderText = ColumnTitle(column.Name);
        }
    }

    /// <param name="softSelection">
    /// Для диалогов: выделение строки сливается с фоном, чтобы не перекрывать текст.
    /// </param>
    public static void StyleGrid(DataGridView grid, bool softSelection = false)
    {
        grid.BackgroundColor = Theme.Card;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = Theme.Border;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.HeaderBg;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.Text;
        grid.ColumnHeadersDefaultCellStyle.Font = Theme.BaseBold;
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
        grid.ColumnHeadersHeight = 38;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.DefaultCellStyle.BackColor = Theme.Card;
        grid.DefaultCellStyle.ForeColor = Theme.Text;
        grid.DefaultCellStyle.Font = Theme.Base;
        grid.DefaultCellStyle.SelectionBackColor = softSelection ? Theme.SoftBg : Theme.Selection;
        grid.DefaultCellStyle.SelectionForeColor = Theme.Text;
        grid.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
        grid.AlternatingRowsDefaultCellStyle.BackColor = Theme.RowAlt;
        if (softSelection)
        {
            // У чередующихся строк свой фон, поэтому и выделение должно совпадать с ним.
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = Theme.RowAlt;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Theme.Text;
            // Тонкая полоса слева показывает выбранную строку, не перекрывая текст.
            grid.RowPostPaint += (_, e) =>
            {
                if (e.RowIndex < 0 || e.RowIndex >= grid.Rows.Count || !grid.Rows[e.RowIndex].Selected) return;
                using var brush = new SolidBrush(Theme.Accent);
                e.Graphics.FillRectangle(brush, e.RowBounds.Left, e.RowBounds.Top, 3, e.RowBounds.Height);
            };
        }
        grid.RowTemplate.Height = 30;
        grid.RowHeadersVisible = false;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        grid.Dock = DockStyle.Fill;
        grid.DataBindingComplete += (_, _) => LocalizeHeaders(grid);
    }

    public static void Bind(ComboBox combo, IEnumerable<LookupItem> items, int? selectedId = null,
        bool allowEmpty = false, string emptyText = "Все")
    {
        // Элементы добавляются в Items, а не через DataSource: при привязке к DataSource
        // до создания окна WinForms сбрасывает выбранный элемент на первый при показе формы.
        combo.BeginUpdate();
        try
        {
            combo.DataSource = null;
            combo.Items.Clear();
            combo.DisplayMember = nameof(LookupItem.Name);
            if (allowEmpty) combo.Items.Add(new LookupItem { Id = 0, Name = emptyText });
            foreach (var item in items) combo.Items.Add(item);

            combo.SelectedIndex = -1;
            if (selectedId.HasValue)
            {
                for (var i = 0; i < combo.Items.Count; i++)
                {
                    if (combo.Items[i] is LookupItem item && item.Id == selectedId.Value)
                    {
                        combo.SelectedIndex = i;
                        break;
                    }
                }
            }
            if (combo.SelectedIndex < 0 && combo.Items.Count > 0) combo.SelectedIndex = 0;
        }
        finally
        {
            combo.EndUpdate();
        }
    }

    public static int SelectedId(ComboBox combo) =>
        combo.SelectedItem is LookupItem item ? item.Id : 0;

    /// <summary>Скрывает служебные колонки, если они есть в результате запроса.</summary>
    public static void HideColumns(DataGridView grid, params string[] names)
    {
        foreach (var name in names)
            if (grid.Columns[name] != null) grid.Columns[name].Visible = false;
    }

    /// <summary>Единый формат дат в указанных колонках списка.</summary>
    public static void DateColumns(DataGridView grid, params string[] names)
    {
        foreach (var name in names)
            if (grid.Columns[name] != null) grid.Columns[name].DefaultCellStyle.Format = "dd.MM.yyyy";
    }

    /// <summary>Задаёт вес колонки, если она есть в результате запроса.</summary>
    public static void Weight(DataGridView grid, string name, float weight)
    {
        if (grid.Columns[name] != null) grid.Columns[name].FillWeight = weight;
    }

    /// <summary>Идентификатор выбранной строки по указанной колонке (0 — ничего не выбрано).</summary>
    public static int SelectedId(DataGridView grid, string column) =>
        grid.CurrentRow?.DataBoundItem is DataRowView view ? Convert.ToInt32(view[column]) : 0;

    public static void Info(string message, string title = "Информация") =>
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void Error(string message, string title = "Ошибка") =>
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);

    public static void Warning(string message, string title = "Внимание") =>
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static bool Confirm(string message, string title = "Подтверждение") =>
        MessageBox.Show(message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    public static string Input(string caption, string title = "Ввод", bool password = false)
    {
        var box = TextBox();
        box.UseSystemPasswordChar = password;
        using var form = PromptForm(caption, title, new Size(420, 150), box, out _, out _);
        return form.ShowDialog() == DialogResult.OK ? box.Text : null;
    }

    /// <summary>Выбор значения из справочника в модальном окне.</summary>
    public static LookupItem Pick(string caption, string title, IEnumerable<LookupItem> items,
        string emptyText = null, int selectedId = 0)
    {
        var combo = Combo(null, 412);
        Bind(combo, items, selectedId > 0 ? selectedId : null,
            allowEmpty: emptyText != null, emptyText: emptyText ?? "Не выбрано");
        using var form = PromptForm(caption, title, new Size(460, 140), combo, out _, out _);
        return form.ShowDialog() == DialogResult.OK && combo.SelectedItem is LookupItem item && item.Id > 0
            ? item
            : null;
    }

    /// <summary>Каркас простого окна ввода: подпись сверху, поле под ней, кнопки справа внизу.</summary>
    private static Form PromptForm(string caption, string title, Size size, Control field,
        out Button ok, out Button cancel)
    {
        var form = new Form
        {
            Text = title,
            ClientSize = size,
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            BackColor = Theme.Card,
            Font = Theme.Base
        };
        var label = Label(caption);
        label.Location = new Point(24, 16);
        field.Location = new Point(24, 42);
        field.Width = size.Width - 48;
        ok = Button("OK", (_, _) => form.DialogResult = DialogResult.OK, true, 100);
        cancel = Button("Отмена", (_, _) => form.DialogResult = DialogResult.Cancel, false, 100);
        ok.Location = new Point(size.Width - 236, size.Height - 52);
        cancel.Location = new Point(size.Width - 124, size.Height - 52);
        form.Controls.AddRange(new Control[] { label, field, ok, cancel });
        form.AcceptButton = ok;
        form.CancelButton = cancel;
        return form;
    }

    public static string Display(object value) => value is null or DBNull ? "" : Convert.ToString(value);
}
