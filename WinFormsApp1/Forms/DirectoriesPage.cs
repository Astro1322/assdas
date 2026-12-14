using System.Data;
using GAI.Data;
using GAI.Services;
using GAI.Ui;

namespace GAI.Forms;

public partial class DirectoriesPage : UserControl, IPageRefresh
{
    private string _key = "brands";

    public DirectoriesPage()
    {
        InitializeComponent();
        lstDirectories.DrawMode = DrawMode.OwnerDrawFixed;
        lstDirectories.DrawItem += (_, e) =>
        {
            if (e.Index < 0) return;
            var selected = (e.State & DrawItemState.Selected) != 0;
            using var back = new SolidBrush(selected ? Theme.Selection : Theme.Card);
            e.Graphics.FillRectangle(back, e.Bounds);
            var text = lstDirectories.Items[e.Index]?.ToString() ?? "";
            TextRenderer.DrawText(e.Graphics, text, Theme.Base,
                new Rectangle(e.Bounds.X + 12, e.Bounds.Y, e.Bounds.Width - 16, e.Bounds.Height),
                Theme.Text, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        };
        lstDirectories.SelectedIndexChanged += (_, _) =>
        {
            if (lstDirectories.SelectedItem is not DirectoryItem item) return;
            _key = item.Key;
            Reload();
        };
        btnRefresh.Click += (_, _) => Reload();
        btnAdd.Click += (_, _) => Add();
        btnEdit.Click += (_, _) => EditSelected();
        btnDelete.Click += (_, _) => DeleteSelected();
        grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) EditSelected(); };

