## DATETIME2

Used:
- `tpep_pickup_datetime` (start)
- `tpep_dropoff_datetime` (end)

`DATETIME` => lower precision and older limitations.

---

## INT

Used:
- `Id`
- `passenger_count`
- `PULocationID`
- `DOLocationID`

- Values are relatively small (passenger count < 15, location IDs < 1000)
- `INT` is enough and more space-efficient than `BIGINT`

---

## DECIMAL(10,2)

Used:
- `trip_distance`
- `fare_amount`
- `tip_amount`

- Exact precision (for money values)
- 2 decimal places are enough
- `FLOAT` => rounding issues

---

## NVARCHAR(3)

Used:
- `store_and_fwd_flag`

- Values: "Yes" / "No"

- Short text values
- `NVARCHAR` chosen to be safe
