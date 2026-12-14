using System.Data;
using System.Text.RegularExpressions;
using GAI.Data;
using GAI.Models;

namespace GAI.Services;

/// <summary>Реестр государственных регистрационных знаков (российский формат).</summary>
public static class PlateService
{
    /// <summary>Допустимые буквы на регистрационных знаках РФ.</summary>
    public const string AllowedLetters = "АВЕКМНОРСТУХ";

    private static readonly Regex StandardMask = new(@"^[АВЕКМНОРСТУХ]\d{3}[АВЕКМНОРСТУХ]{2}$", RegexOptions.Compiled);
    private static readonly Regex MotorcycleMask = new(@"^\d{4}[АВЕКМНОРСТУХ]{2}$", RegexOptions.Compiled);
    private static readonly Regex RegionMask = new(@"^\d{2,3}$", RegexOptions.Compiled);

    private const string BaseSelect = @"
SELECT p.PlateID, p.PlateNumber, p.RegionCode,
       pt.Name AS PlateTypeName, ps.Name AS PlateStatusName,
       o.FullName AS OwnerName,
       COALESCE(NULLIF(v.RegistrationNumber, N''), NULLIF(v.VIN, N''), N'') AS VehicleRegNumber,
       CASE WHEN v.VehicleID IS NULL THEN N''
            ELSE COALESCE(NULLIF(v.RegistrationNumber, N''), NULLIF(v.VIN, N''), N'без номера')
                 + N' — ' + b.Name + N' ' + m.Name END AS VehicleDisplay,
       p.IssueDate, p.ExpiryDate, p.IssuedBy, p.Notes,
       p.PlateTypeID, p.PlateStatusID, p.OwnerID, p.VehicleID
FROM dbo.LicensePlates p
JOIN dbo.PlateTypes pt ON pt.PlateTypeID = p.PlateTypeID
JOIN dbo.PlateStatuses ps ON ps.PlateStatusID = p.PlateStatusID
LEFT JOIN dbo.Owners o ON o.OwnerID = p.OwnerID
LEFT JOIN dbo.Vehicles v ON v.VehicleID = p.VehicleID
LEFT JOIN dbo.VehicleBrands b ON b.BrandID = v.BrandID
LEFT JOIN dbo.VehicleModels m ON m.ModelID = v.ModelID";

    public static DataTable Search(string text = "", int statusId = 0, int typeId = 0)
    {
        return Db.Query(BaseSelect + @"
WHERE (@text = N'' OR p.PlateNumber LIKE @like OR p.RegionCode LIKE @like
       OR o.FullName LIKE @like OR v.RegistrationNumber LIKE @like OR v.VIN LIKE @like
       OR b.Name LIKE @like OR m.Name LIKE @like OR p.IssuedBy LIKE @like OR p.Notes LIKE @like)
  AND (@status = 0 OR p.PlateStatusID = @status)
  AND (@type = 0 OR p.PlateTypeID = @type)
ORDER BY p.PlateNumber",
            Db.P("@text", text ?? ""), Db.P("@like", "%" + (text ?? "").Trim() + "%"),
            Db.P("@status", statusId), Db.P("@type", typeId));
    }

    public static DataTable ForOwner(int ownerId) =>
        Db.Query(BaseSelect + " WHERE p.OwnerID=@id ORDER BY p.PlateNumber", Db.P("@id", ownerId));

    public static DataTable ForVehicle(int vehicleId) =>
        Db.Query(BaseSelect + " WHERE p.VehicleID=@id ORDER BY p.PlateNumber", Db.P("@id", vehicleId));

    public static LicensePlate Get(int id)
    {
        var t = Db.Query(BaseSelect + " WHERE p.PlateID=@id", Db.P("@id", id));
        if (t.Rows.Count == 0) return null;
        var r = t.Rows[0];
        return new LicensePlate
        {
            PlateID = Convert.ToInt32(r["PlateID"]),
            PlateNumber = Convert.ToString(r["PlateNumber"]),
            RegionCode = Convert.ToString(r["RegionCode"]),
            PlateTypeID = Convert.ToInt32(r["PlateTypeID"]),
            PlateStatusID = Convert.ToInt32(r["PlateStatusID"]),
            OwnerID = Db.Int(r["OwnerID"]),
            VehicleID = Db.Int(r["VehicleID"]),
            IssueDate = Db.Date(r["IssueDate"]),
            ExpiryDate = Db.Date(r["ExpiryDate"]),
            IssuedBy = Convert.ToString(r["IssuedBy"]),
            Notes = Convert.ToString(r["Notes"]),
            PlateTypeName = Convert.ToString(r["PlateTypeName"]),
            PlateStatusName = Convert.ToString(r["PlateStatusName"]),
            OwnerName = Convert.ToString(r["OwnerName"]),
            VehicleDisplay = Convert.ToString(r["VehicleDisplay"])
        };
    }

