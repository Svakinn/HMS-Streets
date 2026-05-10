using HmsData.Model;

namespace HmsData.Migrate;

/// <summary>
/// Orchestrates the data import process, providing a higher-level service for Program.cs.
/// Here is where you would add additional import steps for other tables.
/// </summary>
public static class ImportService
{
   /// <summary>
   /// Executes the full data import workflow within a transaction.
   /// </summary>
   /// <param name="uow">The Unit of Work providing access to repositories.</param>
   public static async Task ExecuteAsync(HmsDataUow uow)
   {
      Console.WriteLine("--- Starting Import ---");
      await uow.RunInTransactionAsync(async (ct) =>
      {
         Console.WriteLine("Importing core data...");
         // Manual check for IpInfo (programmer decides how to check existence)
         var fileName = "IpInfo.csv";
         var csvPath = ImportHelper<HmsContext.Feature>.GetCsvPath(fileName);
         if (File.Exists(csvPath))
         {
            var helper = new ImportHelper<HmsContext.Feature>(uow.Features, csvPath);
            var firstRow = await helper.ReadFirstRowAsync();
            // Since we import with identities, we can use the ID to check if import was already done.
            // Otherwise, some other unique condition would have been needed.
            if (firstRow != null && await uow.Features.RowByIdUnTrackedAsync(firstRow.Id) != null)
               Console.WriteLine($"IpInfo data already exists (found ID {firstRow.Id}). Skipping import.");
            else
               await ImportHelper<HmsContext.Feature>.ImportAsync(uow.Features, fileName, 1000, true);
         }
         else
            Console.WriteLine($"Warning: CSV file not found: {csvPath}. Skipping import for IpInfo.");
      });
      Console.WriteLine("--- Import Finished ---");
   }
}