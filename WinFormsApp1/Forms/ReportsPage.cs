using System.Data;
using GAI.Services;
using GAI.Ui;

namespace GAI.Forms;

public partial class ReportsPage : UserControl, IPageRefresh
{
    private const int SliceNone = 0;
    private const int SliceBrand = 1;
    private const int SliceDepartment = 2;

    private DataTable _result;
    private string _statusKind;
    private string _reportKey;
    private string _sliceMode;
    private int _sliceKindFilled = -1;
    private int _updating;

    public ReportsPage()
    {
        InitializeComponent();
        Ui.Ui.Bind(cboOwner, LookupService.Owners(includeInactive: true),
            allowEmpty: true, emptyText: "Все владельцы");

        cboReport.DataSource = ReportService.Reports;
        cboReport.DisplayMember = nameof(ReportDefinition.Name);
        cboReport.SelectedIndexChanged += (_, _) =>
        {
            if (Updating) return;
            UpdateFilters();
            if (_result != null) Build();
        };
        if (ReportService.Reports.Length > 0) cboReport.SelectedIndex = 0;

        var employees = LookupService.Employees();
        employees.Insert(0, new LookupItem { Id = 0, Name = "Все сотрудники" });
        cboEmployee.DataSource = employees;
        cboEmployee.DisplayMember = nameof(LookupItem.Name);
        cboEmployee.ValueMember = nameof(LookupItem.Id);

        Ui.Ui.Bind(cboSlice, new List<LookupItem>
        {
            new() { Id = SliceNone, Name = "Без фильтра" },
            new() { Id = SliceBrand, Name = "Марка → модель" },
            new() { Id = SliceDepartment, Name = "Подразделение → сотрудник" }
        });

        cboVariant.SelectedIndexChanged += (_, _) =>
        {
            if (Updating) return;
            UpdateVisibility();
            if (_result != null) Build();
        };
        chkPeriod.CheckedChanged += (_, _) =>
        {
            if (Updating) return;
            UpdateVisibility();
            if (_result != null) Build();
        };
        cboSlice.SelectedIndexChanged += (_, _) =>
        {
            if (Updating) return;
            if ((cboReport.SelectedItem as ReportDefinition)?.Key == "ownership") FillSubject();
            else FillSlice(SliceKind);
            UpdateVisibility();
            if (_result != null) Build();
        };
        cboSlice1.SelectedIndexChanged += (_, _) =>
        {
            if (Updating) return;
            FillSlice2(SliceKind);
            if (_result != null) Build();
        };
        cboSlice2.SelectedIndexChanged += (_, _) =>
        {
            if (Updating) return;
            if (_result != null) Build();
        };

        dtFrom.Value = new DateTime(DateTime.Today.Year, 1, 1);
        dtTo.Value = DateTime.Today;
        UpdateFilters();
        btnCsv.Enabled = btnExcel.Enabled = btnPrint.Enabled = false;
        btnBuild.Click += (_, _) => Build();
        btnCsv.Click += (_, _) => Export("csv");
        btnExcel.Click += (_, _) => Export("xls");
        btnPrint.Click += (_, _) => Export("print");
    }

    public void Reload()
    {
        UpdateFilters();
        if (_result == null) Build();
    }

    private bool Updating => _updating > 0;
    private int SliceKind => cboSlice.SelectedItem is LookupItem item ? item.Id : SliceNone;

    /// <summary>Отчёт и его разрез. Пересоздаёт списки вариантов, статусов и каскадных фильтров.</summary>
    private void UpdateFilters()
    {
        _updating++;
        try
        {
            var report = cboReport.SelectedItem as ReportDefinition;
            var key = report?.Key ?? "";
            lblDescription.Text = report?.Description ?? "";

            var hasVariants = report is { Variants.Length: > 0 };
            pnlVariant.Visible = hasVariants;
            if (hasVariants)
            {
                lblVariant.Text = report.VariantCaption + ":";
                // При смене отчёта разрез начинается с первого варианта, внутри отчёта выбор сохраняется.
                var keep = key == _reportKey ? (cboVariant.SelectedItem as LookupItem)?.Id ?? 0 : 0;
                var items = report.Variants
                    .Select((name, index) => new LookupItem { Id = index, Name = name })
                    .ToList();
                Ui.Ui.Bind(cboVariant, items, keep < report.Variants.Length ? keep : 0);
            }
            _reportKey = key;

            // Список отбора зависит от отчёта: каскад для заявлений, владелец/автомобиль для истории владения.
            if (key != _sliceMode)
            {
                _sliceMode = key;
                BindSliceItems(key);
            }

            var statusKind = key == "payments" ? "payment" : "application";
            if (_statusKind != statusKind)
            {
                _statusKind = statusKind;
                Ui.Ui.Bind(cboStatus,
                    statusKind == "payment" ? LookupService.PaymentStatuses() : LookupService.Statuses(),
                    allowEmpty: true);
            }

            if (key == "applications" && SliceKind != SliceNone && _sliceKindFilled != SliceKind)
                FillSlice(SliceKind);

            UpdateVisibility();
        }
        finally
        {
            _updating--;
        }
    }

