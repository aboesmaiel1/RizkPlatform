# 🛠️ RizkPlatform — Smart On-Demand Service Marketplace

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?logo=dotnet&logoColor=white)](https://learn.microsoft.com/en-us/aspnet/core/)
[![Entity Framework Core](https://img.shields.io/badge/EF%20Core-10.0.9-512BD4)](https://learn.microsoft.com/en-us/ef/core/)
[![SQL Server](https://img.shields.io/badge/Database-SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/en-us/sql-server)
[![Bootstrap 5](https://img.shields.io/badge/UI-Bootstrap%205-7952B3?logo=bootstrap&logoColor=white)](https://getbootstrap.com/)

**RizkPlatform** is a full-stack, two-sided on-demand home services marketplace built with **ASP.NET Core MVC (.NET 10)**, **Entity Framework Core**, and **SQL Server**. It connects homeowners and customers with **background-verified local service technicians** (plumbing, electrical work, HVAC, carpentry, cleaning, and painting) through transparent competitive bidding, real-time visit lifecycle tracking, a closed-loop digital wallet, automated commission settlement, and a strike-based trust & governance engine.

---

## 📑 Table of Contents

- [Project Overview](#-project-overview)
- [Business Model](#-business-model)
  - [Value Proposition](#1-value-proposition)
  - [Business Model Canvas](#2-business-model-canvas)
  - [Revenue Model & Unit Economics](#3-revenue-model--unit-economics)
  - [Trust, Safety & Governance Mechanics](#4-trust-safety--governance-mechanics)
  - [Growth & Monetization Expansion](#5-growth--monetization-expansion)
- [End-to-End Service Workflow](#-end-to-end-service-workflow)
- [Core Features by Role](#-core-features-by-role)
- [Database Architecture (ERD)](#-database-architecture-erd)
- [Tech Stack & Project Structure](#-tech-stack--project-structure)
- [Getting Started](#-getting-started)
- [Demo Seed Accounts](#-demo-seed-accounts)
- [Future Roadmap](#-future-roadmap)

---

## 🌟 Project Overview

Finding reliable home maintenance technicians often suffers from **opaque pricing**, **lack of background verification**, **no-shows**, and **payment disputes**. **RizkPlatform** solves these problems by introducing a structured, auditable marketplace:

1. **Customers** post service requests under structured categories and receive transparent **Visit Fee** bids from verified technicians.
2. **Providers** undergo mandatory KYC verification (National ID + Criminal Record upload) before operating, compete fairly on visit fees, track visit progress, and submit a **Final Repair Quote** after on-site inspection.
3. **Automated Wallet Settlement** handles payment release upon customer approval—crediting **100% of the visit fee** and **85% of the repair cost** to the provider while automatically retaining a **15% platform commission** with full transaction and audit logs.
4. **Platform Governance** enforces quality through a **3-Strike policy**, algorithmic proposal ranking penalties, and a **30-minute post-quote cancellation grace period**.

---

## 💼 Business Model

### 1. Value Proposition

| Stakeholder | Pain Points Solved | Value Delivered by RizkPlatform |
| :--- | :--- | :--- |
| **Customers (Homeowners & Tenants)** | Unverified strangers entering homes, surprise pricing, unreliable arrival times | Background-checked technicians (National ID + Criminal Record), competitive upfront visit fee bidding, transparent on-site final quote approval, and cashless wallet protection. |
| **Service Providers (Skilled Technicians)** | Inconsistent lead flow, wasted travel without compensation, marketing costs | Steady stream of category-matched local jobs, **100% visit fee protection** (0% commission on travel/inspection), instant digital wallet payouts, and reputation-driven visibility. |
| **Platform Operator** | High disintermediation risk, cash leakage, quality control at scale | Commission-based scalable revenue, closed-loop wallet & offline recharge auditing (tailored for cash/mobile-wallet markets), full audit trails, and automated strike enforcement. |

---

### 2. Business Model Canvas

| Building Block | Details |
| :--- | :--- |
| **Customer Segments** | • **Demand Side:** Urban homeowners, families, tenants, and small offices needing on-demand home maintenance.<br>• **Supply Side:** Independent skilled craftsmen and technicians (Plumbers, Electricians, HVAC specialists, Carpenters, Cleaners, Painters). |
| **Value Propositions** | • Verified trust (mandatory KYC & criminal record screening).<br>• Two-stage fair pricing (upfront Visit Fee bid + post-inspection Final Repair Quote).<br>• Zero commission on visit fees; automated wallet settlement & dispute protection. |
| **Channels** | • Web Application (responsive ASP.NET Core MVC portal for Customers, Providers, and Admins).<br>• Direct social media acquisition, local neighborhood partnerships, and technician referral programs. |
| **Customer Relationships** | • Self-service dashboards with real-time in-app notifications (`NotificationBell`).<br>• Quality governance via 3-strike policy, review/rating system, and 30-minute cancellation grace period.<br>• Admin-backed verification & offline wallet support. |
| **Revenue Streams** | • **Primary:** **15% transactional commission** on every completed job's `FinalQuote` (repair cost).<br>• **Secondary (Planned):** Promoted/featured provider bids, monthly Pro subscriptions (reduced commission tier), and B2B facility maintenance contracts. |
| **Key Resources** | • Verified network of skilled technicians with KYC profiles.<br>• Proprietary matching, bidding, wallet ledger, and strike-ranking engine.<br>• Transaction & Admin Audit logging infrastructure. |
| **Key Activities** | • Technician onboarding, document auditing, and identity verification.<br>• Marketplace liquidity management (matching supply & demand per category/location).<br>• Wallet reconciliation (approving offline recharge requests) and dispute/strike governance. |
| **Key Partnerships** | • Local payment & mobile wallet channels (e.g., InstaPay, Vodafone Cash, bank transfers for offline wallet recharges).<br>• Hardware/spare-parts suppliers & vocational training centers for technician acquisition.<br>• Real estate compounds and property management companies. |
| **Cost Structure** | • Cloud hosting & SQL Server database infrastructure.<br>• Verification & operations team (KYC review, offline recharge reconciliation, dispute handling).<br>• Customer & provider acquisition marketing and platform engineering maintenance. |

---

### 3. Revenue Model & Unit Economics

RizkPlatform uses a **Fair Split Marketplace Commission Model** designed to maximize technician retention while capturing healthy platform margins:

- **Visit / Inspection Fee (`VisitFee`):** Set by the provider during bidding. **100% goes to the Provider** (`0%` platform fee) to guarantee fair travel compensation.
- **Final Repair Cost (`FinalQuote`):** Submitted by the provider after arriving on-site and inspecting the issue.
  - **Platform Commission:** **`15%`** of `FinalQuote` (retained automatically and recorded in `AuditLogs`).
  - **Provider Net Repair Earnings:** **`85%`** of `FinalQuote`.

#### Settlement Formula

$$\text{Customer Total Paid} = \text{VisitFee} + \text{FinalQuote}$$

$$\text{Platform Revenue (Commission)} = 0.15 \times \text{FinalQuote}$$

$$\text{Provider Net Payout} = \text{VisitFee} + (0.85 \times \text{FinalQuote})$$

#### Worked Transaction Example

| Line Item | Amount | Recipient / Ledger Impact |
| :--- | :---: | :--- |
| Upfront Visit Fee (Bid) | `$20.00` | `100%` → Provider Wallet (`+$20.00`) |
| On-Site Final Repair Quote | `$200.00` | Split `85%` Provider / `15%` Platform |
| **Total Deducted from Customer Wallet** | **`$220.00`** | Logged in `TransactionLogs` (`Transfer`) |
| **Provider Total Credited Earnings** | **`$190.00`** | `$20.00` + `$170.00` (`TransactionLogs`) |
| **RizkPlatform Net Commission (15%)** | **`$30.00`** | Retained & logged in `AuditLogs` |

#### Closed-Loop Wallet & Offline Recharge Flow
To serve markets where traditional credit card penetration is low, RizkPlatform includes an **Offline Wallet Recharge** workflow:
1. Providers submit a `RechargeRequest` with the transfer amount and external payment `ReferenceNumber` (e.g., bank transfer, mobile wallet, or cash deposit receipt).
2. Admins verify the reference and either **Approve** (instantly crediting `Wallet.AvailableBalance` and creating a `Recharge` transaction log) or **Reject** the request—with every action permanently recorded in `AuditLogs`.

---

### 4. Trust, Safety & Governance Mechanics

Trust is the core defensible moat of a home-services marketplace. RizkPlatform enforces it directly in application logic:

- **Mandatory Provider KYC Gate:** Every technician must upload a **National ID Card** and a **Criminal Record Certificate** upon registration. Accounts remain unverified (`IsVerified = false`) until explicitly approved by an Administrator; rejected applications are purged to maintain database hygiene.
- **3-Strike Policy & Algorithmic Ranking Penalty:**
  - Admins can issue documented `Strikes` against providers for misconduct, no-shows, or quality violations.
  - Each strike reduces the provider's bid visibility score in customer proposal lists:
    $$\text{Visibility Score} = 1.0 - (\text{StrikesCount} \times 0.10)$$
  - Upon reaching **3 strikes**, the provider's account is **automatically and permanently banned** (`IsBanned => StrikesCount >= 3`) and blocked from signing in.
- **30-Minute Cancellation Grace Period:** Once a provider arrives and submits a `FinalQuote`, both parties have a **30-minute window** (`FinalQuoteSubmittedAt`) to cancel the visit and reopen the request for bidding. After 30 minutes, unilateral cancellation is blocked to protect committed labor and prevent off-platform bypass.

---

### 5. Growth & Monetization Expansion

As marketplace liquidity scales, the business model naturally extends into higher-margin layers:
1. **Provider Pro Subscriptions:** Monthly plans offering lower commission tiers (e.g., `10%` instead of `15%`), verified "Top Pro" badges, and priority lead notifications.
2. **Promoted Bids / Sponsored Placement:** Verified zero-strike providers can boost visibility within high-demand categories.
3. **B2B & Residential Compound Contracts:** Recurring facility maintenance agreements with property managers and commercial offices.
4. **Spare-Parts Affiliate & Warranty Add-Ons:** Partnering with local hardware distributors and offering optional 30-day repair warranties for a small surcharge.

---

## 🔄 End-to-End Service Workflow

```mermaid
flowchart TD
    A[Customer Posts Service Request<br/>Status: Open_For_Bidding] --> B[Verified Providers in Category<br/>Submit Visit Fee Proposals]
    B --> C[Proposals Ranked by<br/>Strike Visibility Score]
    C --> D[Customer Accepts a Proposal<br/>Other Bids Auto-Rejected]
    D --> E[Visit Created: Pending<br/>Request: Provider_Assigned]
    E --> F[Provider Updates Status:<br/>On_The_Way -> Arrived]
    F --> G[Provider Submits Final Repair Quote<br/>Customer Notified via NotificationBell]
    G --> H{Customer Decision}
    H -->|Cancel within 30 min| I[Visit Cancelled<br/>Request Reopened for Bidding]
    H -->|Approve Final Quote| J[Wallet Balance Check<br/>Deduct VisitFee + FinalQuote]
    J --> K[Credit Provider Wallet:<br/>100% VisitFee + 85% FinalQuote]
    K --> L[Retain 15% Platform Commission<br/>Log Transactions & Audit Trail]
    L --> M[Visit & Request Marked Completed]
```

---

## ✨ Core Features by Role

### 👤 Customer Portal (`/Customer`)
- **Wallet Management:** View available/frozen balances and top up funds (with instant demo top-up & full transaction logging).
- **Service Request Creation:** Publish detailed requests by category and location.
- **Smart Proposal Comparison:** Review incoming provider bids automatically ranked by reliability (`1.0 - StrikesCount × 0.1`).
- **One-Click Bid Acceptance:** Assigns the selected provider, rejects competing proposals, and initializes a tracked `Visit`.
- **Final Quote Review & Settlement:** Receive notifications when a final repair quote arrives, approve payment securely from the wallet, or cancel within the 30-minute grace period.

### 🔧 Service Provider Portal (`/Provider`)
- **KYC Onboarding:** Register with bio, years of experience, service category, National ID card image, and criminal record upload (`/wwwroot/uploads/providers`).
- **Category-Matched Job Feed:** Browse open requests strictly matching the provider's specialty (excluding already-bid requests).
- **Competitive Bidding:** Submit custom upfront `VisitFee` proposals and monitor pending bids.
- **Live Visit Execution:** Transition active jobs through `Pending` → `On The Way` → `Arrived`, submit the on-site `FinalQuote`, or cancel within policy limits.
- **Offline Wallet Recharges:** Submit recharge requests with payment reference numbers and track approval history.

### 🛡️ Admin Control Panel (`/Admin`)
- **Platform KPI Overview:** Live metrics for total customers, total providers, verified providers, and completed jobs.
- **Provider KYC Verification Queue:** Review submitted provider documents and approve or reject applications.
- **Offline Recharge Auditing:** Approve or reject provider recharge requests with automatic wallet crediting.
- **Strike & Ban Management:** Issue documented strikes against verified providers, automatically enforcing the 3-strike permanent suspension rule.
- **Full Transparency Logs:** Inspect the latest 30 `TransactionLogs` and `AuditLogs` (including every commission settlement, verification decision, recharge approval, and strike).

### 🔔 Cross-Cutting Capabilities
- **Role-Based Cookie Authentication:** Separate login/registration flows and `[Authorize(Roles = ...)]` protection for `Customer`, `Provider`, and `Admin`.
- **Real-Time Notification Bell:** Reusable `NotificationBellViewComponent` displaying recent alerts with one-click mark-all-as-read support.

---

## 🗄️ Database Architecture (ERD)

RizkPlatform models **13 relational entities** in SQL Server via Entity Framework Core Fluent API (`ApplicationDbContext.cs`):

```mermaid
erDiagram
    User ||--o| Wallet : owns
    User ||--o| ProviderProfile : has
    User ||--o{ ServiceRequest : creates
    User ||--o{ Proposal : submits
    User ||--o{ Strike : receives
    User ||--o{ Notification : receives
    User ||--o{ AuditLog : executes

    Category ||--o{ ProviderProfile : classifies
    Category ||--o{ ServiceRequest : categorizes

    ServiceRequest ||--o{ Proposal : receives
    ServiceRequest ||--o{ Visit : tracks

    Proposal ||--o| Visit : generates
    Visit ||--o| Review : receives

    Wallet ||--o{ TransactionLog : records
    Wallet ||--o{ RechargeRequest : requests
```

---

## 🧰 Tech Stack & Project Structure

### Tech Stack

| Layer | Technology |
| :--- | :--- |
| **Framework** | ASP.NET Core MVC (`.NET 10.0`) |
| **Language** | C# (Nullable Reference Types & Implicit Usings enabled) |
| **ORM & Migrations** | Entity Framework Core `10.0.9` (`SqlServer` & `Design`) |
| **Database** | Microsoft SQL Server |
| **Authentication** | Cookie Authentication (`CookieAuthenticationDefaults`) + Role Claims |
| **Frontend & UI** | Razor Views (`.cshtml`), Bootstrap 5, Bootstrap Icons, jQuery, Custom CSS (`Inter` & `Outfit` typography) |

### Project Structure

```text
RizkPlatform/
├── Controllers/
│   ├── AdminController.cs         # KYC verification, recharge approvals, strikes & logs
│   ├── AuthController.cs          # Login, Customer/Provider registration & file uploads
│   ├── CustomerController.cs      # Requests, bid ranking/acceptance, 85/15 settlement
│   ├── HomeController.cs          # Landing page & notification read actions
│   └── ProviderController.cs      # Job feed, bidding, visit tracking, quotes & recharges
├── Data/
│   ├── ApplicationDbContext.cs    # 13 DbSets, Fluent API relationships & initial seed data
│   ├── DbInitializer.cs           # Startup seeding for categories & default Admin account
│   └── DesignFileContextFactory.cs
├── Migrations/                    # EF Core database migrations
├── Models/                        # Domain entities & status enums (14 files)
├── ViewComponents/
│   └── NotificationBellViewComponent.cs
├── Views/
│   ├── Admin/                     # Admin Control Panel view
│   ├── Auth/                      # Login, RegisterCustomer, RegisterProvider views
│   ├── Customer/                  # Customer Dashboard view
│   ├── Home/                      # Landing & Privacy views
│   ├── Provider/                  # Provider Dashboard view
│   └── Shared/                    # Layout, Validation scripts & NotificationBell UI
├── wwwroot/                       # Static assets (CSS, JS, Bootstrap, provider uploads)
├── Program.cs                     # DI container, auth pipeline, routing & DB seeding
└── RizkPlatform.csproj
```

---

## 🚀 Getting Started

### Prerequisites

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Microsoft SQL Server (SQL Server Express, LocalDB, or remote SQL Server instance)
- EF Core CLI tool (optional, for running migrations):
  ```bash
  dotnet tool install --global dotnet-ef
  ```

### Installation & Local Run

1. **Clone the repository**
   ```bash
   git clone https://github.com/aboesmaiel1/RizkPlatform.git
   cd RizkPlatform
   ```

2. **Configure the database connection**

   Update `ConnectionStrings:DefaultConnection` in `appsettings.json` (or `appsettings.Development.json`) with your SQL Server instance:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=RizkPlatformDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;"
     }
   }
   ```

3. **Apply EF Core migrations**
   ```bash
   dotnet ef database update
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```

5. **Open in your browser**

   Navigate to the local HTTPS/HTTP URL printed in the terminal (e.g., `https://localhost:5001` or `http://localhost:5000`). On first launch, `DbInitializer.Seed()` automatically ensures the default categories and administrator account exist.

---

## 🧪 Demo Seed Accounts

The database migrations and startup initializer seed demo accounts for testing all three user journeys out of the box:

| Role | Full Name | Phone (Login) | Password | Status / Notes |
| :--- | :--- | :--- | :--- | :--- |
| **Admin** | System Administrator | `0000000000` | `admin123` | Full Admin Control Panel access |
| **Customer** | Sarah Connor | `1111111111` | `customer123` | Starting wallet: `$500.00` |
| **Customer** | John Connor | `2222222222` | `customer123` | Starting wallet: `$150.00` |
| **Provider** | Mario Bros | `4444444444` | `provider123` | Verified · Plumbing (`10 yrs` exp) |
| **Provider** | Nikola Tesla | `5555555555` | `provider123` | Verified · Electrical Work (`15 yrs` exp) |
| **Provider** | Bob Builder | `6666666666` | `provider123` | Pending Admin KYC Verification · Carpentry |

> ⚠️ **Security Note:** Demo passwords and plaintext credential comparisons are used solely for graduation-project prototyping and local demonstration. Production deployment requires password hashing (e.g., ASP.NET Core Identity / BCrypt) and environment-managed secrets.

---

## 🗺️ Future Roadmap

- [ ] **ASP.NET Core Identity & Password Hashing:** Upgrade authentication with salted password hashing, SMS/OTP phone verification, and account lockout policies.
- [ ] **Customer Reviews & Ratings UI:** Expose the existing `Review` entity (`1–5` star ratings & comments) on completed visits to further enrich provider ranking.
- [ ] **Escrow / Frozen Balance Enforcement:** Utilize `Wallet.FrozenBalance` to lock the `VisitFee` automatically when a customer accepts a proposal.
- [ ] **Geolocation Distance Matching:** Leverage stored `Latitude` and `Longitude` coordinates (Haversine formula / maps integration) to filter and sort nearby technicians.
- [ ] **Real-Time Updates with SignalR:** Live chat, instant bid alerts, and real-time technician arrival tracking.
- [ ] **Online Payment Gateway Integration:** Connect local payment gateways (Paymob / Fawry / Stripe) alongside the offline recharge system.

---

<p align="center">
  Built with ❤️ as a Graduation Project — <strong>RizkPlatform</strong> © 2026
</p>
