# HotelBooking.Backend (ASP.NET Core 10 (.NET 10) Web API)

Backend for the Angular `HotelManagement.Frontend`. Listens on `http://localhost:5041` (the port in the frontend's `proxy.conf.json`).

## Run
1. Install the .NET 10 SDK and have SQL Server / LocalDB available.
2. Edit `appsettings.json`: `ConnectionStrings:DefaultConnection`, `Jwt:Key` (32+ chars), `AdminSeed`.
3. `dotnet run`  -> Swagger at http://localhost:5041/swagger
4. Start the Angular app (`npm start`).

Use an empty/new database: `EnsureCreated` skips creation if the database already has tables.

On startup `AdminSeeder` creates the database (`EnsureCreated`), the roles `Admin` / `Customer`
and the admin user (default **admin@hotel.com / Admin@12345** - change it).
To use EF migrations instead: `dotnet ef migrations add Initial`, then replace `EnsureCreatedAsync()`
in `Authorization/AdminSeeder.cs` with `MigrateAsync()` (do not mix both on one database).

## Structure
```
Authorization/   AdminSeeder.cs (roles + admin), JwtTokenService.cs (+ IJwtTokenService, JwtSettings)
Controllers/     Auth, Amenities, Hotels, RoomTypes, RoomInventory, Bookings
Data/            ApplicationDBContext.cs
DTOs/            request/response shapes that mirror the Angular models.ts
Middleware/      GlobalExceptionMiddleware.cs (+ NotFound/BadRequest/Conflict/Forbidden exceptions)
Models/          EF entities + BookingStatus enum
Repositories/    data access, interfaces in Repositories/Interfaces
Services/        business rules, interfaces in Services/Interfaces
Program.cs
```

## Endpoints
| Method | Route | Access |
|---|---|---|
| POST | /api/auth/register, /api/auth/login | public |
| GET | /api/auth/me | signed in |
| GET | /api/amenities | public |
| POST/PUT/DELETE | /api/amenities[/{id}] | Admin |
| GET | /api/hotels (searchTerm, city, starRating, checkInDate, checkOutDate, guests, pageNumber, pageSize), /api/hotels/{id} | public (Admin also sees inactive) |
| POST/PUT/DELETE | /api/hotels[/{id}], PUT /api/hotels/{id}/amenities | Admin |
| GET | /api/roomtypes/hotel/{hotelId}, /api/roomtypes/{id} | public |
| POST/PUT/DELETE | /api/roomtypes[/{id}] | Admin |
| GET | /api/roominventory/availability?hotelId&checkInDate&checkOutDate&guests | public |
| GET/PUT | /api/roominventory/roomtype/{id} | Admin |
| POST | /api/bookings | Customer |
| GET | /api/bookings/my-bookings | signed in |
| PUT | /api/bookings/{id}/cancel, GET /api/bookings/{id} | owner or Admin |
| GET | /api/bookings | Admin |
| PUT | /api/bookings/{id}/status  body `{ "status": 0-3 }` | Admin |

## Behaviour worth knowing
- Errors return `{ "statusCode": 409, "message": "..." }` (what the frontend's `errorMessage()` reads).
- Inventory: a night with no `RoomInventory` row has all of the room type's `TotalRooms` free. Booking creates/updates rows
  and subtracts rooms; cancelling (by customer, or admin setting status 2) gives them back. A cancelled booking can't be reopened.
- Availability/search treat `guests` as "room capacity >= guests".
- New bookings start as `Pending`. Status values: Pending=0, Confirmed=1, Cancelled=2, Completed=3 (same as the frontend).
- Hotels / room types that already have bookings can't be deleted (409) - set them inactive instead.
