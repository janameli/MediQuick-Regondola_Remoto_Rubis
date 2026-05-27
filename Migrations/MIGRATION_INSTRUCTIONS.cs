// ============================================================
// MIGRATION INSTRUCTIONS — Run these commands in order
// Open Package Manager Console or a terminal in the project root
// ============================================================

// Step 1: Install EF Core CLI tools (if not already installed)
//   dotnet tool install --global dotnet-ef

// Step 2: Add the initial migration
//   dotnet ef migrations add InitialCreate

// Step 3: Apply the migration to the database
//   dotnet ef database update

// ── OR via Package Manager Console in Visual Studio ──────────
//   Add-Migration InitialCreate
//   Update-Database

// ── Connection String Note ────────────────────────────────────
// The default connection string in appsettings.json uses
// SQL Server LocalDB which is included with Visual Studio.
//
// For a full SQL Server instance, replace with:
//   "Server=YOUR_SERVER;Database=MediQuickDb;User Id=YOUR_USER;Password=YOUR_PASS;TrustServerCertificate=True"
//
// For SQL Server Express:
//   "Server=.\\SQLEXPRESS;Database=MediQuickDb;Trusted_Connection=True;TrustServerCertificate=True"

// ── Seed Data Credentials ─────────────────────────────────────
// Admin account:
//   Email:    admin@mediquick.ph
//   Password: Admin@MediQuick2025!
//
// Health Worker account:
//   Email:    health@mediquick.ph
//   Password: Health@MediQuick2025!
