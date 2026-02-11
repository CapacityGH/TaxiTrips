CREATE DATABASE TaxiDB;
GO

USE TaxiDB;
GO

CREATE TABLE Trips(
	Id INT IDENTITY PRIMARY KEY,
	PickupDateTime DATETIME2 NOT NULL,
	DropoffDateTime DATETIME2 NOT NULL,
	PassengerCount INT NOT NULL,
	TripDistance DECIMAL(10, 2),
	StoreAndFwd NVARCHAR(3) NOT NULL,
	PULocationID INT NOT NULL,
	DOLocationID INT NOT NULL,
	FareAmount DECIMAL(10, 2) NOT NULL,
	TipAmount DECIMAL(10, 2) NOT NULL,
);		

CREATE INDEX IX_Trips_PULocationID ON Trips(PULocationID);
CREATE INDEX IX_Trips_TripDistance ON Trips(TripDistance DESC);
CREATE INDEX IX_Trips_PickupDropoff ON Trips(PickupDateTime, DropoffDateTime);