    /// <summary>Наполняет список отбора: каскад для заявлений или владелец/автомобиль для истории владения.</summary>
    private void BindSliceItems(string key)
    {
        var items = key == "ownership"
            ? new List<LookupItem>
            {
                new() { Id = SliceNone, Name = "Без отбора" },
                new() { Id = 1, Name = "По владельцу" },
                new() { Id = 2, Name = "По автомобилю" }
            }
            : new List<LookupItem>
            {
                new() { Id = SliceNone, Name = "Без фильтра" },
                new() { Id = SliceBrand, Name = "Марка → модель" },
                new() { Id = SliceDepartment, Name = "Подразделение → сотрудник" }
            };
        Ui.Ui.Bind(cboSlice, items);
    }

    /// <summary>Заполняет список значений для отбора истории владения: владельцы или автомобили.</summary>
    private void FillSubject()
    {
        _updating++;
        try
        {
            switch (SliceKind)
            {
                case 1:
                    Ui.Ui.Bind(cboSubject, LookupService.Owners(includeInactive: true),
                        allowEmpty: true, emptyText: "Все владельцы");
                    break;
                case 2:
                    Ui.Ui.Bind(cboSubject, LookupService.Vehicles(),
                        allowEmpty: true, emptyText: "Все автомобили");
                    break;
                default:
                    Ui.Ui.Bind(cboSubject, Array.Empty<LookupItem>());
                    break;
            }
        }
        finally
        {
            _updating--;
        }
    }

    /// <summary>Заполняет первый список каскада (марки или подразделения).</summary>
    private void FillSlice(int kind)
    {
        _updating++;
        try
        {
            switch (kind)
            {
                case SliceBrand:
                    lblSlice1.Text = "Марка:";
                    lblSlice2.Text = "Модель:";
                    Ui.Ui.Bind(cboSlice1, LookupService.Brands(), allowEmpty: true, emptyText: "Все марки");
                    break;
                case SliceDepartment:
                    lblSlice1.Text = "Подразделение:";
                    lblSlice2.Text = "Сотрудник:";
                    Ui.Ui.Bind(cboSlice1, LookupService.Departments(), allowEmpty: true, emptyText: "Все подразделения");
                    break;
                default:
                    Ui.Ui.Bind(cboSlice1, Array.Empty<LookupItem>());
                    Ui.Ui.Bind(cboSlice2, Array.Empty<LookupItem>());
                    _sliceKindFilled = kind;
                    return;
            }
            _sliceKindFilled = kind;
            FillSlice2(kind);
        }
        finally
        {
            _updating--;
        }
    }

    /// <summary>Заполняет второй список каскада по выбранному значению первого.</summary>
    private void FillSlice2(int kind)
    {
        _updating++;
        try
        {
            var parentId = Ui.Ui.SelectedId(cboSlice1);
            if (kind == SliceBrand)
                Ui.Ui.Bind(cboSlice2, LookupService.Models(parentId), allowEmpty: true, emptyText: "Все модели");
            else if (kind == SliceDepartment)
                Ui.Ui.Bind(cboSlice2, LookupService.Employees(parentId), allowEmpty: true, emptyText: "Все сотрудники");
            else
                Ui.Ui.Bind(cboSlice2, Array.Empty<LookupItem>());
        }
        finally
        {
            _updating--;
        }
    }

