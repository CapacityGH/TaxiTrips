# Taxi Trips ETL Project
Efficient CLI tool for processing and migrating taxi trip data from CSV to SQL Server.

---

## Key Features
- **High Performance:** Uses `SqlBulkCopy` for rapid data insertion.
- **Data Integrity:** 
  - Removes duplicates based on pickup/dropoff times and passenger count.
  - Saves rejected duplicate records to `duplicates.csv` for audit.
- **Data Transformation:**
  - Converts timezones from EST to UTC.
  - Normalizes `store_and_fwd_flag` (`Y/N → Yes/No`).
  - Trims whitespace from text fields.
- **Security & Validation:** Treats data as "unsafe"; strictly typed parsing and schema validation are applied before insertion.

---

## Tech Stack
- .NET 8.0  
- SQL Server  
- Libraries: `CsvHelper`, `Microsoft.Data.SqlClient`  

---

## Large File Considerations

If the CSV was very big (e.g., 10GB), I would:

- Read it line by line instead of loading everything at once.
- Insert rows in batches to the database to save memory.
- Keep track of duplicates in a simple way without storing all rows in memory.

---

## Processing Results

After running the program with the sample dataset:
- Unique rows inserted: 12,858
- Duplicates filtered: 17,093

