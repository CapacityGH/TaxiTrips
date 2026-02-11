
1) Find out which `PULocationId` (Pick-up location ID) has the highest tip_amount on average.
```sql
CREATE INDEX IX_Trips_PULocationID ON Trips(PULocationID);
-- `GROUP BY PULocationID` + `AVG(TipAmount)`
```

2) Find the top 100 longest fares in terms of `trip_distance`.
```sql
CREATE INDEX IX_Trips_TripDistance ON Trips(TripDistance DESC);
-- Desc for TOP values (from longest to shortest)
-- ORDER BY TripDistance DESC LIMIT 100
```

3) Find the top 100 longest fares in terms of time spent traveling.
```sql
CREATE INDEX IX_Trips_PickupDropoff ON Trips(PickupDateTime, DropoffDateTime);
-- Час поїздки => `DropoffDateTime - PickupDateTime`
```

4) Search, where part of the conditions is `PULocationId`.
```sql
CREATE INDEX IX_Trips_PickupDropoff ON Trips(PickupDateTime, DropoffDateTime);
-- SELECT * FROM Trips WHERE PULocationID = <number>
```