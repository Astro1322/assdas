using System.Data;
using GAI.Data;

namespace GAI.Services;

public class ReportDefinition
{
    public string Key { get; init; } = "";
    public string Name { get; init; } = "";
    public string Description { get; init; } = "";
    /// <summary>Подпись выпадающего списка разрезов (пусто — разрезов нет).</summary>
    public string VariantCaption { get; init; } = "";
    public string[] Variants { get; init; } = Array.Empty<string>();
    public override string ToString() => Name;
}

/// <summary>Параметры построения отчёта: период, фильтры и каскад «марка → модель» / «подразделение → сотрудник».</summary>
public sealed record ReportFilter
{
    public DateTime From { get; init; }
    public DateTime To { get; init; }
    /// <summary>Учитывать период (для отчётов, где период можно отключить галочкой).</summary>
    public bool UsePeriod { get; init; }
    public int StatusId { get; init; }
    public int EmployeeId { get; init; }
    public int OwnerId { get; init; }
    public int BrandId { get; init; }
    public int ModelId { get; init; }
    public int DepartmentId { get; init; }
    public int OperatorId { get; init; }
    public int VehicleId { get; init; }
}

/// <summary>Аналитические отчёты. Все запросы параметризованы, строятся динамически.</summary>
public static class ReportService
{
    public static readonly ReportDefinition[] Reports =
    {
        new()
        {
            Key = "applications", Name = "Заявления и решения",
            Description = "Реестр заявлений за период: статусы, решения, ответственные; отбор по марке и модели или по подразделению и сотруднику"
        },
        new()
        {
            Key = "fleet", Name = "Автопарк и владельцы",
            Description = "Автомобили с госномерами, владельцы и популярные марки за период",
            VariantCaption = "Разрез", Variants = new[] { "Автомобили", "Владельцы", "Марки и модели" }
        },
        new()
        {
            Key = "ownership", Name = "История владения",
            Description = "Кто и когда владел автомобилями: периоды владения и основания; отбор по владельцу или по автомобилю, при необходимости — за период"
        },
        new()
        {
            Key = "documents", Name = "Документы и сроки",
            Description = "Действие документов владельцев и автомобилей: просроченные и истекающие в ближайшие 30 дней",
            VariantCaption = "Показать", Variants = new[] { "Все документы", "Истекают (30 дней)", "Просроченные" }
        },
        new()
        {
            Key = "payments", Name = "Госпошлины",
            Description = "Начисленные и оплаченные государственные пошлины по заявлениям"
        },
        new()
        {
            Key = "actions", Name = "Востребованность действий",
            Description = "Какие регистрационные действия оформляются чаще: количество заявлений за период и доля от общего числа в процентах"
        }
    };

    public static DataTable Build(string key, int variant, ReportFilter filter)
    {
        return key switch
        {
            "applications" => Applications(filter),
            "fleet" => variant switch
            {
                1 => Owners(filter.OwnerId),
                2 => Brands(filter.From, filter.To),
                _ => Vehicles(filter.OwnerId)
            },
            "documents" => Documents(filter.OwnerId, variant),
            "ownership" => Ownership(filter),
            "payments" => Payments(filter.From, filter.To, filter.StatusId),
            "actions" => Actions(filter.From, filter.To, filter.StatusId),
            _ => Applications(filter)
        };
    }

