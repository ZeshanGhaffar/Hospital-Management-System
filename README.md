# 🏥 Enterprise Hospital Management System (HMS)

An end-to-end, N-Tier Hospital Management System built with **ASP.NET Core (.NET 8) MVC**, **RESTful Web API**, **Entity Framework Core**, and **SQL Server**. Designed to automate clinical, administrative, and financial workflows across hospital departments.

---

## 🏗️ N-Tier Solution Architecture

- **`HospMSmvc` (Presentation Layer):** ASP.NET Core MVC web application using Razor Views, AdminLTE UI, encrypted Cookie/Claims authentication, and `IHttpClientFactory` for API communication.
- **`JwtAuth` (Backend API Layer):** RESTful Web API handling business logic, Entity Framework Core data access, JWT Bearer token generation, and user login audit trails.
- **`Hospital.Shared` (Shared Contracts Layer):** Shared DTOs, ViewModels, and domain models ensuring clean decoupling between frontend and backend.

---

## 🚀 Key Features & Modules

- **Clinical & Departmental Operations:** Reception & OPD Appointments, Doctor Consultation Desk, Nurse Station, IPD & Surgical/OT Management, Emergency/ER Desk, Pharmacy, Pathology/Lab, Radiology, Inventory & SCM, Blood Bank, and HR & Payroll.
- **Consolidated Charge Capture & Insurance Settlement:** Aggregates multi-department patient charges into a unified billing queue, supports pre-authorized/manual Insurance & TPA deductions (`InsuranceAdjustment`), enforces invoice locking once marked `Billed`, and supports thermal receipt printing.
- **Role-Based Access Control (RBAC):** Dedicated portals and dashboard redirection for **Admin**, **Doctor**, **Nurse**, **Receptionist**, and **Patient Portal** users.
- **Operations Dashboard:** Real-time KPI tracking for Today's OPD Visits, Net Billed Revenue, Pending Charge Queue, and Insurance Adjustments.

---

## 🛠️ Tech Stack

- **Backend:** C#, ASP.NET Core (.NET 8), Web API, Entity Framework Core
- **Frontend:** ASP.NET Core MVC, Razor Views, HTML5, CSS3, JavaScript, Bootstrap / AdminLTE
- **Database:** Microsoft SQL Server
- **Security:** JWT Bearer Authentication, Cookie Authentication, Role-Based Authorization, Password Hashing & Audit Logging
