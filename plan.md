# H2BIG — Web MVC Implementation Plan
### Advanced Water Management & Automated Container Ledger System

---

## 🛠️ Technology Stack
- **Language:** C# (.NET 8.0+)
- **Architecture:** ASP.NET Core MVC (Model-View-Controller)
- **Database:** MySQL (XAMPP / Docker)
- **ORM:** Entity Framework Core (`Pomelo.EntityFrameworkCore.MySql`)
- **UI Framework:** Bootstrap 5 + Razor Views
- **Security:** ASP.NET Core Identity (Roles: Admin, Staff, Rider)
- **Design:** Hydration Blue (#005FB8)
- **Version Control:** Git / GitHub

---

## Phase 0 — Database Foundation (MySQL)
**Goal:** Setup the complete DB schema in phpMyAdmin.

### 1. Create Database
- Name: `h2big_db`

### 2. Core Tables (SQL Script)
```sql
-- Master Data
CREATE TABLE users (
    id INT PRIMARY KEY AUTO_INCREMENT,
    username VARCHAR(50) UNIQUE NOT NULL,
    password_hash VARCHAR(255) NOT NULL,
    role ENUM('admin', 'staff', 'rider') DEFAULT 'staff',
    is_active TINYINT(1) DEFAULT 1,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE customers (
    id INT PRIMARY KEY AUTO_INCREMENT,
    full_name VARCHAR(100) NOT NULL,
    contact_no VARCHAR(15),
    address TEXT,
    bottle_debt INT DEFAULT 0
);

CREATE TABLE products (
    id INT PRIMARY KEY AUTO_INCREMENT,
    name VARCHAR(100) NOT NULL,
    price DECIMAL(10,2) NOT NULL,
    stock_qty INT DEFAULT 0,
    is_active TINYINT(1) DEFAULT 1
);

-- Transaction Data
CREATE TABLE transactions (
    id INT PRIMARY KEY AUTO_INCREMENT,
    customer_id INT,
    rider_id INT NULL,
    total_amount DECIMAL(10,2),
    status ENUM('pending', 'completed', 'cancelled') DEFAULT 'pending',
    type ENUM('walk-in', 'delivery') DEFAULT 'walk-in',
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (customer_id) REFERENCES customers(id),
    FOREIGN KEY (rider_id) REFERENCES users(id)
);

-- Container Ledger Data
CREATE TABLE bottle_ledger (
    id INT PRIMARY KEY AUTO_INCREMENT,
    customer_id INT,
    transaction_id INT,
    bottles_out INT DEFAULT 0,
    bottles_in INT DEFAULT 0,
    recorded_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (customer_id) REFERENCES customers(id),
    FOREIGN KEY (transaction_id) REFERENCES transactions(id)
);
```

---

## Phase 1 — Project Scaffold & Auth
**Goal:** Setup ASP.NET Core MVC architecture and Authentication.

### 1. Project Creation
- `dotnet new mvc -n H2BIG.Web`
- Install NuGet: `Pomelo.EntityFrameworkCore.MySql`, `Microsoft.EntityFrameworkCore.Design`.

### 2. Folder Structure
- `/Models` (EF Core Entities)
- `/Data` (ApplicationDbContext)
- `/Controllers` (Business Logic)
- `/Views` (Razor Views)
- `/wwwroot` (Static Assets)

### 3. Database Context (`Data/ApplicationDbContext.cs`)
- Register Entities and configure MySQL connection string in `appsettings.json`.

### 4. Authentication & Authorization
- Implement Login/Logout using Cookie Authentication.
- Use `[Authorize(Roles = "Admin")]` for access control.

---

## Phase 2 — Staff Operating Model (Front-Desk Web Portal)
**Goal:** Implement the primary sales and customer management interface.

- [ ] **Customer Management:** 
  - `CustomersController`: Index (Search/Filter), Create, Edit.
  - View: Data table with search bar and "Add Customer" modal.
- [ ] **Sales Execution (POS):**
  - `SalesController`: Checkout interface for walk-in sales.
  - Logic: Updates product stock and `bottle_debt` in a single transaction.
  - View: Generates a web-viewable/printable receipt.
- [ ] **Bottle Tracking:**
  - `LedgerController`: View customer container history and current debt.
- [ ] **Delivery Delegation:**
  - Staff dashboard to assign pending orders to Riders via dropdown.

---

## Phase 3 — Rider Operating Model (Mobile-Friendly Web Views)
**Goal:** A responsive interface for Riders to use on their mobile devices.

- [ ] **Rider Dashboard:** 
  - Filtered view of assigned transactions (`RiderId == CurrentUserId`).
  - "Get Directions" links (Google Maps integration via address).
- [ ] **Check-out / Check-in Flow:**
  - Rider confirms departure (status: `Out for Delivery`).
  - Rider records delivery result: Bottles collected, Cash received.
- [ ] **Remittance Verification:**
  - Order stays in `Rider_Pending` status until Staff clicks "Verify" on the Staff dashboard.

---

## Phase 4 — Admin Operating Model (Management & Audit Dashboard)
**Goal:** Global oversight and system configuration.

- [ ] **Inventory Management:** 
  - CRUD for Products, stock adjustment logs.
- [ ] **User Administration:**
  - Manage Staff and Rider accounts, reset passwords, change roles.
- [ ] **Reports & Analytics:**
  - Dashboard with charts (Sales trends, P&L, Debt aging).
  - Export to PDF/Excel (using `ClosedXML` or similar).
- [ ] **Audit Logs:**
  - Global view of all state-changing actions (who did what and when).

---

## Phase 5 — UI/UX & Polish
- [ ] **Theme:** Implement "Hydration Blue" using Bootstrap variables.
- [ ] **Responsiveness:** Ensure the POS works on tablets and Rider views work on mobile phones.
- [ ] **Validation:** Client-side (jQuery Validation) and Server-side (ModelState) checks.
- [ ] **Automation:** Background jobs (optional) for daily debt notifications.

---

## Definition of Done (Web Acceptance Criteria)

### Phase 1 — Scaffold & Auth
- [ ] Application launches and connects to MySQL.
- [ ] Users can login and are redirected based on their role.

### Phase 2 — Staff Workflow
- [ ] Staff can create a customer and process a sale in < 30 seconds.
- [ ] `bottle_ledger` correctly records +/- changes.

### Phase 3 — Rider Workflow
- [ ] Interface is usable on a smartphone screen.
- [ ] Cash/Empty bottle data persists correctly to the database.

### Phase 4 — Admin Workflow
- [ ] Admin can see the total Profit & Loss for the month.
- [ ] Audit logs capture every transaction update.

### Phase 5 — Final Polish
- [ ] Site is secured with HTTPS (development/production).
- [ ] Consistent look and feel across all 3 user roles.