    private static DataTable Applications(ReportFilter f)
    {
        return Db.Query(@"
SELECT a.ApplicationNumber AS [Номер], a.ApplicationDate AS [Дата], s.Name AS [Статус],
       o.FullName AS [Владелец], b.Name + N' ' + m.Name AS [Автомобиль],
       ISNULL(NULLIF(v.RegistrationNumber, N''), N'—') AS [Госномер], act.Name AS [Действие],
       CASE d.DecisionType WHEN 'APPROVE' THEN N'Одобрено' WHEN 'REJECT' THEN N'Отказ'
                           WHEN 'RETURN' THEN N'Возврат' ELSE N'—' END AS [Решение],
       ISNULL(rsn.Name, N'') AS [Причина отказа],
       u.FullName AS [Оператор], ISNULL(i.FullName, N'') AS [Инспектор], a.DecidedAt AS [Дата решения]
FROM dbo.Applications a
JOIN dbo.ApplicationStatuses s ON s.StatusID=a.StatusID
JOIN dbo.Owners o ON o.OwnerID=a.OwnerID
JOIN dbo.Vehicles v ON v.VehicleID=a.VehicleID
JOIN dbo.VehicleBrands b ON b.BrandID=v.BrandID
JOIN dbo.VehicleModels m ON m.ModelID=v.ModelID
JOIN dbo.RegistrationActionTypes act ON act.ActionTypeID=a.ActionTypeID
JOIN dbo.Users u ON u.UserID=a.OperatorID
LEFT JOIN dbo.Users i ON i.UserID=a.InspectorID
LEFT JOIN dbo.ApplicationDecisions d ON d.ApplicationID=a.ApplicationID
OUTER APPLY (
    SELECT TOP 1 rr.Name
    FROM dbo.DecisionReasons dr
    JOIN dbo.RejectionReasons rr ON rr.ReasonID=dr.ReasonID
    WHERE dr.DecisionID=d.DecisionID
    ORDER BY rr.Name
) rsn
WHERE a.ApplicationDate BETWEEN @from AND @to
  AND (@status=0 OR a.StatusID=@status)
  AND (@employee=0 OR a.OperatorID=@employee OR a.InspectorID=@employee)
  AND (@owner=0 OR a.OwnerID=@owner)
  AND (@brand=0 OR v.BrandID=@brand)
  AND (@model=0 OR v.ModelID=@model)
  AND (@department=0 OR u.DepartmentID=@department)
  AND (@operator=0 OR a.OperatorID=@operator)
  AND (@vehicle=0 OR a.VehicleID=@vehicle)
ORDER BY a.ApplicationDate DESC, a.ApplicationID DESC",
            Db.P("@from", f.From.Date), Db.P("@to", f.To.Date), Db.P("@status", f.StatusId),
            Db.P("@employee", f.EmployeeId), Db.P("@owner", f.OwnerId), Db.P("@brand", f.BrandId),
            Db.P("@model", f.ModelId), Db.P("@department", f.DepartmentId), Db.P("@operator", f.OperatorId),
            Db.P("@vehicle", f.VehicleId));
    }

    private static DataTable Vehicles(int ownerId)
    {
        return Db.Query(@"
SELECT ISNULL(vehicle_plates.Numbers, ISNULL(NULLIF(v.RegistrationNumber, N''), N'—')) AS [Госномера],
       ISNULL(v.VIN, N'') AS [VIN], b.Name AS [Марка], m.Name AS [Модель],
       v.ManufactureYear AS [Год], c.Name AS [Цвет], cat.Code AS [Категория],
       ISNULL(o.FullName, N'Не указан') AS [Владелец], ISNULL(o.Phone, N'') AS [Телефон],
       v.Mileage AS [Пробег], CASE WHEN v.IsDisposed=1 THEN N'Да' ELSE N'Нет' END AS [Утилизирован]
FROM dbo.Vehicles v
JOIN dbo.VehicleBrands b ON b.BrandID=v.BrandID
JOIN dbo.VehicleModels m ON m.ModelID=v.ModelID
LEFT JOIN dbo.VehicleColors c ON c.ColorID=v.ColorID
LEFT JOIN dbo.VehicleCategories cat ON cat.CategoryID=v.CategoryID
LEFT JOIN dbo.Owners o ON o.OwnerID=v.CurrentOwnerID
OUTER APPLY (
    SELECT STRING_AGG(p.PlateNumber + CASE WHEN p.RegionCode <> N'' THEN N' ' + p.RegionCode ELSE N'' END,
                      N', ') WITHIN GROUP (ORDER BY p.PlateNumber) AS Numbers
    FROM dbo.LicensePlates p
    WHERE p.VehicleID=v.VehicleID
) vehicle_plates
WHERE (@owner=0 OR v.CurrentOwnerID=@owner)
ORDER BY b.Name, m.Name, v.VIN",
            Db.P("@owner", ownerId));
    }

