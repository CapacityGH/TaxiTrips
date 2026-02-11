using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using TaxiTrips.Models;

namespace TaxiTrips.Services
{
    public class CsvService
    {
        public List<Trip> Trips { get; private set; } = [];
        public List<Trip> Duplicates { get; private set; } = [];

        public void ReadCsv(string filePath, string duplicatesFile)
        {
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                BadDataFound = null,
                MissingFieldFound = null,
                IgnoreBlankLines = true,
                TrimOptions = TrimOptions.Trim
            };

            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, config);
            csv.Read();
            csv.ReadHeader();

            while (csv.Read())
            {
                try
                {
                    // Checking for required fields
                    var pickupStr = csv.GetField("tpep_pickup_datetime");
                    var dropoffStr = csv.GetField("tpep_dropoff_datetime");
                    var passengerStr = csv.GetField("passenger_count");


                    // Skipping rows with missing required fields
                    var missingFields = string.IsNullOrWhiteSpace(pickupStr) ||
                                        string.IsNullOrWhiteSpace(dropoffStr) ||
                                        string.IsNullOrWhiteSpace(passengerStr);
                    if (missingFields) 
                        continue;

                    // Trip object
                    var trip = new Trip
                    {
                        PickupDateTime = ParseDate(pickupStr),
                        DropoffDateTime = ParseDate(dropoffStr),
                        PassengerCount = int.Parse(passengerStr),
                        TripDistance = decimal.Parse(csv.GetField("trip_distance")),
                        StoreAndFwdFlag = csv.GetField("store_and_fwd_flag").Trim().ToUpper() == "Y" ? "Yes" : "No",
                        PULocationID = int.Parse(csv.GetField("PULocationID")),
                        DOLocationID = int.Parse(csv.GetField("DOLocationID")),
                        FareAmount = decimal.Parse(csv.GetField("fare_amount")),
                        TipAmount = decimal.Parse(csv.GetField("tip_amount"))
                    };

                    // Check for duplicates
                    var isDuplicate = Trips.Any(t => t.PickupDateTime == trip.PickupDateTime &&
                                       t.DropoffDateTime == trip.DropoffDateTime &&
                                       t.PassengerCount == trip.PassengerCount);
                    if (isDuplicate)
                        Duplicates.Add(trip);
                    else
                        Trips.Add(trip);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }

            // Write duplicates to a separate CSV file
            using var writer = new StreamWriter(duplicatesFile);
            using var csvWriter = new CsvWriter(writer, CultureInfo.InvariantCulture);
            csvWriter.WriteRecords(Duplicates);
        }

        private DateTime ParseDate(string input)
        {
            string[] formats = {
                "MM/dd/yyyy HH:mm",
                "MM/dd/yyyy h:mm tt",
                "MM/dd/yyyy hh:mm:ss tt",
                "M/d/yyyy H:mm",
                "M/d/yyyy h:mm tt",
                "M/d/yyyy hh:mm:ss tt"
            };

            if (DateTime.TryParseExact(input, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
                return result;
            else
                throw new Exception($"Unable to recognize the date: {input}");
        }
    }
}