    /// <summary>Показывает только те фильтры, которые влияют на выбранный отчёт и разрез.</summary>
    private void UpdateVisibility()
    {
        var key = (cboReport.SelectedItem as ReportDefinition)?.Key ?? "";
        var variant = cboVariant.SelectedItem is LookupItem item ? item.Id : 0;
        var applications = key == "applications";
        var ownership = key == "ownership";

        lblStatus.Visible = cboStatus.Visible = applications || key == "payments" || key == "actions";
        // При каскаде «подразделение → сотрудник» отдельный фильтр сотрудника не нужен.
        lblEmployee.Visible = cboEmployee.Visible = applications && SliceKind != SliceDepartment;
        lblOwner.Visible = cboOwner.Visible = applications || key == "documents" || (key == "fleet" && variant < 2);
        // «История владения»: период включается галочкой, вместо отдельной подписи.
        chkPeriod.Visible = ownership;
        var periodOn = !ownership || chkPeriod.Checked;
        lblPeriod.Visible = !ownership && periodOn && key != "documents" && !(key == "fleet" && variant < 2);
        dtFrom.Visible = dtTo.Visible = periodOn && key != "documents" && !(key == "fleet" && variant < 2);
        lblSlice.Visible = cboSlice.Visible = applications || ownership;
        var hasSlice = applications && SliceKind != SliceNone;
        pnlSlice.Visible = hasSlice;
        lblSubject.Visible = cboSubject.Visible = ownership && SliceKind != SliceNone;
        // Панель периода и статусов скрывается, если у отчёта нет ни одного из этих фильтров.
        pnlFilters.Visible = applications || key == "payments" || key == "actions" || ownership || (key == "fleet" && variant == 2);
    }

    private void Build()
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            var report = cboReport.SelectedItem as ReportDefinition;
            if (report == null) return;
            var variant = cboVariant.SelectedItem is LookupItem item ? item.Id : 0;

            var filter = new ReportFilter
            {
                From = dtFrom.Value.Date,
                To = dtTo.Value.Date,
                UsePeriod = report.Key != "ownership" || chkPeriod.Checked,
                StatusId = Ui.Ui.SelectedId(cboStatus),
                EmployeeId = Ui.Ui.SelectedId(cboEmployee),
                OwnerId = Ui.Ui.SelectedId(cboOwner)
            };
            if (report.Key == "ownership")
            {
                filter = filter with
                {
                    OwnerId = SliceKind == 1 ? Ui.Ui.SelectedId(cboSubject) : 0,
                    VehicleId = SliceKind == 2 ? Ui.Ui.SelectedId(cboSubject) : 0
                };
            }
            if (report.Key == "applications")
            {
                if (SliceKind == SliceBrand)
                    filter = filter with
                    {
                        BrandId = Ui.Ui.SelectedId(cboSlice1),
                        ModelId = Ui.Ui.SelectedId(cboSlice2)
                    };
                else if (SliceKind == SliceDepartment)
                    filter = filter with
                    {
                        DepartmentId = Ui.Ui.SelectedId(cboSlice1),
                        OperatorId = Ui.Ui.SelectedId(cboSlice2)
                    };
            }

            _result = ReportService.Build(report.Key, variant, filter);
            grid.DataSource = _result;
            lblRows.Text = "Строк: " + _result.Rows.Count + "   •   Сформировано: " + DateTime.Now.ToString("HH:mm:ss");
            if (report.Key == "payments" && _result.Rows.Count > 0)
            {
                var total = _result.Rows.Cast<DataRow>().Sum(r => Convert.ToDecimal(r["Сумма"]));
                lblRows.Text += "   •   Сумма: " + total.ToString("N2") + " ₽";
            }
            if (report.Key == "actions" && _result.Rows.Count > 0)
            {
                var total = _result.Rows.Cast<DataRow>().Sum(r => Convert.ToInt32(r["Заявлений"]));
                lblRows.Text += "   •   Всего заявлений: " + total;
            }
            btnCsv.Enabled = btnExcel.Enabled = btnPrint.Enabled = _result.Rows.Count > 0;
        }
        catch (Exception ex)
        {
            Ui.Ui.Error("Ошибка построения отчёта: " + ex.Message);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void Export(string kind)
    {
        if (_result == null || _result.Rows.Count == 0)
        {
            Ui.Ui.Warning("Сначала постройте отчёт.");
            return;
        }
        var report = cboReport.SelectedItem as ReportDefinition;
        var name = report?.Key ?? "report";
        try
        {
            if (kind == "print")
            {
                ExportService.Print(_result, report?.Name ?? "Отчёт");
                return;
            }
            using var dialog = new SaveFileDialog
            {
                Filter = kind == "csv" ? "CSV файл|*.csv" : "Excel файл|*.xls",
                FileName = name + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + (kind == "csv" ? ".csv" : ".xls")
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            if (kind == "csv") ExportService.ToCsv(_result, dialog.FileName);
            else ExportService.ToExcelHtml(_result, dialog.FileName, report?.Name ?? "Отчёт");
            Ui.Ui.Info("Отчёт сохранён: " + dialog.FileName);
        }
        catch (Exception ex) { Ui.Ui.Error(ex.Message); }
    }
}
