using System.Data;
using Microsoft.Data.SqlClient;
using TaxiTrips.Models;

namespace TaxiTrips.Services
{
    public class DbService(string connectionString)
    {
        private readonly string _connectionString = connectionString;

        public void InsertTrips(List<Trip> trips)
        {
            DataTable table = new DataTable();
            table.Columns.Add("PickupDateTime", typeof(DateTime));
            table.Columns.Add("DropoffDateTime", typeof(DateTime));
            table.Columns.Add("PassengerCount", typeof(int));
            table.Columns.Add("TripDistance", typeof(decimal));
            table.Columns.Add("StoreAndFwdFlag", typeof(string));
            table.Columns.Add("PULocationID", typeof(int));
            table.Columns.Add("DOLocationID", typeof(int));
            table.Columns.Add("FareAmount", typeof(decimal));
            table.Columns.Add("TipAmount", typeof(decimal));

            var estZone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");

            // Convert pickup and dropoff times to UTC before inserting into the database
            foreach (var trip in trips)
            {
                var pickupUtc = TimeZoneInfo.ConvertTimeToUtc(trip.PickupDateTime, estZone);
                var dropoffUtc = TimeZoneInfo.ConvertTimeToUtc(trip.DropoffDateTime, estZone);

                var row = table.NewRow();
                row["PickupDateTime"] = pickupUtc;
                row["DropoffDateTime"] = dropoffUtc;
                row["PassengerCount"] = trip.PassengerCount;
                row["TripDistance"] = trip.TripDistance;
                row["StoreAndFwdFlag"] = trip.StoreAndFwdFlag;
                row["PULocationID"] = trip.PULocationID;
                row["DOLocationID"] = trip.DOLocationID;
                row["FareAmount"] = trip.FareAmount;
                row["TipAmount"] = trip.TipAmount;

                table.Rows.Add(row);
            }

            // SqlBulkCopy to efficiently insert the data into the database
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            using var bulk = new SqlBulkCopy(conn)
            {
                DestinationTableName = "Trips"
            };

            bulk.ColumnMappings.Add("PickupDateTime", "PickupDateTime");
            bulk.ColumnMappings.Add("DropoffDateTime", "DropoffDateTime");
            bulk.ColumnMappings.Add("PassengerCount", "PassengerCount");
            bulk.ColumnMappings.Add("TripDistance", "TripDistance");
            bulk.ColumnMappings.Add("StoreAndFwdFlag", "StoreAndFwd");
            bulk.ColumnMappings.Add("PULocationID", "PULocationID");
            bulk.ColumnMappings.Add("DOLocationID", "DOLocationID");
            bulk.ColumnMappings.Add("FareAmount", "FareAmount");
            bulk.ColumnMappings.Add("TipAmount", "TipAmount");

            bulk.WriteToServer(table);

            Console.WriteLine($"Inserted {trips.Count} records into the database.");
        }
    }
}
