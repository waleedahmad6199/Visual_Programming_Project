# ParkVisionAI — Smart Parking System

A minimal end-to-end Smart Parking System built with:
- **ASP.NET Core Minimal API** (Backend)
- **Entity Framework Core + SQLite** (Database)
- **WinForms** (Dashboard UI)
- **Shared Class Library** (Models)

---

## Solution Structure

```
ParkVisionAI/
│
├── ParkVisionAI.sln
│
├── ParkVisionAI.Shared/              ← Class Library (shared models)
│   ├── ParkVisionAI.Shared.csproj
│   └── Models/
│       ├── ParkingSlot.cs
│       └── ParkingSession.cs
│
├── ParkVisionAI.API/                 ← ASP.NET Core Minimal API
│   ├── ParkVisionAI.API.csproj
│   ├── appsettings.json
│   ├── Program.cs                    ← All endpoints + DB seeding
│   └── Data/
│       └── ParkingDbContext.cs
│
└── ParkVisionAI.Dashboard/           ← WinForms Dashboard
    ├── ParkVisionAI.Dashboard.csproj
    ├── Program.cs
    └── Form1.cs                      ← UI + HttpClient API calls
```

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) installed
- Windows OS (required for WinForms)
- Visual Studio 2022+ **or** VS Code with C# extension

---

## How to Run

### Option A — Visual Studio 2022+

1. Open `ParkVisionAI.sln` in Visual Studio.
2. Right-click the solution → **Set Startup Projects** → select **Multiple startup projects**.
3. Set both `ParkVisionAI.API` and `ParkVisionAI.Dashboard` to **Start**.
4. Press **F5**.

### Option B — Command Line (two terminals)

**Terminal 1 — Start the API:**
```bash
cd ParkVisionAI/ParkVisionAI.API
dotnet run
```
The API will start on `http://localhost:5000`.
A `parking.db` SQLite file will be auto-created with 10 pre-seeded slots.

**Terminal 2 — Start the Dashboard:**
```bash
cd ParkVisionAI/ParkVisionAI.Dashboard
dotnet run
```

> **Note:** Start the API first. The Dashboard connects to `http://localhost:5000`.

---

## API Endpoints

| Method | Endpoint                | Description                          |
|--------|-------------------------|--------------------------------------|
| GET    | `/api/parking/slots`    | Returns all 10 parking slots         |
| POST   | `/api/parking/enter`    | Assigns first free slot to a vehicle |
| POST   | `/api/parking/exit`     | Frees the most recent session        |

### Example responses

**GET /api/parking/slots**
```json
[
  { "id": 1, "slotNumber": "A01", "isOccupied": false },
  { "id": 2, "slotNumber": "A02", "isOccupied": true },
  ...
]
```

**POST /api/parking/enter**
```json
{
  "message": "Vehicle assigned to slot A01.",
  "token": "VEH-3F9A1C2B",
  "slot": "A01",
  "arrivalTime": "2024-11-15T08:30:00Z"
}
```

**POST /api/parking/exit**
```json
{
  "message": "Vehicle VEH-3F9A1C2B has exited. Slot A01 is now free.",
  "token": "VEH-3F9A1C2B",
  "freedSlot": "A01"
}
```

---

## Dashboard Features

| Button      | Action                                          |
|-------------|--------------------------------------------------|
| 🚗 Enter    | Simulates a vehicle entering (occupies a slot)   |
| 🚪 Exit     | Simulates a vehicle leaving (frees a slot)       |
| ↻ Refresh   | Refreshes the slot list from the API             |

Slots are displayed as:
- 🟢 `Slot A01 — FREE`
- 🔴 `Slot A02 — OCCUPIED`

---

## Troubleshooting

| Problem                         | Fix                                                                 |
|---------------------------------|---------------------------------------------------------------------|
| Dashboard shows "connection failed" | Make sure the API is running first on port 5000               |
| Port conflict                   | Change the port in `ParkVisionAI.API/Properties/launchSettings.json` and update `ApiBase` in `Form1.cs` |
| `parking.db` not created        | Run the API at least once — EF Core creates it automatically        |
| WinForms won't build on Linux   | WinForms is Windows-only; use Windows or WSL2 with GUI support      |

---

## Next Steps (Future Enhancements)

- Add license plate recognition (AI integration)
- Add real-time updates with SignalR
- Add a payment/duration tracking system
- Add vehicle type filtering (bikes, trucks, EVs)
- Swap SQLite for SQL Server for production use
