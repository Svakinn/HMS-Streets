using System.Globalization;
using HmsData.Model;
using Microsoft.EntityFrameworkCore;

namespace HmsData.Migrate;

public static class HmsCsvDownloadService
{
    private const string CsvUrl = "https://hmsstgsftpprodweu001.blob.core.windows.net/fasteignaskra/Stadfangaskra.csv";
    private const string FileName = "Stadfangaskra.csv";
    private const int BulkSize = 5000;

    public static async Task DownloadAsync(HmsDataUow uow)
    {
        Console.WriteLine("--- Starting HMS CSV Data Import ---");

        // Check if table is empty
        var anyExist = await uow.Features.CountAsync() > 0;
        if (anyExist)
        {
            Console.WriteLine("Table hms.Feature is not empty. Skipping import.");
            return;
        }

        var csvPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "CSV", FileName);
        var csvDir = Path.GetDirectoryName(csvPath);
        if (csvDir != null && !Directory.Exists(csvDir))
        {
            Directory.CreateDirectory(csvDir);
        }
        bool downloadNeeded = true;
        if (File.Exists(csvPath))
        {
            var fileInfo = new FileInfo(csvPath);
            if (fileInfo.LastWriteTime > DateTime.Now.AddDays(-30))
            {
                downloadNeeded = false;
                Console.WriteLine($"Existing CSV file is { (DateTime.Now - fileInfo.LastWriteTime).Days } days old. Using existing file.");
            }
        }
        if (downloadNeeded)
        {
            Console.WriteLine("Fetching new file...");
            var tempPath = csvPath + ".tmp";
            try
            {
                using var client = new HttpClient();
                client.Timeout = TimeSpan.FromMinutes(10); // CSV can be large
                using var response = await client.GetAsync(CsvUrl);
                response.EnsureSuccessStatusCode();
                await using var fs = new FileStream(tempPath, FileMode.Create);
                await response.Content.CopyToAsync(fs);
                fs.Close();
                if (File.Exists(csvPath)) File.Delete(csvPath);
                File.Move(tempPath, csvPath);
                Console.WriteLine("Download successful.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Warning: Failed to download new CSV: {ex.Message}");
                if (File.Exists(tempPath)) File.Delete(tempPath);
                
                if (!File.Exists(csvPath))
                {
                    Console.WriteLine("No existing CSV file found. Cannot proceed.");
                    return;
                }
                Console.WriteLine("Continuing with existing CSV file.");
            }
        }
        await ImportCsvAsync(uow, csvPath);
    }

    private static async Task ImportCsvAsync(HmsDataUow uow, string csvPath)
    {
        Console.WriteLine($"Importing data from {csvPath}...");
        
        using var reader = new StreamReader(csvPath, System.Text.Encoding.UTF8);
        var headerLine = await reader.ReadLineAsync();
        if (string.IsNullOrWhiteSpace(headerLine))
        {
            Console.WriteLine("CSV file is empty.");
            return;
        }
        var headers = headerLine.Split(',').Select(h => h.Trim().ToUpperInvariant()).ToList();
        int idxHnitNum = headers.IndexOf("HNITNUM");
        int idxSvfNr = headers.IndexOf("SVFNR");
        int idxPostNr = headers.IndexOf("POSTNR");
        int idxHeitiNf = headers.IndexOf("HEITI_NF");
        int idxHusNr = headers.IndexOf("HUSNR");
        int idxHusmerking = headers.IndexOf("HUSMERKING");
        int idxNLat = headers.IndexOf("N_HNIT_WGS84");
        int idxELong = headers.IndexOf("E_HNIT_WGS84");
        int idxLandNr = headers.IndexOf("LANDNR");
        int idxHeiNum = headers.IndexOf("HEINUM");
        var featuresBatch = new List<HmsContext.Feature>();
        int totalImported = 0;
        // We don't have total count easily without reading whole file, 
        // but we can guess from file size or just show rows.
        var fileInfo = new FileInfo(csvPath);
        long fileSize = fileInfo.Length;
        long bytesRead = headerLine.Length + 2; // + CRLF
        while (await reader.ReadLineAsync() is { } line)
        {
            bytesRead += line.Length + 2;
            if (string.IsNullOrWhiteSpace(line)) continue;
            var values = ParseCsvLine(line);
            if (values.Length < headers.Count) continue;
            try
            {
                var feature = new HmsContext.Feature
                {
                    ExternalId = long.TryParse(GetValue(values, idxHnitNum), out var h) ? h : 0,
                    SvfNo = GetValue(values, idxSvfNr) ?? "",
                    PostCode = GetValue(values, idxPostNr) ?? "",
                    Street = GetValue(values, idxHeitiNf) ?? "",
                    StreetNo = int.TryParse(GetValue(values, idxHusNr), out var hn) ? hn : 0,
                    StreetMark = GetValue(values, idxHusmerking) ?? "",
                    GeoLat = decimal.TryParse(GetValue(values, idxNLat), NumberStyles.Any, CultureInfo.InvariantCulture, out var lat) ? lat : 0,
                    GeoLong = decimal.TryParse(GetValue(values, idxELong), NumberStyles.Any, CultureInfo.InvariantCulture, out var lon) ? lon : 0,
                    LandNo = GetValue(values, idxLandNr) ?? "",
                    HomeNo = GetValue(values, idxHeiNum) ?? ""
                };
                featuresBatch.Add(feature);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error parsing line: {ex.Message}");
                continue;
            }
            if (featuresBatch.Count >= BulkSize)
            {
                await uow.Features.BulkInsertAsync(featuresBatch, false);
                totalImported += featuresBatch.Count;
                double progress = (double)bytesRead / fileSize * 100;
                Console.WriteLine($"Imported {totalImported} records... ({progress:F1}%)");
                featuresBatch.Clear();
            }
        }
        if (featuresBatch.Count > 0)
        {
            await uow.Features.BulkInsertAsync(featuresBatch, false);
            totalImported += featuresBatch.Count;
        }
        Console.WriteLine($"--- HMS CSV Data Import Finished. Total imported: {totalImported} ---");
    }

    private static string? GetValue(string[] values, int index)
    {
        if (index < 0 || index >= values.Length) return null;
        var val = values[index];
        return string.IsNullOrWhiteSpace(val) ? null : val;
    }

    private static string[] ParseCsvLine(string line)
    {
        var result = new List<string>();
        var current = new System.Text.StringBuilder();
        bool inQuotes = false;
        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (c == '\"')
            {
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '\"')
                {
                    current.Append('\"');
                    i++;
                }
                else
                {
                    inQuotes = !inQuotes;
                }
            }
            else if (c == ',' && !inQuotes)
            {
                result.Add(current.ToString().Trim());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }
        result.Add(current.ToString().Trim());
        return result.ToArray();
    }
}
