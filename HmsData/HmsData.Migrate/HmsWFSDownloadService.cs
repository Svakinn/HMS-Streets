using System.Net.Http.Json;
using HmsData.Model;
using Microsoft.EntityFrameworkCore;

namespace HmsData.Migrate;

//FOR CSV download use this link: https://hmsstgsftpprodweu001.blob.core.windows.net/fasteignaskra/Stadfangaskra.csv

public static class HmsWFSDownloadService
{
    private const string BaseUrl = "https://gis.fasteignaskra.is/geoserver/wfs?service=WFS&version=2.0.0&request=GetFeature&typeNames=public:Stadfangaskra&outputFormat=application/json&sortBy=HNITNUM";
    private const int BulkSize = 5000;

    public static async Task DownloadAsync(HmsDataUow uow)
    {
        Console.WriteLine("--- Starting HMS WFS Data Download ---");

        // Check if table is empty
        var anyExist = await uow.Features.CountAsync() > 0;
        if (anyExist)
        {
            Console.WriteLine("Table hms.Feature is not empty. Skipping import.");
            return;
        }

        using var client = new HttpClient();
        client.Timeout = TimeSpan.FromMinutes(3);

        int startIndex = 0;
        int totalToImport = -1;
        int importedCount = 0;

        while (totalToImport == -1 || startIndex < totalToImport)
        {
            string url = $"{BaseUrl}&count={BulkSize}&startIndex={startIndex}";
            Console.WriteLine($"Fetching records {startIndex} to {startIndex + BulkSize}...");

            HmsFeatureResponse? response;
            try
            {
                response = await client.GetFromJsonAsync<HmsFeatureResponse>(url);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching data from HMS: {ex.Message}");
                break;
            }

            if (response == null || response.Features == null || response.Features.Count == 0)
            {
                Console.WriteLine("No more records found or empty response.");
                break;
            }

            if (totalToImport == -1)
            {
                totalToImport = response.NumberMatched;
                Console.WriteLine($"Total records to matched: {totalToImport}");
            }

            var featuresToInsert = response.Features.Select(f => new HmsContext.Feature
            {
                ExternalId = f.Properties?.HnitNum ?? 0,
                PostCode = f.Properties?.PostNr.ToString() ?? string.Empty,
                Street = f.Properties?.HeitiNf ?? string.Empty,
                StreetNo = f.Properties?.HusNr ?? 0,
                StreetMark = f.Properties?.Husmerking ?? string.Empty,
                GeoLat = f.Properties?.NHnitWgs84 ?? 0,
                GeoLong = f.Properties?.EHnitWgs84 ?? 0,
                SvfNo = f.Properties?.SvfNr ?? string.Empty,
                LandNo = f.Properties?.LandNr?.ToString() ?? string.Empty,
                HomeNo = f.Properties?.HeiNum?.ToString() ?? string.Empty
            }).ToList();

            if (featuresToInsert.Count > 0)
            {
                // BulkInsertAsync without identities as requested
                await uow.Features.BulkInsertAsync(featuresToInsert, false);
                importedCount += featuresToInsert.Count;
                
                double percentage = totalToImport > 0 ? (double)importedCount / totalToImport * 100 : 0;
                Console.WriteLine($"Imported {importedCount} / {totalToImport} records ({percentage:F2}%).");
            }

            startIndex += response.Features.Count;
            
            // If we got fewer records than requested, we might be at the end
            if (response.Features.Count < BulkSize)
            {
                break;
            }
        }

        Console.WriteLine($"--- HMS Data Download Finished. Total imported: {importedCount} ---");
    }
}
