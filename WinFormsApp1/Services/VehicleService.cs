using System.Data;
using GAI.Data;
using GAI.Models;
using Microsoft.Data.SqlClient;

namespace GAI.Services;

public static class VehicleService
{
    private const string BaseSelect = @"
SELECT v.VehicleID, v.VIN, v.BodyNumber, v.ChassisNumber, v.BrandID, v.ModelID, v.ColorID, v.CategoryID,
       v.VehicleTypeID, v.ManufactureYear, v.EngineNumber, v.RegistrationNumber, v.Mileage, v.CurrentOwnerID,
       v.IsDisposed, b.Name AS BrandName, m.Name AS ModelName, c.Name AS ColorName, cat.Code AS CategoryCode,
       t.Name AS TypeName, o.FullName AS OwnerName
FROM dbo.Vehicles v
JOIN dbo.VehicleBrands b ON b.BrandID=v.BrandID
JOIN dbo.VehicleModels m ON m.ModelID=v.ModelID
LEFT JOIN dbo.VehicleColors c ON c.ColorID=v.ColorID
LEFT JOIN dbo.VehicleCategories cat ON cat.CategoryID=v.CategoryID
LEFT JOIN dbo.VehicleTypes t ON t.VehicleTypeID=v.VehicleTypeID
LEFT JOIN dbo.Owners o ON o.OwnerID=v.CurrentOwnerID";

    public static DataTable Search(string text = "", int? brandId = null, int? ownerId = null)
    {
        return Db.Query(BaseSelect + @"
WHERE (@text = N'' OR v.VIN LIKE @like OR v.RegistrationNumber LIKE @like OR v.BodyNumber LIKE @like
       OR b.Name LIKE @like OR m.Name LIKE @like OR o.FullName LIKE @like)
  AND (@brand = 0 OR v.BrandID = @brand)
  AND (@owner = 0 OR v.CurrentOwnerID = @owner)
ORDER BY b.Name, m.Name, v.RegistrationNumber",
            Db.P("@text", text ?? ""), Db.P("@like", "%" + (text ?? "").Trim() + "%"),
            Db.P("@brand", brandId ?? 0), Db.P("@owner", ownerId ?? 0));
    }

    public static Vehicle Get(int id)
    {
        var t = Db.Query(BaseSelect + " WHERE v.VehicleID=@id", Db.P("@id", id));
        if (t.Rows.Count == 0) return null;
        var r = t.Rows[0];
        return new Vehicle
        {
            VehicleID = Convert.ToInt32(r["VehicleID"]),
            VIN = Convert.ToString(r["VIN"]),
            BodyNumber = Convert.ToString(r["BodyNumber"]),
            ChassisNumber = Convert.ToString(r["ChassisNumber"]),
            BrandID = Convert.ToInt32(r["BrandID"]),
            ModelID = Convert.ToInt32(r["ModelID"]),
            ColorID = Db.Int(r["ColorID"]),
            CategoryID = Db.Int(r["CategoryID"]),
            VehicleTypeID = Db.Int(r["VehicleTypeID"]),
            ManufactureYear = Db.Int(r["ManufactureYear"]),
            EngineNumber = Convert.ToString(r["EngineNumber"]),
            RegistrationNumber = Convert.ToString(r["RegistrationNumber"]),
            Mileage = Db.Int(r["Mileage"]),
            CurrentOwnerID = Db.Int(r["CurrentOwnerID"]),
            IsDisposed = Convert.ToBoolean(r["IsDisposed"]),
            BrandName = Convert.ToString(r["BrandName"]),
            ModelName = Convert.ToString(r["ModelName"]),
            OwnerName = Convert.ToString(r["OwnerName"])
        };
    }

