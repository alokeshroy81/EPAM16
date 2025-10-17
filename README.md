# Energy Meter Reading System

A comprehensive energy meter reading system built with Clean Architecture principles, featuring a .NET Web API backend and Angular frontend.

## Architecture

- **Domain Layer**: Contains entities, interfaces, and business logic
- **Application Layer**: Contains services and DTOs
- **Infrastructure Layer**: Contains EF Core implementation with SQLite
- **Web API Layer**: Contains controllers and configuration
- **Angular Client**: Simple file upload interface

## Features

- ✅ CSV meter reading upload via POST endpoint `/meter-reading-uploads`
- ✅ Data validation (NNNNN format for meter readings)
- ✅ Duplicate prevention
- ✅ Account validation against seeded test accounts
- ✅ Temporal validation (newer readings only)
- ✅ SQLite database with EF Core
- ✅ Angular frontend with drag-and-drop file upload
- ✅ Unit tests with xUnit and Moq

## Prerequisites

- .NET 9.0 SDK
- Node.js (for Angular)
- Angular CLI

## Quick Start

### Backend API

1. Navigate to the Web API project:
```bash
cd src/EnergyMeterReading.WebApi
```

2. Restore packages and run:
```bash
dotnet restore
dotnet run
```

The API will be available at `http://localhost:5000` with Swagger UI at `http://localhost:5000/swagger`

### Angular Client

1. Navigate to the Angular project:
```bash
cd energy-meter-client
```

2. Install dependencies and run:
```bash
npm install
ng serve
```

The Angular app will be available at `http://localhost:4200`

### Running Tests

```bash
cd tests/EnergyMeterReading.Tests
dotnet test
```

## API Endpoints

### POST /api/MeterReading/meter-reading-uploads

Upload a CSV file containing meter readings.

**Request**: Multipart form data with CSV file
**Response**: 
```json
{
  "successfulReadings": 10,
  "failedReadings": 2
}
```

## CSV Format

```csv
AccountId,MeterReadingDateTime,MeterReadValue
1234,22/04/2019 09:24,1002
2233,22/04/2019 12:25,323
```

## Validation Rules

1. **Account Validation**: AccountId must exist in the test accounts database
2. **Format Validation**: MeterReadValue must be in NNNNN format (1-5 digits)
3. **Duplicate Prevention**: Same reading cannot be uploaded twice
4. **Temporal Validation**: New readings must be newer than existing ones for the same account

## Test Accounts

The system is pre-seeded with test accounts from the provided CSV file, including accounts like:
- 1234 (Freya Test)
- 2344 (Tommy Test)
- 8766 (Sally Test)
- And more...

## Database

SQLite database (`energymeter.db`) is automatically created and seeded with test accounts on startup.

## Testing

The project includes comprehensive unit tests covering:
- Valid meter reading processing
- Invalid account handling
- Duplicate reading prevention
- Invalid meter value format handling