    private static DataTable Owners(int ownerId)
    {
        return Db.Query(@"
SELECT o.FullName AS [Владелец], ot.Name AS [Тип владельца], ISNULL(o.Phone, N'') AS [Телефон],
       (SELECT COUNT(*) FROM dbo.Vehicles vc WHERE vc.CurrentOwnerID=o.OwnerID) AS [Автомобилей],
       ISNULL(v.VIN, N'') AS [VIN], ISNULL(b.Name + N' ' + m.Name, N'—') AS [Автомобиль],
       ISNULL(vehicle_plates.Numbers, ISNULL(NULLIF(v.RegistrationNumber, N''), N'—')) AS [Госномера ТС],
       ISNULL(owner_plates.Numbers, N'—') AS [Личные номера],
       CASE WHEN v.VehicleID IS NULL THEN N'—' WHEN v.IsDisposed=1 THEN N'Да' ELSE N'Нет' END AS [Утилизирован]
FROM dbo.Owners o
JOIN dbo.OwnerTypes ot ON ot.OwnerTypeID=o.OwnerTypeID
LEFT JOIN dbo.Vehicles v ON v.CurrentOwnerID=o.OwnerID
LEFT JOIN dbo.VehicleBrands b ON b.BrandID=v.BrandID
LEFT JOIN dbo.VehicleModels m ON m.ModelID=v.ModelID
OUTER APPLY (
    SELECT STRING_AGG(p.PlateNumber + CASE WHEN p.RegionCode <> N'' THEN N' ' + p.RegionCode ELSE N'' END,
                      N', ') WITHIN GROUP (ORDER BY p.PlateNumber) AS Numbers
    FROM dbo.LicensePlates p
    WHERE p.VehicleID=v.VehicleID
) vehicle_plates
OUTER APPLY (
    SELECT STRING_AGG(p.PlateNumber + CASE WHEN p.RegionCode <> N'' THEN N' ' + p.RegionCode ELSE N'' END,
                      N', ') WITHIN GROUP (ORDER BY p.PlateNumber) AS Numbers
    FROM dbo.LicensePlates p
    WHERE p.OwnerID=o.OwnerID AND p.VehicleID IS NULL
) owner_plates
WHERE (@owner=0 OR o.OwnerID=@owner)
ORDER BY o.FullName, b.Name, m.Name, v.VIN",
            Db.P("@owner", ownerId));
    }

    private static DataTable Brands(DateTime from, DateTime to)
    {
        return Db.Query(@"
SELECT b.Name AS [Марка], m.Name AS [Модель],
       COUNT(a.ApplicationID) AS [Заявлений],
       SUM(CASE WHEN s.Code='APPROVED' THEN 1 ELSE 0 END) AS [Одобрено],
       SUM(CASE WHEN s.Code='REJECTED' THEN 1 ELSE 0 END) AS [Отказано],
       CAST(SUM(CASE WHEN s.Code='APPROVED' THEN 1 ELSE 0 END) * 100.0
            / NULLIF(COUNT(a.ApplicationID), 0) AS DECIMAL(5,1)) AS [Одобрено, %]
FROM dbo.VehicleBrands b
JOIN dbo.VehicleModels m ON m.BrandID=b.BrandID
LEFT JOIN dbo.Vehicles v ON v.ModelID=m.ModelID
LEFT JOIN dbo.Applications a ON a.VehicleID=v.VehicleID AND a.ApplicationDate BETWEEN @from AND @to
LEFT JOIN dbo.ApplicationStatuses s ON s.StatusID=a.StatusID
GROUP BY b.Name, m.Name
ORDER BY [Заявлений] DESC, b.Name, m.Name",
            Db.P("@from", from.Date), Db.P("@to", to.Date));
    }

