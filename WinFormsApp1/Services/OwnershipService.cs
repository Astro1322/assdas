using System.Data;
using GAI.Data;
using Microsoft.Data.SqlClient;

namespace GAI.Services;

/// <summary>История владения автомобилями: у владельца может быть несколько машин, у машины — несколько владельцев.</summary>
public static class OwnershipService
{
    /// <summary>Все автомобили владельца за всё время: текущие и прежние.</summary>
    public static DataTable OwnerVehicles(int ownerId) => Db.Query(@"
SELECT h.OwnershipID, h.VehicleID, v.RegistrationNumber, b.Name AS BrandName, m.Name AS ModelName,
       v.VIN, v.ManufactureYear,
       h.FromDate AS OwnershipFrom, h.ToDate AS OwnershipTo, h.Reason AS OwnershipReason,
       CASE WHEN h.ToDate IS NULL THEN N'Да' ELSE N'Нет' END AS OwnershipCurrent
FROM dbo.VehicleOwnershipHistory h
JOIN dbo.Vehicles v ON v.VehicleID=h.VehicleID
JOIN dbo.VehicleBrands b ON b.BrandID=v.BrandID
JOIN dbo.VehicleModels m ON m.ModelID=v.ModelID
WHERE h.OwnerID=@owner
ORDER BY CASE WHEN h.ToDate IS NULL THEN 0 ELSE 1 END, h.FromDate DESC, b.Name, m.Name, v.RegistrationNumber",
        Db.P("@owner", ownerId));

    /// <summary>Все владельцы автомобиля за всё время: текущий и прежние.</summary>
    public static DataTable VehicleOwners(int vehicleId) => Db.Query(@"
SELECT h.OwnershipID, h.OwnerID, o.FullName AS OwnerName, ot.Name AS OwnerTypeName,
       h.FromDate AS OwnershipFrom, h.ToDate AS OwnershipTo, h.Reason AS OwnershipReason,
       CASE WHEN h.ToDate IS NULL THEN N'Да' ELSE N'Нет' END AS OwnershipCurrent
FROM dbo.VehicleOwnershipHistory h
JOIN dbo.Owners o ON o.OwnerID=h.OwnerID
JOIN dbo.OwnerTypes ot ON ot.OwnerTypeID=o.OwnerTypeID
WHERE h.VehicleID=@vehicle
ORDER BY CASE WHEN h.ToDate IS NULL THEN 0 ELSE 1 END, h.FromDate DESC, o.FullName",
        Db.P("@vehicle", vehicleId));

    /// <summary>Закрывает прежний период владения и открывает новый (внешняя транзакция).</summary>
    public static void SyncOwner(int vehicleId, int? ownerId, string reason)
    {
        Db.ExecuteInTransaction((cn, tx) => SyncOwner(cn, tx, vehicleId, ownerId, DateTime.Today, reason));
    }

    /// <summary>Синхронизирует открытый период владения в уже начатой транзакции.</summary>
    public static void SyncOwner(SqlConnection cn, SqlTransaction tx, int vehicleId, int? ownerId,
        DateTime date, string reason)
    {
        var day = date.Date;

        // Прежние открытые периоды закрываются датой изменения.
        using (var close = new SqlCommand(@"
UPDATE dbo.VehicleOwnershipHistory
SET ToDate=@date
WHERE VehicleID=@vehicle AND ToDate IS NULL
  AND (@owner IS NULL OR OwnerID<>@owner)", cn, tx))
        {
            close.Parameters.AddWithValue("@date", day);
            close.Parameters.AddWithValue("@vehicle", vehicleId);
            close.Parameters.AddWithValue("@owner", (object)ownerId ?? DBNull.Value);
            close.ExecuteNonQuery();
        }

        if (ownerId is not int owner) return;

        using var insert = new SqlCommand(@"
INSERT INTO dbo.VehicleOwnershipHistory (VehicleID, OwnerID, FromDate, ToDate, Reason)
SELECT @vehicle, @owner, @date, NULL, @reason
WHERE NOT EXISTS (SELECT 1 FROM dbo.VehicleOwnershipHistory
                  WHERE VehicleID=@vehicle AND OwnerID=@owner AND ToDate IS NULL)", cn, tx);
        insert.Parameters.AddWithValue("@vehicle", vehicleId);
        insert.Parameters.AddWithValue("@owner", owner);
        insert.Parameters.AddWithValue("@date", day);
        insert.Parameters.AddWithValue("@reason", Db.ValueOrNull(reason));
        insert.ExecuteNonQuery();
    }
}