    public static int Save(LicensePlate p)
    {
        Normalize(p);
        if (string.IsNullOrWhiteSpace(p.PlateNumber))
            throw new InvalidOperationException("Укажите государственный регистрационный номер.");
        if (!StandardMask.IsMatch(p.PlateNumber) && !MotorcycleMask.IsMatch(p.PlateNumber))
            throw new InvalidOperationException(
                "Номер должен быть в формате РФ: А123ВС (буква, 3 цифры, 2 буквы). " +
                "Допустимые буквы: " + AllowedLetters + ".");
        if (!RegionMask.IsMatch(p.RegionCode))
            throw new InvalidOperationException("Укажите код региона РФ: две или три цифры, например 77 или 177.");
        if (p.PlateTypeID <= 0)
            throw new InvalidOperationException("Выберите тип номерного знака.");
        if (p.PlateStatusID <= 0)
            throw new InvalidOperationException("Выберите статус номерного знака.");
        if (p.OwnerID is null && p.VehicleID is not null)
        {
            var owner = Db.Scalar("SELECT CurrentOwnerID FROM dbo.Vehicles WHERE VehicleID=@id",
                Db.P("@id", p.VehicleID.Value));
            if (owner is not null and not DBNull) p.OwnerID = Convert.ToInt32(owner);
        }

        if (p.OwnerID is null)
            throw new InvalidOperationException("Закрепите номер за владельцем (человеком или организацией).");

        if (NumberExists(p.PlateNumber, p.RegionCode, p.PlateID))
            throw new InvalidOperationException("Номер " + Display(p.PlateNumber, p.RegionCode) + " уже есть в реестре.");

        if (p.PlateID == 0)
        {
            var id = Db.Scalar<int>(@"
INSERT INTO dbo.LicensePlates (PlateNumber, RegionCode, PlateTypeID, PlateStatusID, OwnerID, VehicleID,
       IssueDate, ExpiryDate, IssuedBy, Notes, CreatedBy)
VALUES (@number, @region, @type, @status, @owner, @vehicle, @issue, @expiry, @issuedBy, @notes, @creator);
SELECT CAST(SCOPE_IDENTITY() AS INT);",
                Params(p).Append(Db.P("@creator", Session.Current?.UserID)).ToArray());
            AuditService.Log("PLATE_CREATED", "LicensePlates", id, "Создан номер " + p.PlateNumber);
            return id;
        }

        Db.Execute(@"
UPDATE dbo.LicensePlates SET PlateNumber=@number, RegionCode=@region, PlateTypeID=@type,
       PlateStatusID=@status, OwnerID=@owner, VehicleID=@vehicle, IssueDate=@issue,
       ExpiryDate=@expiry, IssuedBy=@issuedBy, Notes=@notes
WHERE PlateID=@id", Params(p, true));
        AuditService.Log("PLATE_UPDATED", "LicensePlates", p.PlateID, "Изменён номер " + p.PlateNumber);
        return p.PlateID;
    }

    public static void SetStatus(int id, int statusId)
    {
        Db.Execute("UPDATE dbo.LicensePlates SET PlateStatusID=@status WHERE PlateID=@id",
            Db.P("@status", statusId), Db.P("@id", id));
        AuditService.Log("PLATE_STATUS_CHANGED", "LicensePlates", id, "Изменён статус номерного знака");
    }

    public static void Delete(int id)
    {
        Db.Execute("DELETE FROM dbo.LicensePlates WHERE PlateID=@id", Db.P("@id", id));
        AuditService.Log("PLATE_DELETED", "LicensePlates", id, "Удалён номерной знак");
    }

    public static bool NumberExists(string number, string regionCode, int excludeId = 0)
    {
        var count = Db.Scalar<int>(
            "SELECT COUNT(*) FROM dbo.LicensePlates WHERE PlateNumber=@number AND RegionCode=@region AND PlateID<>@id",
            Db.P("@number", NormalizeNumber(number)),
            Db.P("@region", NormalizeRegion(regionCode)),
            Db.P("@id", excludeId));
        return count > 0;
    }

    public static string GenerateUniqueNumber(string regionCode, int excludeId = 0)
    {
        const string digits = "0123456789";
        var rng = Random.Shared;
        var region = NormalizeRegion(regionCode);
        if (!RegionMask.IsMatch(region)) region = "77";

        for (var attempt = 0; attempt < 500; attempt++)
        {
            // Буква + 3 цифры + 2 буквы, например А123ВС.
            var first = AllowedLetters[rng.Next(AllowedLetters.Length)];
            var tail = new string(Shuffle(AllowedLetters, rng).Where(c => c != first).Take(2).ToArray());
            var number = first.ToString()
                         + digits[rng.Next(1, 10)]
                         + digits[rng.Next(10)]
                         + digits[rng.Next(10)]
                         + tail;

            if (!NumberExists(number, region, excludeId))
                return number;
        }

        throw new InvalidOperationException("Не удалось подобрать уникальный номер. Укажите номер вручную.");
    }

    /// <summary>Приводит номер и регион к единому виду (буквы — кириллица, без пробелов и дефисов).</summary>
    public static void Normalize(LicensePlate p)
    {
        p.PlateNumber = NormalizeNumber(p.PlateNumber);
        p.RegionCode = NormalizeRegion(p.RegionCode);

        // Если регион ввели вместе с номером («А123ВС 77»), отделяем его.
        if (p.RegionCode == "" && p.PlateNumber.Length > 2)
        {
            var match = Regex.Match(p.PlateNumber, @"^(.*[А-Я])(\d{2,3})$");
            if (match.Success)
            {
                p.PlateNumber = match.Groups[1].Value;
                p.RegionCode = match.Groups[2].Value;
            }
        }
    }

    public static string NormalizeNumber(string value)
    {
        var text = (value ?? "").ToUpperInvariant();
        text = text.Replace(" ", "").Replace("-", "").Replace("·", "");
        var sb = new System.Text.StringBuilder(text.Length);
        foreach (var ch in text)
            sb.Append(ToCyrillic(ch));
        return sb.ToString();
    }

    public static string NormalizeRegion(string value)
    {
        var text = new string((value ?? "").Where(char.IsDigit).ToArray());
        return text;
    }

    /// <summary>Отображение номера вместе с регионом: «А123ВС 77».</summary>
    public static string Display(string number, string region)
    {
        var n = (number ?? "").Trim().ToUpperInvariant();
        var r = (region ?? "").Trim().ToUpperInvariant();
        return string.IsNullOrEmpty(r) ? n : n + " " + r;
    }

    private static char ToCyrillic(char ch) => ch switch
    {
        'A' => 'А', 'B' => 'В', 'E' => 'Е', 'K' => 'К', 'M' => 'М',
        'H' => 'Н', 'O' => 'О', 'P' => 'Р', 'C' => 'С', 'T' => 'Т',
        'Y' => 'У', 'X' => 'Х',
        _ => ch
    };

    private static string Shuffle(string source, Random rng)
    {
        var chars = source.ToCharArray();
        for (var i = chars.Length - 1; i > 0; i--)
        {
            var j = rng.Next(i + 1);
            (chars[i], chars[j]) = (chars[j], chars[i]);
        }
        return new string(chars);
    }

    private static Microsoft.Data.SqlClient.SqlParameter[] Params(LicensePlate p, bool includeId = false)
    {
        var list = new List<Microsoft.Data.SqlClient.SqlParameter>
        {
            Db.P("@number", p.PlateNumber),
            Db.P("@region", p.RegionCode),
            Db.P("@type", p.PlateTypeID),
            Db.P("@status", p.PlateStatusID),
            Db.P("@owner", (object)p.OwnerID ?? DBNull.Value),
            Db.P("@vehicle", (object)p.VehicleID ?? DBNull.Value),
            Db.P("@issue", (object)p.IssueDate ?? DBNull.Value),
            Db.P("@expiry", (object)p.ExpiryDate ?? DBNull.Value),
            Db.P("@issuedBy", Db.ValueOrNull(p.IssuedBy)),
            Db.P("@notes", Db.ValueOrNull(p.Notes))
        };
        if (includeId) list.Add(Db.P("@id", p.PlateID));
        return list.ToArray();
    }
}
