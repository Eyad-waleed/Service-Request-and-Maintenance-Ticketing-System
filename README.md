# Service Request and Maintenance Ticketing System

A role-based **ASP.NET Core Razor Pages** web application designed to streamline how maintenance issues and service requests are submitted, assigned, tracked, and resolved. The platform connects **Requesters**, **Maintenance Agents**, and **Administrators** in a single workflow with location and category tagging, file attachments, comments, full status audit trails, and real-time in-app notifications.

---

## Table of Contents

- [Key Features](#key-features)
- [User Roles & Workflows](#user-roles--workflows)
- [Tech Stack](#tech-stack)
- [Database Schema & Entities](#database-schema--entities)
- [Project Structure](#project-structure)
- [Application Pages](#application-pages)
- [Getting Started](#getting-started)
- [Contributors](#contributors)

---

## Key Features

- **End-to-End Ticket Lifecycle:** Create service requests, assign them to agents, update progress, and track every transition automatically via `TicketStatusHistory`.
- **Category & Location Tagging:** Classify issues under admin-managed categories (`TicketCategory`) with explicit physical location details for faster dispatch.
- **Collaboration & File Uploads:** Communicate directly inside tickets using threaded comments (`TicketComment`) and attach supporting photos or documents (`TicketAttachment`).
- **In-App Notification System:** Powered by `NotificationService`, a navbar **Notification Bell** (`NotificationBellViewComponent`), and a dedicated **Notifications** page.
- **Role-Based Access Control (RBAC):** Built on **ASP.NET Core Identity** with a custom `ApplicationUser`, account management pages, and custom `AccessDenied` handling.
- **Admin Oversight & Reporting:** Centralized ticket queue, agent assignment workflow, category management (CRUD), user administration, and an operational reports dashboard.

---

## User Roles & Workflows

### Requesters (End Users)
- Register, sign in, and update personal profile details.
- Submit new maintenance/service tickets with a category, location, description, and file attachments.
- Track personal submissions from the **My Requests** dashboard.
- View full ticket details, comment on updates, and follow status history.

### Maintenance / Support Agents
- Access a dedicated **Assigned Tickets** queue displaying tasks routed to them.
- Review issue locations, descriptions, and attachments.
- Update ticket statuses and log progress via the **Update Ticket** page.

### Administrators
- Monitor all tickets across the platform from the **Admin Tickets** dashboard.
- Assign incoming tickets to available agents.
- Create, view, and edit ticket categories.
- Manage user accounts and roles.
- Review operational metrics via the **Reports** page.

---

## Tech Stack

| Layer | Technologies |
| :--- | :--- |
| **Framework** | ASP.NET Core Razor Pages, View Components |
| **Language** | C# |
| **Database & ORM** | SQL Server, Entity Framework Core (Code-First Migrations + `DbInitializer`) |
| **Authentication** | ASP.NET Core Identity (`ApplicationUser`) |
| **Frontend** | Bootstrap 5, jQuery, jQuery Validation (Unobtrusive), Custom CSS/JS |

---

## Database Schema & Entities

A visual entity-relationship diagram is included in the repository root: [`ER Diagram.pdf`](./ER%20Diagram.pdf).

### Core Models

| Entity | Description |
| :--- | :--- |
| `ApplicationUser` | Extends `IdentityUser` with application-specific user profile attributes. |
| `Ticket` | Core service/maintenance request record including category, location, requester, assignee, and status. |
| `TicketCategory` | Admin-configurable categories used to classify incoming service requests. |
| `TicketComment` | User, agent, and admin comments associated with a ticket. |
| `TicketAttachment` | Metadata and references for files uploaded to a ticket. |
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
├── ER Diagram.pdf
├── Project Documentation.pdf
├── Service Request and Maintenance Ticketing System.sln
└── Service Request and Maintenance Ticketing System/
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
    │   ├── Account/          # Login, Logout, Register, Profile, AccessDenied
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
| **Account** | `Login`, `Register`, `Logout`, `Profile`, `AccessDenied` |
| **Tickets (Requester)** | `MyRequests`, `Create`, `Details` |
| **Agent** | `AssignedTickets`, `UpdateTicket` |
| **Admin** | `Tickets`, `Assign`, `Users`, `Reports`, `Categories/Index`, `Categories/Create`, `Categories/Edit` |
| **Notifications** | `Notifications/Index` + Navbar `NotificationBell` View Component |
| **General** | `Index`, `About` / `Contributors`, `Error` |

---

## Getting Started

### Prerequisites

- **.NET SDK** matching the target framework specified in `Service Request and Maintenance Ticketing System.csproj`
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

---

## Contributors

### Team Tracks

- **Master** — Architecture, repository management, integration, and project coordination
  - Eyad Waleed Ali Hassan (`20251701506`) — `eyadwaleed14061977@gmail.com`
- **Database** — ER diagram design, SQL Server schema, Entity Framework Core models, and migrations
  - Aley Mohamed Sherif Bassel (`20251701525`)
  - Eyad Waleed Ali Hassan (`20251701506`)
- **Backend** — ASP.NET Core Razor Pages handlers, Identity & roles, DTOs, and notification services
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
| 4 | **Mahmoud Walid Mohamed Elgohary** | `20251701533` | Backend |
| 5 | **Ahmed Ayman Fikry Abdelkhalek** | `20251701500` | Frontend |
| 6 | **Seif Refat Hassan Al-Dewany** | `20251701519` | Frontend |
