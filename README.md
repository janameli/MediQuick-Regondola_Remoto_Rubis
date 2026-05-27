<div align="center">

# 🏥 MediQuick
### Emergency First-Aid Guidance & Clinic Geolocation System

![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-8.0-512BD4?style=for-the-badge&logo=dotnet)
![SQL Server](https://img.shields.io/badge/SQL%20Server-EF%20Core-CC2927?style=for-the-badge&logo=microsoftsqlserver)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3-7952B3?style=for-the-badge&logo=bootstrap)
![Leaflet](https://img.shields.io/badge/Leaflet.js-1.9-199900?style=for-the-badge&logo=leaflet)

[![SDG 3](https://img.shields.io/badge/SDG%203-Good%20Health%20%26%20Well--Being-4C9F38?style=flat-square)](https://sdgs.un.org/goals/goal3)
[![SDG 11](https://img.shields.io/badge/SDG%2011-Sustainable%20Cities-F99D26?style=flat-square)](https://sdgs.un.org/goals/goal11)

*Emergency guidance when it matters most — built for the barangays of Polangui, Albay, Philippines.*

</div>

---

## 👩‍💻 Authors

| Name | Course & Section |
|------|-----------------|
| **Jana Melissa V. Regondola** | BSIT-3A |
| **Natasha Nicole E. Remoto** | BSIT-3A |
| **Gil O. Rubis** | BSIT-3A |

> **Final Project / Exam — Internet Technologies**
> Bicol University Polangui · Academic Year 2025–2026

---

## 📖 About the Project

**MediQuick** is a web-based Emergency First-Aid Guidance and Clinic Geolocation system built for residents of remote barangays in **Polangui, Albay, Philippines**. It addresses a critical gap in community health preparedness:

- 🏥 Difficulty locating nearby clinics during emergencies
- 📋 Lack of accessible, easy-to-understand first-aid information
- 🌋 Frequent natural disasters (Mayon Volcano, typhoons, flooding) with limited community response capacity

### SDG Alignment

| Goal | Contribution |
|------|-------------|
| **SDG 3 — Good Health & Well-Being** | Provides step-by-step first-aid guides for 8 emergency categories; enables clinic discovery and appointment booking |
| **SDG 11 — Sustainable Cities & Communities** | Interactive clinic map; mobile-first design; open-source mapping via Leaflet + OpenStreetMap with no API key cost |

---

## ✨ Features

### Public (No Login Required)
- 📚 **First-Aid Guide Browser** — Category filter tabs (Burns, Choking, Fractures, Bleeding, Drowning, Poisoning, Disaster, Fever) + keyword search
- 🗺️ **Clinic Locator** — Leaflet.js interactive map centered on Polangui (lat: 13.2897, lng: 123.4878) with marker popups and Google Maps directions

### Patient (Registered Users)
- 🚨 **Emergency Report Submission** — GPS geolocation via browser + manual location fallback
- 📅 **Appointment Booking** — Clinic selection, date validation (future dates only), duplicate detection
- 📋 **My Reports & My Appointments** — Personal history with status tracking

### Admin / Health Worker
- 📊 **Dashboard** — Metric cards (Users, Guides, Clinics, Pending Reports), recent activity tables
- ✏️ **First-Aid Guide CRUD** — Create, edit, image upload, soft-delete, paginated list
- 🏥 **Clinic Management** — Full CRUD with lat/lng coordinates
- 📁 **Report Management** — Status updates (Pending → Resolved), date range filters
- 🗓️ **Appointment Management** — Confirm / Cancel with audit trail
- 👥 **User Management** — Activate/deactivate accounts, role changes (Admin only)

---

## 🛠️ Tech Stack

| Layer | Technology |
|-------|-----------|
| Framework | ASP.NET Core MVC (.NET 8) |
| Database | SQL Server + Entity Framework Core 8 (Code-First) |
| Authentication | Custom session-based auth (no ASP.NET Identity) |
| Password Hashing | BCrypt.Net-Next |
| UI Framework | Bootstrap 5.3 |
| Icons | Bootstrap Icons 1.11 |
| Fonts | Inter (headings), Calibri / Segoe UI (body) |
| Maps | Leaflet.js 1.9 + OpenStreetMap (no API key) |
| Validation | jQuery Validate + Unobtrusive Validation |
| Methodology | Rapid Application Development (RAD) |
| Eval Standard | ISO 25010 — Functional Suitability & Reliability |

---

## 🗄️ Database Schema

```
ApplicationUser     FirstAidGuide       Clinic
───────────────     ─────────────       ──────
Id (PK)             Id (PK)             Id (PK)
FullName            Title               Name
Email (unique)      Category            Address
PasswordHash        Steps               Barangay
Role                ImageUrl            ContactNumber
Barangay            LastUpdated         Latitude
ContactNumber       IsActive            Longitude
CreatedAt                               OperatingHours
IsActive                                IsActive

EmergencyReport     AppointmentRequest  AuditLog
───────────────     ──────────────────  ────────
Id (PK)             Id (PK)             Id (PK)
UserId (FK)         UserId (FK)         UserId (FK)
Description         ClinicId (FK)       Action
LocationName        RequestedDate       Entity
Latitude            Notes               EntityId
Longitude           Status              Timestamp
ReportedAt          CreatedAt
Status
```

---

## 🚀 Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (or SQL Server Express / LocalDB)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/) with C# extension

### Installation

**1. Clone the repository**
```bash
git clone https://github.com/<your-username>/MediQuick.git
cd MediQuick
```

**2. Configure the database connection**

Open `appsettings.json` and update the connection string:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=MediQuickDb;Trusted_Connection=True;"
  }
}
```
> For SQL Server Express: `Server=.\\SQLEXPRESS;Database=MediQuickDb;Trusted_Connection=True;`

**3. Apply migrations and seed the database**
```bash
dotnet ef database update
```
> The app also auto-migrates on first run via `db.Database.Migrate()` in `Program.cs`.

**4. Run the application**
```bash
dotnet run
```
Navigate to `https://localhost:52123;http://localhost:52124` (or the port shown in your terminal).

---

## 🔑 Default Login Credentials

> ⚠️ Change these before any production deployment.

| Role | Email | Password |
|------|-------|----------|
| Admin | `admin@mediquick.ph` | `Admin@MediQuick2025!` |
| Health Worker | `health@mediquick.ph` | `Health@MediQuick2025!` |
| Patient | Register at `/Account/Register` | — |

---

## 🗺️ Route Reference

| Route | Access | Description |
|-------|--------|-------------|
| `/` | Public | Landing page |
| `/Home/About` | Public | SDG 3 & 11 info page |
| `/Guides` | Public | First-Aid guide browser |
| `/Clinics` | Public | Interactive clinic map |
| `/Account/Login` | Public | Login (all roles) |
| `/Account/Register` | Public | Patient self-registration |
| `/Reports/Submit` | Patient | Submit emergency report |
| `/Reports/MyReports` | Patient | View own reports |
| `/Appointments/Book` | Patient | Book appointment |
| `/Appointments/MyAppointments` | Patient | View own appointments |
| `/Dashboard` | Admin / HW | Dashboard with metrics |
| `/Admin/FirstAidGuides` | Admin / HW | Manage guides |
| `/Admin/Clinics` | Admin / HW | Manage clinics |
| `/Admin/Reports` | Admin / HW | View & resolve reports |
| `/Admin/Appointments` | Admin / HW | Confirm / cancel appointments |
| `/Admin/Users` | Admin only | User management |

---

## 📁 Project Structure

```
MediQuick/
├── Controllers/
│   ├── Admin/
│   │   ├── DashboardController.cs
│   │   ├── FirstAidGuidesController.cs
│   │   ├── ClinicsController.cs
│   │   ├── ReportsController.cs
│   │   ├── AppointmentsController.cs
│   │   └── UsersController.cs
│   ├── AccountController.cs
│   ├── AppointmentsController.cs
│   ├── ClinicsController.cs
│   ├── GuidesController.cs
│   ├── HomeController.cs
│   └── ReportsController.cs
├── Data/
│   └── AppDbContext.cs          # DbContext + seed data
├── Filters/
│   ├── AuthorizeRoleAttribute.cs
│   ├── FutureDateAttribute.cs
│   └── SessionHelper.cs
├── Migrations/
├── Models/
│   ├── ApplicationUser.cs
│   ├── AppointmentRequest.cs
│   ├── AuditLog.cs
│   ├── Clinic.cs
│   ├── EmergencyReport.cs
│   └── FirstAidGuide.cs
├── ViewModels/
│   ├── LoginViewModel.cs
│   └── RegisterViewModel.cs
├── Views/
│   ├── Account/          # Login, Register, AccessDenied
│   ├── Admin/            # Dashboard, Guides, Clinics, Reports, Appointments, Users
│   ├── Appointments/     # Book, Confirmation, MyAppointments
│   ├── Clinics/          # Leaflet map view
│   ├── Guides/           # Guide browser + detail
│   ├── Home/             # Index (landing), About (SDG)
│   ├── Reports/          # Submit, Confirmation, MyReports
│   └── Shared/           # _Layout, _AdminLayout, _Alert, _ValidationScriptsPartial, Error, NotFound
├── wwwroot/
│   └── uploads/          # Patient & guide image uploads
├── appsettings.json
├── Program.cs
└── MediQuick.csproj
```

---

## 📸 Key Pages

| Page | Description |
|------|-------------|
| **Landing Page** (`/`) | Hero section, feature highlights, SDG badges in footer |
| **Clinic Locator** (`/Clinics`) | Split-panel: scrollable clinic list + Leaflet map with markers |
| **First-Aid Guides** (`/Guides`) | Category pill tabs + card grid; detail page with numbered steps |
| **Admin Dashboard** | Metric cards + recent reports & appointments tables |
| **About / SDG** (`/Home/About`) | Problem statement + SDG 3 & 11 sections with UN badge images |

---

## 🔒 Security Notes

- Passwords hashed with **BCrypt** (cost factor 11)
- All POST forms protected with **anti-forgery tokens** (`@Html.AntiForgeryToken()`)
- Role-based access enforced via custom `[AuthorizeRole]` action filter
- User-generated content escaped via `Html.Encode` to prevent XSS
- Session cookie is `HttpOnly` and `SameSite`

---

## 📄 License

This project was developed as an academic requirement for the **Internet Technologies** course at Bicol University Polangui. All rights reserved by the authors.

---

<div align="center">

**MediQuick** · Polangui, Albay, Philippines · BSIT-3A · 2025–2026

*SDG 3: Good Health & Well-Being &nbsp;|&nbsp; SDG 11: Sustainable Cities & Communities*

</div>