        var items = new[]
        {
            new DirectoryItem("brands", "Марки автомобилей"),
            new DirectoryItem("models", "Модели автомобилей"),
            new DirectoryItem("colors", "Цвета"),
            new DirectoryItem("types", "Типы транспортных средств"),
            new DirectoryItem("categories", "Категории ТС"),
            new DirectoryItem("reasons", "Причины отказов"),
            new DirectoryItem("departments", "Подразделения ГАИ"),
            new DirectoryItem("documents", "Виды документов")
        };
        lstDirectories.Items.AddRange(items);
        lstDirectories.SelectedIndex = 0;
    }

    public void Reload()
    {
        try
        {
            grid.DataSource = Query();
            Ui.Ui.HideColumns(grid, "ID", "Name", "Code", "Address", "Phone");
            lblCount.Text = "Записей: " + grid.RowCount;
        }
        catch (Exception ex) { Ui.Ui.Error(ex.Message); }
    }

    private DataTable Query() => _key switch
    {
        "brands" => Db.Query("SELECT BrandID AS ID, Name AS Name, Name AS [Марка] FROM dbo.VehicleBrands ORDER BY Name"),
        "models" => Db.Query(@"
SELECT m.ModelID AS ID, m.Name AS Name, b.Name AS [Марка], m.Name AS [Модель]
FROM dbo.VehicleModels m JOIN dbo.VehicleBrands b ON b.BrandID=m.BrandID
ORDER BY b.Name, m.Name"),
        "colors" => Db.Query("SELECT ColorID AS ID, Name AS Name, Name AS [Цвет] FROM dbo.VehicleColors ORDER BY Name"),
        "types" => Db.Query("SELECT VehicleTypeID AS ID, Name AS Name, Name AS [Тип] FROM dbo.VehicleTypes ORDER BY Name"),
        "categories" => Db.Query("SELECT CategoryID AS ID, Code AS Code, Name AS Name, Code AS [Код], Name AS [Категория] FROM dbo.VehicleCategories ORDER BY Code"),
        "reasons" => Db.Query("SELECT ReasonID AS ID, Code AS Code, Name AS Name, Code AS [Код], Name AS [Причина], IsActive AS [Активна] FROM dbo.RejectionReasons ORDER BY Name"),
        "departments" => Db.Query("SELECT DepartmentID AS ID, Code AS Code, Name AS Name, Address AS Address, Phone AS Phone, Code AS [Код], Name AS [Подразделение], Address AS [Адрес], Phone AS [Телефон] FROM dbo.Departments ORDER BY Name"),
        "documents" => Db.Query(@"SELECT DocumentTypeID AS ID, Code AS Code, Name AS Name, Code AS [Код], Name AS [Документ],
       CASE WHEN IsMandatory=1 THEN N'Да' ELSE N'Нет' END AS [Обязательный]
FROM dbo.DocumentTypes ORDER BY SortOrder, Name"),
        _ => Db.Query("SELECT 1 AS ID")
    };

    private int SelectedId() => Ui.Ui.SelectedId(grid, "ID");

    private sealed record Entry(string Name, string Code, int ParentId, string Address, string Phone);

    /// <summary>Показывает диалог справочника и возвращает введённые значения (null — отмена).</summary>
    private Entry Ask(string title, Action<DirectoryEditForm> setup)
    {
        using var form = new DirectoryEditForm(title);
        setup(form);
        return form.ShowDialog(this) == DialogResult.OK
            ? new Entry(form.NameValue, form.Code, form.ParentId, form.Address, form.Phone)
            : null;
    }

    private void Add()
    {
        try
        {
            switch (_key)
            {
                case "brands":
                    if (Ask("Новая марка", f => f.SetCode("", false)) is not { } brand) return;
                    Db.Execute("INSERT INTO dbo.VehicleBrands (Name) VALUES (@n)", Db.P("@n", brand.Name));
                    AuditService.Log("DICTIONARY_ADD", "VehicleBrands", null, brand.Name);
                    break;
                case "models":
                    if (Ask("Новая модель", f => f.SetCode("", false).SetParent(LookupService.Brands(), null, "Марка *")) is not { } model) return;
                    Db.Execute("INSERT INTO dbo.VehicleModels (BrandID, Name) VALUES (@b, @n)",
                        Db.P("@b", model.ParentId), Db.P("@n", model.Name));
                    break;
                case "colors":
                    if (Ask("Новый цвет", f => f.SetCode("", false)) is not { } color) return;
                    Db.Execute("INSERT INTO dbo.VehicleColors (Name) VALUES (@n)", Db.P("@n", color.Name));
                    break;
                case "types":
                    if (Ask("Новый тип ТС", f => f.SetCode("", false)) is not { } type) return;
                    Db.Execute("INSERT INTO dbo.VehicleTypes (Name) VALUES (@n)", Db.P("@n", type.Name));
                    break;
                case "categories":
                    if (Ask("Новая категория", f => f.SetCode("")) is not { } category) return;
                    Db.Execute("INSERT INTO dbo.VehicleCategories (Code, Name) VALUES (@c, @n)",
                        Db.P("@c", category.Code), Db.P("@n", category.Name));
                    break;
                case "reasons":
                    if (Ask("Новая причина отказа", f => f.SetCode("")) is not { } reason) return;
                    Db.Execute("INSERT INTO dbo.RejectionReasons (Code, Name) VALUES (@c, @n)",
                        Db.P("@c", reason.Code), Db.P("@n", reason.Name));
                    break;
                case "departments":
                    if (Ask("Новое подразделение", f => f.SetCode("").SetAddress("", true).SetPhone("", true)) is not { } department) return;
                    Db.Execute("INSERT INTO dbo.Departments (Code, Name, Address, Phone) VALUES (@c, @n, @a, @p)",
                        Db.P("@c", department.Code), Db.P("@n", department.Name),
                        Db.P("@a", Db.ValueOrNull(department.Address)), Db.P("@p", Db.ValueOrNull(department.Phone)));
                    break;
                case "documents":
                    if (Ask("Новый вид документа", f => f.SetCode("")) is not { } documentType) return;
                    Db.Execute(@"INSERT INTO dbo.DocumentTypes (Code, Name, AppliesToOwner, AppliesToVehicle, IsMandatory, SortOrder)
                                 VALUES (@c, @n, 1, 1, 0, 99)",
                        Db.P("@c", documentType.Code), Db.P("@n", documentType.Name));
                    break;
            }
            Reload();
        }
        catch (Exception ex) { Ui.Ui.Error(ex.Message); }
    }

    private void EditSelected()
    {
        var id = SelectedId();
        if (id == 0) { Ui.Ui.Warning("Выберите запись."); return; }
        try
        {
            switch (_key)
            {
                case "brands":
                    if (Ask("Марка", f => f.SetCode("", false).SetName(CurrentName())) is not { } brand) return;
                    Db.Execute("UPDATE dbo.VehicleBrands SET Name=@n WHERE BrandID=@id", Db.P("@n", brand.Name), Db.P("@id", id));
                    break;
                case "models":
                    var brandId = Db.Scalar<int>("SELECT BrandID FROM dbo.VehicleModels WHERE ModelID=@id", Db.P("@id", id));
                    if (Ask("Модель", f => f.SetCode("", false).SetName(CurrentName()).SetParent(LookupService.Brands(), brandId, "Марка *")) is not { } model) return;
                    Db.Execute("UPDATE dbo.VehicleModels SET BrandID=@b, Name=@n WHERE ModelID=@id",
                        Db.P("@b", model.ParentId), Db.P("@n", model.Name), Db.P("@id", id));
                    break;
                case "colors":
                    if (Ask("Цвет", f => f.SetCode("", false).SetName(CurrentName())) is not { } color) return;
                    Db.Execute("UPDATE dbo.VehicleColors SET Name=@n WHERE ColorID=@id", Db.P("@n", color.Name), Db.P("@id", id));
                    break;
                case "types":
                    if (Ask("Тип ТС", f => f.SetCode("", false).SetName(CurrentName())) is not { } type) return;
                    Db.Execute("UPDATE dbo.VehicleTypes SET Name=@n WHERE VehicleTypeID=@id", Db.P("@n", type.Name), Db.P("@id", id));
                    break;
                case "categories":
                    if (Ask("Категория ТС", f => f.SetCode(CurrentCode()).SetName(CurrentName())) is not { } category) return;
                    Db.Execute("UPDATE dbo.VehicleCategories SET Code=@c, Name=@n WHERE CategoryID=@id",
                        Db.P("@c", category.Code), Db.P("@n", category.Name), Db.P("@id", id));
                    break;
                case "reasons":
                    if (Ask("Причина отказа", f => f.SetCode(CurrentCode()).SetName(CurrentName())) is not { } reason) return;
                    Db.Execute("UPDATE dbo.RejectionReasons SET Code=@c, Name=@n WHERE ReasonID=@id",
                        Db.P("@c", reason.Code), Db.P("@n", reason.Name), Db.P("@id", id));
                    break;
                case "departments":
                    if (Ask("Подразделение", f => f.SetCode(CurrentCode()).SetName(CurrentName())
                            .SetAddress(CurrentValue("Address"), true).SetPhone(CurrentValue("Phone"), true)) is not { } department) return;
                    Db.Execute("UPDATE dbo.Departments SET Code=@c, Name=@n, Address=@a, Phone=@p WHERE DepartmentID=@id",
                        Db.P("@c", department.Code), Db.P("@n", department.Name),
                        Db.P("@a", Db.ValueOrNull(department.Address)), Db.P("@p", Db.ValueOrNull(department.Phone)), Db.P("@id", id));
                    break;
                case "documents":
                    if (Ask("Вид документа", f => f.SetCode(CurrentCode()).SetName(CurrentName())) is not { } documentType) return;
                    Db.Execute("UPDATE dbo.DocumentTypes SET Code=@c, Name=@n WHERE DocumentTypeID=@id",
                        Db.P("@c", documentType.Code), Db.P("@n", documentType.Name), Db.P("@id", id));
                    break;
            }
            Reload();
        }
        catch (Exception ex) { Ui.Ui.Error(ex.Message); }
    }

    private void DeleteSelected()
    {
        var id = SelectedId();
        if (id == 0) { Ui.Ui.Warning("Выберите запись."); return; }
        if (!Ui.Ui.Confirm("Удалить запись справочника?", "Удаление")) return;
        try
        {
            var (table, column) = _key switch
            {
                "brands" => ("VehicleBrands", "BrandID"),
                "models" => ("VehicleModels", "ModelID"),
                "colors" => ("VehicleColors", "ColorID"),
                "types" => ("VehicleTypes", "VehicleTypeID"),
                "categories" => ("VehicleCategories", "CategoryID"),
                "reasons" => ("RejectionReasons", "ReasonID"),
                "departments" => ("Departments", "DepartmentID"),
                "documents" => ("DocumentTypes", "DocumentTypeID"),
                _ => throw new InvalidOperationException("Неизвестный справочник.")
            };
            Db.Execute($"DELETE FROM dbo.{table} WHERE {column}=@id", Db.P("@id", id));
            AuditService.Log("DICTIONARY_DELETE", table, id, "Удалена запись справочника");
            Reload();
        }
        catch (Exception ex)
        {
            Ui.Ui.Error("Запись используется в других таблицах и не может быть удалена.\n\n" + ex.Message);
        }
    }

    private string CurrentName() => CurrentValue("Name");
    private string CurrentCode() => CurrentValue("Code");

    private string CurrentValue(string column) =>
        grid.CurrentRow?.DataBoundItem is DataRowView view && view.Row.Table.Columns.Contains(column)
            ? Convert.ToString(view[column])
            : "";

    private sealed record DirectoryItem(string Key, string Title)
    {
        public override string ToString() => Title;
    }
}
