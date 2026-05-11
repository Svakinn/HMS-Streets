using System.Globalization;
using System.Text;
using HmsData.Model;
using Microsoft.EntityFrameworkCore;

namespace HmsData.Migrate;

/// <summary>
/// Service for exporting database tables to CSV files.
/// </summary>
public static class ExportService
{
    /// <summary>
    /// Exports the IcelandStreet table to a CSV file.
    /// </summary>
    /// <param name="uow">The Unit of Work.</param>
    /// <param name="fileName">The name of the CSV file to create.</param>
    public static async Task ExportIcelandStreetsAsync(HmsDataUow uow, string fileName = "IcelandStreet.csv")
    {
        var csvPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "CSV", fileName);
        var csvDir = Path.GetDirectoryName(csvPath);
        if (csvDir != null && !Directory.Exists(csvDir))
        {
            Directory.CreateDirectory(csvDir);
        }

        Console.WriteLine($"Exporting IcelandStreets to {csvPath}...");

        var streets = await uow.GetDbContext().Set<HmsContext.IcelandStreet>().AsNoTracking().ToListAsync();
        
        using var writer = new StreamWriter(csvPath, false, Encoding.UTF8);
        
        // Header
        var properties = typeof(HmsContext.IcelandStreet).GetProperties()
            .Where(p => p.CanRead)
            .ToList();
        
        await writer.WriteLineAsync(string.Join(",", properties.Select(p => p.Name)));

        foreach (var street in streets)
        {
            var values = properties.Select(p => 
            {
                var val = p.GetValue(street);
                if (val == null) return "";
                var str = val is IFormattable formattable 
                    ? formattable.ToString(null, CultureInfo.InvariantCulture) 
                    : val.ToString() ?? "";
                
                if (str.Contains(',') || str.Contains('"') || str.Contains('\n') || str.Contains('\r'))
                {
                    return $"\"{str.Replace("\"", "\"\"")}\"";
                }
                return str;
            });
            await writer.WriteLineAsync(string.Join(",", values));
        }

        Console.WriteLine($"Export finished. {streets.Count.ToString()} records exported.");
    }
}
