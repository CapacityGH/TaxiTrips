using TaxiTrips.Services;

namespace TaxiTrips
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("CSV file path (press Enter to use 'sample-cab-data.csv'): ");
                string? csvPath = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(csvPath))
                    csvPath = Path.Combine("..", "..", "..", "sample-cab-data.csv");

                Console.Write("Duplicates file path (press Enter to use 'duplicates.csv' in the same folder): ");
                string? duplicatesPath = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(duplicatesPath))
                    duplicatesPath = Path.Combine(Path.GetDirectoryName(csvPath) ?? ".", "duplicates.csv");

                // Read CSV and identify duplicates
                var csvService = new CsvService();
                csvService.ReadCsv(csvPath, duplicatesPath);

                Console.WriteLine($"Read {csvService.Trips.Count} unique records.");
                Console.WriteLine($"Saved {csvService.Duplicates.Count} duplicates to {duplicatesPath}.");

                // Insert unique trips into the database
                string connectionString = @"Server=.;Database=TaxiDB;Trusted_Connection=True;TrustServerCertificate=True;";
                var dbService = new DbService(connectionString);
                dbService.InsertTrips(csvService.Trips);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Сritical error: {ex.Message}");
                Console.WriteLine("Check paths and database connection");
            }
        }
    }
}