    private static DataTable Documents(int ownerId, int variant)
    {
        return Db.Query(@"
SELECT dt.Name AS [Вид документа],
       CASE WHEN d.Series IS NULL OR d.Series = N'' THEN ISNULL(d.DocumentNumber, N'')
            ELSE d.Series + N' ' + ISNULL(d.DocumentNumber, N'') END AS [Номер],
       ISNULL(o.FullName, ISNULL(vo.FullName, N'—')) AS [Владелец],
       ISNULL(b.Name + N' ' + m.Name, N'—') AS [Автомобиль],
       ISNULL(plate.Numbers, N'—') AS [Госномер],
       d.IssuedDate AS [Выдан],
       d.ExpiryDate AS [Действителен до],
       CASE WHEN d.ExpiryDate IS NULL THEN N'Бессрочный'
            WHEN d.ExpiryDate < CAST(GETDATE() AS date) THEN N'Просрочен'
            WHEN d.ExpiryDate <= DATEADD(day, 30, CAST(GETDATE() AS date)) THEN N'Истекает'
            ELSE N'Действует' END AS [Состояние],
       CASE WHEN d.ExpiryDate IS NULL THEN NULL
            ELSE DATEDIFF(day, CAST(GETDATE() AS date), d.ExpiryDate) END AS [Дней осталось],
       ds.Name AS [Статус документа]
FROM dbo.Documents d
JOIN dbo.DocumentTypes dt ON dt.DocumentTypeID=d.DocumentTypeID
JOIN dbo.DocumentStatuses ds ON ds.DocumentStatusID=d.DocumentStatusID
LEFT JOIN dbo.Owners o ON o.OwnerID=d.OwnerID
LEFT JOIN dbo.Vehicles v ON v.VehicleID=d.VehicleID
LEFT JOIN dbo.Owners vo ON vo.OwnerID=v.CurrentOwnerID
LEFT JOIN dbo.VehicleBrands b ON b.BrandID=v.BrandID
LEFT JOIN dbo.VehicleModels m ON m.ModelID=v.ModelID
OUTER APPLY (
    SELECT STRING_AGG(p.PlateNumber + CASE WHEN p.RegionCode <> N'' THEN N' ' + p.RegionCode ELSE N'' END,
                      N', ') WITHIN GROUP (ORDER BY p.PlateNumber) AS Numbers
    FROM dbo.LicensePlates p
    WHERE p.VehicleID=d.VehicleID
) plate
WHERE (@owner=0 OR d.OwnerID=@owner OR v.CurrentOwnerID=@owner)
  AND (@variant=0
       OR (@variant=1 AND d.ExpiryDate >= CAST(GETDATE() AS date)
                        AND d.ExpiryDate <= DATEADD(day, 30, CAST(GETDATE() AS date)))
       OR (@variant=2 AND d.ExpiryDate < CAST(GETDATE() AS date)))
ORDER BY CASE WHEN d.ExpiryDate IS NULL THEN 3
              WHEN d.ExpiryDate < CAST(GETDATE() AS date) THEN 0
              WHEN d.ExpiryDate <= DATEADD(day, 30, CAST(GETDATE() AS date)) THEN 1
              ELSE 2 END,
         d.ExpiryDate, dt.Name",
            Db.P("@owner", ownerId), Db.P("@variant", variant));
    }

    private static DataTable Payments(DateTime from, DateTime to, int paymentStatusId)
    {
        return Db.Query(@"
SELECT a.ApplicationNumber AS [Номер], a.ApplicationDate AS [Дата],
       o.FullName AS [Владелец], pt.Name AS [Вид пошлины], ps.Name AS [Статус оплаты],
       p.Amount AS [Сумма], ISNULL(p.ReceiptNumber, N'') AS [Квитанция], p.PaidAt AS [Оплачено]
FROM dbo.Payments p
JOIN dbo.Applications a ON a.ApplicationID=p.ApplicationID
JOIN dbo.Owners o ON o.OwnerID=a.OwnerID
JOIN dbo.PaymentTypes pt ON pt.PaymentTypeID=p.PaymentTypeID
JOIN dbo.PaymentStatuses ps ON ps.PaymentStatusID=p.PaymentStatusID
WHERE a.ApplicationDate BETWEEN @from AND @to
  AND (@status=0 OR p.PaymentStatusID=@status)
ORDER BY a.ApplicationDate DESC, a.ApplicationNumber",
            Db.P("@from", from.Date), Db.P("@to", to.Date), Db.P("@status", paymentStatusId));
    }