    public static int Save(Vehicle v)
    {
        if (v.BrandID <= 0 || v.ModelID <= 0) throw new InvalidOperationException("Выберите марку и модель автомобиля.");
        if (string.IsNullOrWhiteSpace(v.VIN) && string.IsNullOrWhiteSpace(v.BodyNumber))
            throw new InvalidOperationException("Укажите VIN или номер кузова.");
        if (v.VIN?.Length > 17) throw new InvalidOperationException("VIN не может содержать больше 17 символов.");
        if (v.ManufactureYear is < 1900 or > 2100) throw new InvalidOperationException("Некорректный год выпуска.");

        if (!string.IsNullOrWhiteSpace(v.VIN))
        {
            var dup = Db.Scalar<int>("SELECT COUNT(*) FROM dbo.Vehicles WHERE VIN=@vin AND VehicleID<>@id",
                Db.P("@vin", v.VIN.Trim()), Db.P("@id", v.VehicleID));
            if (dup > 0) throw new InvalidOperationException("Автомобиль с таким VIN уже зарегистрирован в системе.");
        }
        if (!string.IsNullOrWhiteSpace(v.RegistrationNumber))
        {
            var dup = Db.Scalar<int>("SELECT COUNT(*) FROM dbo.Vehicles WHERE RegistrationNumber=@rn AND VehicleID<>@id",
                Db.P("@rn", v.RegistrationNumber.Trim()), Db.P("@id", v.VehicleID));
            if (dup > 0) throw new InvalidOperationException("Автомобиль с таким регистрационным номером уже существует.");
        }

        if (v.VehicleID == 0)
        {
            var id = 0;
            Db.ExecuteInTransaction((cn, tx) =>
            {
                using var cmd = new SqlCommand(@"
INSERT INTO dbo.Vehicles (VIN, BodyNumber, ChassisNumber, BrandID, ModelID, ColorID, CategoryID, VehicleTypeID,
       ManufactureYear, EngineNumber, RegistrationNumber, Mileage, CurrentOwnerID, IsDisposed, CreatedBy)
VALUES (@vin, @body, @chassis, @brand, @model, @color, @category, @type,
       @year, @engine, @reg, @mileage, @owner, @disposed, @creator);
SELECT CAST(SCOPE_IDENTITY() AS INT);", cn, tx);
                cmd.Parameters.AddRange(P(v));
                cmd.Parameters.AddWithValue("@creator", (object)Session.Current?.UserID ?? DBNull.Value);
                id = Convert.ToInt32(cmd.ExecuteScalar());

                if (v.CurrentOwnerID is int owner)
                    OwnershipService.SyncOwner(cn, tx, id, owner, DateTime.Today, "Первичная регистрация автомобиля");
            });
            AuditService.Log("VEHICLE_CREATED", "Vehicles", id, "Создан автомобиль " + v.VIN);
            return id;
        }

        var oldOwnerId = Db.Int(Db.Scalar("SELECT CurrentOwnerID FROM dbo.Vehicles WHERE VehicleID=@id",
            Db.P("@id", v.VehicleID)));

        Db.ExecuteInTransaction((cn, tx) =>
        {
            using var cmd = new SqlCommand(@"
UPDATE dbo.Vehicles SET VIN=@vin, BodyNumber=@body, ChassisNumber=@chassis, BrandID=@brand, ModelID=@model,
       ColorID=@color, CategoryID=@category, VehicleTypeID=@type, ManufactureYear=@year, EngineNumber=@engine,
       RegistrationNumber=@reg, Mileage=@mileage, CurrentOwnerID=@owner, IsDisposed=@disposed
WHERE VehicleID=@id", cn, tx);
            cmd.Parameters.AddRange(P(v, true));
            cmd.ExecuteNonQuery();

            // Смена владельца в карточке тоже попадает в историю владения.
            if ((oldOwnerId ?? 0) != (v.CurrentOwnerID ?? 0))
                OwnershipService.SyncOwner(cn, tx, v.VehicleID, v.CurrentOwnerID, DateTime.Today,
                    "Изменение владельца в карточке автомобиля");
        });
        AuditService.Log("VEHICLE_UPDATED", "Vehicles", v.VehicleID, "Изменён автомобиль " + v.VIN);
        return v.VehicleID;
    }

    public static void SetDisposed(int id, bool disposed)
    {
        Db.Execute("UPDATE dbo.Vehicles SET IsDisposed=@d WHERE VehicleID=@id", Db.P("@d", disposed), Db.P("@id", id));
        AuditService.Log(disposed ? "VEHICLE_DISPOSED" : "VEHICLE_RESTORED", "Vehicles", id,
            disposed ? "Автомобиль помечен как утилизированный" : "Автомобиль возвращён в учёт");
    }

    public static DataTable Applications(int vehicleId) => Db.Query(@"
SELECT a.ApplicationNumber, a.ApplicationDate, s.Name AS StatusName, act.Name AS ActionName,
       u.FullName AS OperatorName
FROM dbo.Applications a
JOIN dbo.ApplicationStatuses s ON s.StatusID=a.StatusID
JOIN dbo.RegistrationActionTypes act ON act.ActionTypeID=a.ActionTypeID
JOIN dbo.Users u ON u.UserID=a.OperatorID
WHERE a.VehicleID=@id ORDER BY a.ApplicationDate DESC", Db.P("@id", vehicleId));

    private static Microsoft.Data.SqlClient.SqlParameter[] P(Vehicle v, bool includeId = false)
    {
        var list = new List<Microsoft.Data.SqlClient.SqlParameter>
        {
            Db.P("@vin", Db.ValueOrNull(v.VIN)),
            Db.P("@body", Db.ValueOrNull(v.BodyNumber)),
            Db.P("@chassis", Db.ValueOrNull(v.ChassisNumber)),
            Db.P("@brand", v.BrandID),
            Db.P("@model", v.ModelID),
            Db.P("@color", (object)v.ColorID ?? DBNull.Value),
            Db.P("@category", (object)v.CategoryID ?? DBNull.Value),
            Db.P("@type", (object)v.VehicleTypeID ?? DBNull.Value),
            Db.P("@year", (object)v.ManufactureYear ?? DBNull.Value),
            Db.P("@engine", Db.ValueOrNull(v.EngineNumber)),
            Db.P("@reg", Db.ValueOrNull(v.RegistrationNumber)),
            Db.P("@mileage", (object)v.Mileage ?? DBNull.Value),
            Db.P("@owner", (object)v.CurrentOwnerID ?? DBNull.Value),
            Db.P("@disposed", v.IsDisposed)
        };
        if (includeId) list.Add(Db.P("@id", v.VehicleID));
        return list.ToArray();
    }
}
