# The Hotel – Hotel Booking System

A Windows desktop application where customers search for available hotel rooms, book them, and manage their bookings, and where an administrator manages rooms, reservations, and hotel settings.

Built for the Rapid Application Development course (team project).

## Features

**Customer**
- Search rooms by check-in date, check-out date, and number of guests
- See available rooms with type, price, and amenities
- Book a room and see a confirmation with subtotal, tax, and total
- View and cancel your bookings (My Bookings)

**Administrator**
- Log in securely (password stored as a hash)
- Add, edit, delete, and take rooms out of service
- View, filter, and cancel reservations
- Set the hotel name and local tax rate (Settings). The name appears on customer screens and the tax is added to every new booking
- Dashboard summary: total rooms, total reservations, confirmed and cancelled counts, and confirmed revenue

**System rules**
- A room cannot be double-booked, even if two people book at the same time
- Each reservation keeps the tax rate it was booked with

Not included by design: payment processing and email sending.

## Tech stack

- C# and Windows Forms (.NET 10)
- MySQL 8
- Visual Studio 2026 (any Visual Studio version that supports .NET 10)

## Getting started

### 1. Prerequisites
- Visual Studio with the ".NET desktop development" workload and the .NET 10 SDK
- MySQL Server 8 (and MySQL Workbench, optional)

### 2. Set up the database
1. Open MySQL Workbench (or the `mysql` command line) and run `SQL/schema_v2.sql` to create the `hotel_booking` database and tables.
2. Run `SQL/starter_data.sql` to add a small starter dataset (10 rooms, 20 customers, 30 reservations) and a demo admin account.
3. For performance and integration testing, create a separate test copy of the database, select that test schema as the default schema in MySQL Workbench, and run `SQL/large_sample_data.sql`. The script intentionally has no `USE` statement; it replaces room, customer, and reservation rows in whichever schema you select, producing 100 rooms, 500 customers, and 1,000 reservations. Never run it against the team database.

### 3. Configure the connection
Copy `App.config.example` (in the repository root) to `HotelBooking/HotelBooking/App.config` (beside `HotelBooking.csproj`). The connection string must be named `HotelDb`. Set your own MySQL details:

```
Server=localhost; Database=hotel_booking; User ID=[your user]; Password=[your password];
```

Do not commit your real password. See "Team workflow" below.

### 4. Run
1. Open `HotelBooking/HotelBooking.slnx` in Visual Studio.
2. Restore NuGet packages (this happens automatically on build).
3. Press **F5** to start.

### Admin login
- Username: `admin`
- Password: `HotelDemo2026!`

Change the demo password before using this database outside a classroom demonstration.

## Project structure

```
HotelBooking/HotelBooking/
  *Form.cs     Windows Forms screens (welcome, search, rooms, booking, confirmation, my bookings, admin)
  Models/      Room, Customers, Reservation, Settings and related classes
  Data/        Database access (MySQL repositories and DatabaseHelper)
  Services/    Booking and pricing logic, including the double-booking lock
  Theme.cs     Brand colors and fonts shared by all screens
Assets/        Logo, icon and room photos
SQL/           schema_v2.sql, starter_data.sql, large_sample_data.sql
Docs/          Proposal, milestones, UML, test checklist
```

## Course topics covered

| Topic | Where it appears |
|---|---|
| User interface | Customer and admin screens, shared branding |
| Event-driven programming | Button, grid, and form events |
| Data connections | MySQL database access |
| Asynchronous programming | Loading data without freezing the UI |
| Networking | Client application connected to the MySQL server |
| Concurrency | Transaction and row lock to prevent double-booking |
| Design | UML design and layered code structure |

## Team

| Member | Role |
|---|---|
| Ralph Machado | UI and Design |
| Angel Barron Castro | Database and Data |
| Kevin Ye | Booking Logic |
| Marc Kellyanne Bekap | Admin and Integration/Testing |

## Team workflow

- `main` is protected. Nobody pushes to it directly.
- Create a branch for each task: `feature/search-screen`, `fix/tax-rounding`.
- Open a pull request into `main` and get one teammate to review it before merging.
- Pull `main` into your branch before opening the pull request.
- Keep passwords out of the repository. Use a local config file that is listed in `.gitignore`.

## Troubleshooting

- **"Database settings not found" or a connection error at start:** `App.config` is missing or in the wrong folder. It must be next to `HotelBooking.csproj` and must contain the `HotelDb` connection string.
- **Build error about `App.config`:** create it first (see step 3 above), then rebuild.
- **No rooms shown:** run `SQL/starter_data.sql` after `SQL/schema_v2.sql`.