    /// <summary>История владения: все периоды, при необходимости — за период и с отбором по владельцу или автомобилю.</summary>
    private static DataTable Ownership(ReportFilter f)
    {
        return Db.Query(@"
SELECT o.FullName AS [Владелец], ot.Name AS [Тип владельца],
       ISNULL(NULLIF(v.RegistrationNumber, N''), N'—') AS [Госномер],
       b.Name + N' ' + m.Name AS [Автомобиль], ISNULL(v.VIN, N'') AS [VIN],
       h.FromDate AS [Владеет с], h.ToDate AS [Владеет по],
       CASE WHEN h.ToDate IS NULL THEN N'Текущий' ELSE N'Прежний' END AS [Статус владения],
       ISNULL(h.Reason, N'') AS [Основание]
FROM dbo.VehicleOwnershipHistory h
JOIN dbo.Owners o ON o.OwnerID=h.OwnerID
JOIN dbo.OwnerTypes ot ON ot.OwnerTypeID=o.OwnerTypeID
JOIN dbo.Vehicles v ON v.VehicleID=h.VehicleID
JOIN dbo.VehicleBrands b ON b.BrandID=v.BrandID
JOIN dbo.VehicleModels m ON m.ModelID=v.ModelID
WHERE (@usePeriod=0
       OR (h.FromDate <= @to AND (h.ToDate IS NULL OR h.ToDate >= @from)))
  AND (@owner=0 OR h.OwnerID=@owner)
  AND (@vehicle=0 OR h.VehicleID=@vehicle)
ORDER BY CASE WHEN h.ToDate IS NULL THEN 0 ELSE 1 END, h.FromDate DESC, o.FullName",
            Db.P("@from", f.From.Date), Db.P("@to", f.To.Date),
            Db.P("@usePeriod", f.UsePeriod ? 1 : 0),
            Db.P("@owner", f.OwnerId), Db.P("@vehicle", f.VehicleId));
    }

    /// <summary>Востребованность регистрационных действий: количество и доля заявлений по каждому действию.</summary>
    private static DataTable Actions(DateTime from, DateTime to, int statusId)
    {
        return Db.Query(@"
SELECT act.Name AS [Действие],
       COUNT(a.ApplicationID) AS [Заявлений],
       CAST(COUNT(a.ApplicationID) * 100.0
            / NULLIF(SUM(COUNT(a.ApplicationID)) OVER (), 0) AS DECIMAL(5,1)) AS [Доля, %],
       SUM(CASE WHEN s.Code='APPROVED' THEN 1 ELSE 0 END) AS [Одобрено],
       SUM(CASE WHEN s.Code='REJECTED' THEN 1 ELSE 0 END) AS [Отказано],
       SUM(CASE WHEN s.Code IN ('IN_WORK','INSPECTION') THEN 1 ELSE 0 END) AS [В работе]
FROM dbo.RegistrationActionTypes act
LEFT JOIN dbo.Applications a
       ON a.ActionTypeID=act.ActionTypeID
      AND a.ApplicationDate BETWEEN @from AND @to
      AND (@status=0 OR a.StatusID=@status)
LEFT JOIN dbo.ApplicationStatuses s ON s.StatusID=a.StatusID
GROUP BY act.ActionTypeID, act.Name
HAVING COUNT(a.ApplicationID) > 0
ORDER BY [Заявлений] DESC, act.Name",
            Db.P("@from", from.Date), Db.P("@to", to.Date), Db.P("@status", statusId));
    }
}
