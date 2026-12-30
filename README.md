# Service Request and Maintenance Ticketing System

[![.NET 9 Build](https://github.com/Eyad-waleed/Service-Request-and-Maintenance-Ticketing-System/actions/workflows/dotnet.yml/badge.svg)](https://github.com/Eyad-waleed/Service-Request-and-Maintenance-Ticketing-System/actions/workflows/dotnet.yml)
[![Live Demo](https://img.shields.io/badge/demo-live%20site-00b4d8?logo=rocket)](https://servicemanagementticketingsystem.runasp.net/)
[![.NET 9.0](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/download/dotnet/9.0)
[![EF Core](https://img.shields.io/badge/EF%20Core-9.0.22-0078D4)](https://learn.microsoft.com/ef/core/)
[![SQL Server](https://img.shields.io/badge/database-SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)
[![License: MIT](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE)

A role-based **ASP.NET Core 9.0 Razor Pages** web application designed to streamline how maintenance issues and service requests are submitted, assigned, tracked, and resolved. The platform connects **Requesters**, **Support Agents**, and **Administrators** in a single workflow with category dropdowns and location tagging, validated photo attachments with inline previews, staff-only internal notes, full status audit trails, and in-app notifications.

## Live Demo & Documentation

| Resource | Link |
| :--- | :--- |
| **Live Demo** | [servicemanagementticketingsystem.runasp.net](https://servicemanagementticketingsystem.runasp.net/) |
| **Project Handbook (A–Z)** | [`Project Documentation.pdf`](./Project%20Documentation.pdf) |
| **Database Schema Diagram** | [`ER Diagram.pdf`](./ER%20Diagram.pdf) |
| **Bonus Features Report** | [`Bonus Features Report.pdf`](./Bonus%20Features%20Report.pdf) |

---

## Screenshots

<p align="center">
  <img src="./docs/screenshots/home-portal.jpg" alt="Service Request & Maintenance Portal home page" width="900" />
</p>
<p align="center"><em>Dark-navy & cyan landing portal introducing the 3-step ticketing workflow.</em></p>

---

## Table of Contents

- [Live Demo & Documentation](#live-demo--documentation)
- [Screenshots](#screenshots)
- [Key Features](#key-features)
- [User Roles & Workflows](#user-roles--workflows)
- [UI/UX Design System](#uiux-design-system)
- [Tech Stack](#tech-stack)
- [Database Schema & Entities](#database-schema--entities)
- [Project Structure](#project-structure)
- [Application Pages](#application-pages)
- [Getting Started](#getting-started)
- [Contributors](#contributors)
- [License](#license)

---

## Key Features

- **End-to-End Ticket Lifecycle:** Create service requests with active-category dropdowns and dynamic description hints, auto-transition to `In Progress` on agent assignment, log progress (`Open`, `In Progress`, `Waiting for Requester`, `Resolved`, `Closed`), add a `Waiting for Requester` confirmation timeline step while keeping resolved tickets shown as `Resolved`, confirm resolution or reopen tickets, and track every transition automatically via `TicketStatusHistory`.
- **Category & Location Tagging:** Classify issues under admin-managed, soft-toggleable categories (`TicketCategory`) with explicit physical location details for faster dispatch.
- **Secure Photo Attachments & Inline Previews:** Upload optional JPEG, PNG, GIF, or WebP images (up to 5 MB) validated by extension, MIME type, and magic-byte signatures, stored privately in `App_Data/TicketUploads/`, and rendered with inline previews and secure downloads on `Tickets/Details`.
- **Staff-Only Internal Notes:** Internal collaboration notes (`TicketComment` with `IsInternal = true`) are strictly restricted to `SupportAgent` and `Administrator` users and never leaked to requesters.
- **In-App Notification System:** Powered by `NotificationService`, a navbar **Notification Bell** (`NotificationBellViewComponent`), and a dedicated **Notifications** page — notifying admins on new tickets, agents and requesters on assignment/reassignment, requesters on status changes, and both sides on closure or reopening.
- **Role-Based Access Control & Security:** Built on **ASP.NET Core Identity** (`ApplicationUser`) with a unified `/Account/Password` page (Change, Forgot, and Reset password), immediate session revocation (`SecurityStampValidatorOptions`), account lockout, deactivated-account enumeration defense, security response headers (`nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy`), and custom `AccessDenied` / `Error` pages.
- **Admin Oversight & Reporting:** Centralized ticket queue, agent assignment workflow (via `TicketAssignmentService`), category management, user administration with self-lockout protection, and a Chart.js operational reports dashboard.
- **Unified Modern Dark-Navy UI:** Cohesive `.modern-*` design system across all 23 Razor Pages featuring layered gradient cards, semantic status/priority pills, KPI stat cards, segmented priority radio selectors, initials avatars, active-route sidebar highlighting, styled dark form controls/alerts, and natural-case readable tables.
- **Repo & Privacy Hygiene:** `.gitignore` excludes `**/App_Data/TicketUploads/*`, `.DS_Store`, and `Thumbs.db` so uploaded attachments and OS metadata are never committed.

---

## User Roles & Workflows

### Requesters (End Users)
- Register, sign in, update personal profile details, change password (`/Account/Password?mode=change`), or reset a forgotten password (`/Account/Password`).
- Submit new maintenance/service tickets using an active-category dropdown (with dynamic description hint), priority level, location, description, and optional photo attachment.
- Track personal submissions from the **My Requests** dashboard with status, priority, category dropdown, and date filters.
- View ticket details (including location), preview/download attached photos, follow status history, confirm resolution (`Resolved` → `Closed`), or reopen `Resolved`/`Closed` tickets.
- Receive in-app notifications when a ticket is assigned (`In Progress`), changes status, is resolved (awaiting confirmation), closed, or reopened.

### Support Agents
- Access a dedicated **Assigned Tickets** queue with live client-side search, status, and priority filtering.
- Review ticket details, locations, and attached photos.
- Update ticket statuses, enter required resolution summaries when marking tickets `Resolved` or `Closed` (which adds a confirmation timeline step while keeping status `Resolved` for the requester), and add staff-only internal notes via the **Update Ticket** page.

### Administrators
- Monitor all tickets across the platform from the **Admin Tickets** dashboard (visiting `/Agent/AssignedTickets` as an Admin automatically redirects here).
- Assign or reassign incoming tickets to active support agents (automatically moving status to `In Progress`, from `/Admin/Assign` or inline on `/Tickets/Details`).
- Create, edit, and activate/deactivate ticket categories (categories are soft-toggled to preserve ticket history).
- Manage user accounts, roles, active status, and **Locked Out** status (with expiry timestamp and one-click **Unlock**) with immediate sign-out on deactivation/role change and self-lockout protection.
- Review operational KPIs and a ticket status breakdown chart via the **Reports** page.
- Receive in-app notifications whenever a new ticket is submitted.

---

## UI/UX Design System

The entire portal shares a unified dark-navy & cyan design system defined in `wwwroot/css/site.css` (zero legacy mixed light/dark Bootstrap surfaces):

| Token / Component | Details |
| :--- | :--- |
| **Color Palette** | Deep Navy (`#012A4A`), Card Navy (`#013A63`), Accent Dark (`#0077b6`), Accent Cyan (`#00b4d8`), Highlight (`#90e0ef`), Muted (`#b0bec5`) |
| **Surface & Layout** | Subtle radial backdrop, sticky navbar & collapsible mobile sidebar with active-route highlighting, footer links, and layered `.modern-card` surfaces |
| **Forms & Controls** | `.modern-form` dark inputs/selects with custom light chevrons, dashed readonly inputs, styled file upload button, accessible `.priority-selector` segmented pills, light `[data-password-toggle]` eye icons, and dark switch toggles |
| **Tables & Indicators** | `.modern-table` with natural-case wrapping cells, `.ticket-number-chip` monospace IDs, `.modern-pill` status/priority/role/lockout badges, `.modern-stat-card` KPI cards, initials `.modern-avatar` chips, and dark-tinted alerts |
| **Auth & Utility Pages** | `.modern-auth-card` with cyan top accent bar and icon badges across `Login`, `Register`, `Password`, `AccessDenied`, and `Error` |
| **Public Showcase Pages** | Hero panel & 3-step feature cards (`Index`), role/capability overview with tech stack pills (`About`), and color-accented track cards with roster table (`Contributors`) |

---

## Tech Stack

| Layer | Technologies |
| :--- | :--- |
| **Framework** | ASP.NET Core 9.0 Razor Pages, View Components |
| **Language** | C# (`.NET 9.0`, Nullable Reference Types enabled) |
| **Database & ORM** | SQL Server / LocalDB, Entity Framework Core `9.0.22` (Code-First Migrations + `DbInitializer`) |
| **Authentication** | ASP.NET Core Identity `9.0.22` (`ApplicationUser`, Roles, Security Stamp Validation) |
| **Frontend** | Bootstrap 5, Bootstrap Icons, Chart.js (`Admin/Reports`), jQuery, Unobtrusive Validation, Unified `.modern-*` CSS/JS Design System |

---

## Database Schema & Entities

A visual entity-relationship diagram is included in the repository root: [`ER Diagram.pdf`](./ER%20Diagram.pdf). Additional guides: [`Project Documentation.pdf`](./Project%20Documentation.pdf) (full A–Z handbook) and [`Bonus Features Report.pdf`](./Bonus%20Features%20Report.pdf) (enhancements vs. specification).

### Core Models

| Entity | Description |
| :--- | :--- |
| `ApplicationUser` | Extends `IdentityUser` with application-specific user profile attributes. |
| `Ticket` | Core service/maintenance request record including category, location, requester, assignee, and status. |
| `TicketCategory` | Admin-configurable categories used to classify incoming service requests. |
| `TicketComment` | Staff-only internal notes (`IsInternal`) visible to `SupportAgent` and `Administrator` users. |
| `TicketAttachment` | Metadata and stored file references for validated images uploaded to `App_Data/TicketUploads/`. |
| `TicketStatusHistory` | Audit log tracking status transitions over a ticket's lifecycle. |
| `Notification` | User notifications triggered by ticket events and updates. |

### Migration History
1. `CreateIdentitySchema` — Base ASP.NET Core Identity tables
2. `AddTicketCategories` — Ticket categorization support
3. `AddTicketingEntities` — Tickets, comments, attachments, and status history
4. `AddTicketLocation` — Physical location tracking on tickets
5. `AddNotifications` — In-app notification persistence
6. `MakeTicketNumberComputed` — Computed ticket number column
7. `UseGuidTicketNumber` — GUID-based unique ticket number generation

---

## Project Structure

```text
Service-Request-and-Maintenance-Ticketing-System/
├── Bonus Features Report.pdf
├── ER Diagram.pdf
├── Project Documentation.pdf
├── Service Request and Maintenance Ticketing System.sln
└── Service Request and Maintenance Ticketing System/
    ├── App_Data/
    │   └── TicketUploads/    # Private attachment storage (outside wwwroot)
    ├── Areas/
    │   └── Identity/
    ├── Data/
    │   ├── ApplicationDbContext.cs
    │   ├── DbInitializer.cs
    │   └── Migrations/
    ├── Model/
    │   ├── ApplicationUser.cs
    │   ├── Notification.cs
    │   ├── Ticket.cs
    │   ├── TicketAttachment.cs
    │   ├── TicketCategory.cs
    │   ├── TicketComment.cs
    │   └── TicketStatusHistory.cs
    ├── Pages/
    │   ├── Account/          # Login, Logout, Register, Profile, Password, AccessDenied
    │   ├── Admin/            # Tickets, Assign, Users, Reports, Categories (CRUD)
    │   ├── Agent/            # AssignedTickets, UpdateTicket
    │   ├── Notifications/    # Index
    │   ├── Shared/           # _Layout, _LoginPartial, NotificationBell component
    │   ├── Tickets/          # Create, Details, MyRequests
    │   ├── About.cshtml
    │   ├── Contributors.cshtml
    │   ├── Index.cshtml
    │   └── Error.cshtml
    ├── Services/
    │   ├── NotificationService.cs
    │   └── TicketAssignmentService.cs
    ├── ViewComponents/
    │   └── NotificationBellViewComponent.cs
    ├── wwwroot/              # Static assets (Bootstrap, jQuery, site.css, site.js)
    ├── Program.cs
    └── appsettings.json
```

---

## Application Pages

| Module | Pages |
| :--- | :--- |
| **Account** | `Login`, `Register`, `Logout`, `Profile`, `Password` (Change / Forgot / Reset), `AccessDenied` |
| **Tickets (Requester)** | `MyRequests`, `Create`, `Details` |
| **Agent** | `AssignedTickets`, `UpdateTicket` |
| **Admin** | `Tickets`, `Assign`, `Users`, `Reports`, `Categories/Index`, `Categories/Create`, `Categories/Edit` |
| **Notifications** | `Notifications/Index` + Navbar `NotificationBell` View Component |
| **General** | `Index`, `About` / `Contributors`, `Error` |

---

## Getting Started

### Prerequisites

- **.NET 9.0 SDK** (matching `<TargetFramework>net9.0</TargetFramework>` in `Service Request and Maintenance Ticketing System.csproj`)
- **SQL Server** or **SQL Server Express LocalDB**
- **Visual Studio 2022+** (recommended) or the **.NET CLI** with `dotnet-ef` installed

### 1. Clone the Repository

```bash
git clone https://github.com/Eyad-waleed/Service-Request-and-Maintenance-Ticketing-System.git
cd Service-Request-and-Maintenance-Ticketing-System
```

### 2. Configure the Database Connection

Update the connection string inside `Service Request and Maintenance Ticketing System/appsettings.json` (or `appsettings.Development.json`) to point to your local SQL Server / LocalDB instance.

### 3. Apply Migrations & Seed Data

From the project directory (`Service Request and Maintenance Ticketing System/`):

```bash
dotnet ef database update
```

*(Alternatively, run `Update-Database` in Visual Studio's Package Manager Console. Initial roles/data are seeded on startup via `DbInitializer.cs`.)*

### 4. Run the Application

```bash
dotnet run
```

Or open `Service Request and Maintenance Ticketing System.sln` in Visual Studio and press **F5**.

### Demo Accounts (Development Environment Only)

In `Development`, `DbInitializer.cs` automatically seeds roles, starter categories, and three demo accounts (demo accounts are **not** seeded in Production):

| Role | Email | Password |
| :--- | :--- | :--- |
| **Administrator** | `admin@ticketing.local` | `Admin@12345` |
| **SupportAgent** | `agent@ticketing.local` | `Agent@12345` |
| **Requester** | `user@ticketing.local` | `User@12345` |

---

## Contributors

### Team Tracks

- **Master** — Architecture, repository management, integration, and project coordination
  - Eyad Waleed Ali Hassan (`20251701506`) — [@Eyad-waleed](https://github.com/Eyad-waleed)
- **Database** — ER diagram design, SQL Server schema, Entity Framework Core models, and migrations
  - Aley Mohamed Sherif Bassel (`20251701525`)
  - Eyad Waleed Ali Hassan (`20251701506`)
- **Backend** — ASP.NET Core Razor Pages handlers, Identity & roles, assignment & notification services
  - Eyad Waleed Ali Hassan (`20251701506`)
  - Aley Mohamed Sherif Bassel (`20251701525`)
  - Mostafa Ahmed Mostafa Rabie (`20251701536`)
  - Mahmoud Walid Elsayed Elgohary (`20251701533`)
- **Frontend** — Razor views, Bootstrap layouts, responsive dashboards, and client-side validation
  - Ahmed Ayman Fikry Abdelkhalek (`20251701500`)
  - Seif Refat Hassan Al-Dewany (`20251701519`)
  - Eyad Waleed Ali Hassan (`20251701506`)

### Full Team Roster

| # | Full Name | Student ID | Role(s) |
| :---: | :--- | :---: | :--- |
| 1 | **Eyad Waleed Ali Hassan** | `20251701506` | Master, Backend, Database, Frontend |
| 2 | **Aley Mohamed Sherif Bassel** | `20251701525` | Backend, Database |
| 3 | **Mostafa Ahmed Mostafa Rabie** | `20251701536` | Backend |
| 4 | **Mahmoud Walid Elsayed Elgohary** | `20251701533` | Backend |
| 5 | **Ahmed Ayman Fikry Abdelkhalek** | `20251701500` | Frontend |
| 6 | **Seif Refat Hassan Al-Dewany** | `20251701519` | Frontend |

---

## License

Licensed under the [MIT License](LICENSE).
