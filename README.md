<div align="center">

# PP-ERP

**Mini ERP for small businesses — Purchasing, Inventory (FIFO) and Master Data**
**ระบบ ERP ขนาดเล็กสำหรับธุรกิจ SME — จัดซื้อ, คลังสินค้าแบบ FIFO และข้อมูลหลัก**

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![Blazor](https://img.shields.io/badge/Blazor-Server-512BD4?logo=blazor)](https://blazor.net/)
[![EF Core](https://img.shields.io/badge/EF%20Core-9.0-512BD4)](https://learn.microsoft.com/ef/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-Express-CC2927?logo=microsoftsqlserver)](https://www.microsoft.com/sql-server)
[![JWT](https://img.shields.io/badge/Auth-JWT-000000?logo=jsonwebtokens)](https://jwt.io/)

[English](#english) · [ภาษาไทย](#ภาษาไทย)

</div>

<!--
  Screenshots: put images in docs/screenshots/ and uncomment, e.g.
  ![Dashboard](docs/screenshots/dashboard.png)
  ![Purchase Order](docs/screenshots/purchase-order.png)
  ![Stock Card](docs/screenshots/stock-card.png)
-->

---

# English

## Overview

PP-ERP is a full-stack ERP system built with **.NET 8** and **Clean Architecture**. It covers the day-to-day back office of a small multi-branch business: master data, a complete purchasing flow (PR → PO → GR) with approvals, and real-time inventory costed by **FIFO**.

It is made of a **REST API** (ASP.NET Core + MediatR) and a **Blazor Server** web app (Syncfusion) that talk over HTTP with JWT authentication. The UI is in Thai.

## Features

| Module | What it does |
|---|---|
| **Authentication** | JWT login, PBKDF2 password hashing (ASP.NET Identity hasher), legacy plain-text passwords upgraded on first login |
| **Role & Permission** | Roles with a permission matrix (`{MODULE}.{ACTION}`, e.g. `PO.APPROVE`), system-admin role, `[RequirePermission]` attribute on API actions |
| **Organization** | Companies (with logo upload to Azure Blob Storage, auto-resized) and branches; users work in a selected company/branch context |
| **Master Data** | Vendors, customers, products, units of measure, payment terms — unique codes, active/inactive, delete blocked while in use (409) |
| **Purchasing** | Purchase Request → Purchase Order → Goods Receipt. Create a PO from a PR and a GR from a PO, partial quantities, remaining-qty checks, VAT and header discount, status flow `DRAFT → APPROVED → CLOSED / CANCELLED`, auto-close when fully ordered/received |
| **Inventory (FIFO)** | Approving a GR posts stock; cancelling unposts it. Real-time FIFO cost layers, backdated documents re-cost later movements, stock can never go negative on any date. Stock balance, stock card (movements + running balance + cost allocations) and stock adjustments (opening balance / write-off) |
| **Document Numbering** | Configurable running numbers per document type and branch: format tokens (`{PREFIX}{YY}{MM}-{RUNNING}`, Buddhist-era years, …), reset monthly/yearly/never, several formats per type, concurrency-safe counter |
| **Dashboard** | Summary cards for the current data |

## Tech Stack

| Layer | Technology |
|---|---|
| Language | C# 12 / .NET 8 |
| Frontend | Blazor Server, Syncfusion Blazor 26 (Bootstrap 5 theme) |
| Backend | ASP.NET Core Web API, Swagger |
| Application | MediatR 13 (CQRS) |
| Data | Entity Framework Core 9, SQL Server |
| Auth | JWT Bearer, ASP.NET Identity password hasher |
| Files | Azure Blob Storage, SixLabors.ImageSharp |

## Architecture

```
┌──────────────────────────────────────────────┐
│  Presentation                                │
│   PP-ERP.API  – REST API, JWT, Swagger       │
│   PP-ERP.WEB  – Blazor Server, Syncfusion    │
├──────────────────────────────────────────────┤
│  Infrastructure                              │
│   EF Core, repositories, Unit of Work,       │
│   FIFO inventory service, document numbers,  │
│   password hashing, JWT, Azure Blob          │
├──────────────────────────────────────────────┤
│  Application                                 │
│   MediatR commands/queries, business rules   │
│  DTO                                         │
│   Shared request/response models, catalogs   │
├──────────────────────────────────────────────┤
│  Domain                                      │
│   Entities only                              │
└──────────────────────────────────────────────┘
```

```
Domain ← Application ← Infrastructure ← API
                 DTO ← WEB  (calls the API over HTTP, no direct reference)
```

Design notes:

- **CQRS with MediatR** — one folder per operation (`QueryGetAll…`, `CommandCreate…`, …).
- **Generic repository + Unit of Work** with transactions; stock posting and document numbers run inside one transaction and use SQL Server application locks (`sp_getapplock`) / row locks so concurrent approvals stay consistent.
- **Soft delete** everywhere (`IS_DELETE`), filtered unique indexes so codes can be reused after delete.
- **Audit fields** on every table (`CREATED_BY_ID`, `CREATED_DATE`, `LAST_UPDATE_ID`, `LAST_UPDATE_DATE`, `ROW_UN`), filled from the logged-in user.
- **Shared DTO project** — totals, permission catalog and document-number formatter are used by both API and WEB, so the preview in the browser matches the server.
- **Errors** — validation returns 400 and business conflicts (duplicate code, negative stock, document still referenced) return 409 with a readable message.

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download) (or newer SDK with the .NET 8 runtime)
- SQL Server / SQL Server Express (default instance name `localhost\SQLEXPRESS`)
- `dotnet-ef`: `dotnet tool install --global dotnet-ef --version 9.0.9`
- Optional: Syncfusion license key (v26) to remove the trial banner, Azure Storage account for logo upload

### 1. Clone

```bash
git clone https://github.com/pannxthorn/PP-ERP.git
cd PP-ERP
```

### 2. Configure

The connection string is in `PP-ERP.API/appsettings.json`. Change it if your SQL Server instance is different.

Secrets are **not** stored in the repository. Use user-secrets (or environment variables):

```bash
# API – required outside Development (Development uses a dev-only key from appsettings.Development.json)
dotnet user-secrets set "Jwt:Key" "<random string, at least 32 characters>" --project PP-ERP.API

# API – optional, needed only for company logo upload
dotnet user-secrets set "AzureStorage:ConnectionString" "<azure storage connection string>" --project PP-ERP.API

# WEB – optional, Syncfusion v26 license key
dotnet user-secrets set "Syncfusion:LicenseKey" "<license key>" --project PP-ERP.WEB
```

### 3. Create the database

```bash
dotnet ef database update --project PP-ERP.Infrastructure --startup-project PP-ERP.API
```

This creates all tables and seeds the `ADMIN` role and document statuses.

### 4. Create the first user

There is no sign-up page. Insert the first user with SQL (SSMS or `sqlcmd -I`). The password is stored as plain text here and is **hashed automatically on the first login**:

```sql
INSERT INTO SYS_USER (USERNAME, PASSWORD, IS_ACTIVE, IS_DELETE,
                      CREATED_BY_ID, CREATED_DATE, LAST_UPDATE_ID, LAST_UPDATE_DATE)
VALUES ('admin', 'ChangeMe!123', 1, 0, 0, GETDATE(), 0, GETDATE());

-- give the user the seeded ADMIN role (all permissions)
INSERT INTO USER_ROLE (USER_ID, ROLE_ID, IS_ACTIVE, IS_DELETE,
                       CREATED_BY_ID, CREATED_DATE, LAST_UPDATE_ID, LAST_UPDATE_DATE)
VALUES (SCOPE_IDENTITY(), 1, 1, 0, 0, GETDATE(), 0, GETDATE());
```

Then log in and create a company, a branch, and more users from the web app.

### 5. Run

Start the API first, then the web app (two terminals, or "Multiple startup projects" in Visual Studio):

```bash
dotnet run --project PP-ERP.API --launch-profile https   # https://localhost:7260/swagger
dotnet run --project PP-ERP.WEB --launch-profile https   # https://localhost:7276
```

> Permission checks are off by default. Set `Permission:Enforce` to `true` in the API configuration to enforce roles.

## API

All endpoints except `POST /api/auth/login` need `Authorization: Bearer <token>`. Request and response bodies are the DTOs themselves (no wrapper). The full list is in Swagger.

| Area | Endpoints |
|---|---|
| Auth | `POST /api/auth/login` |
| Permission | `GET /api/permission`, `GET /api/permission/me`, `GET /api/permission/user/{id}` |
| CRUD | `/api/company`, `/api/branch`, `/api/user`, `/api/role`, `/api/vendor`, `/api/customer`, `/api/product`, `/api/uom`, `/api/paymentterm` — `GET`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}` |
| Purchasing | `/api/purchaserequest`, `/api/purchaseorder`, `/api/goodsreceipt` — CRUD + `POST {id}/approve`, `POST {id}/cancel`, `POST {id}/close`, `GET pending` |
| Inventory | `GET /api/stock`, `GET /api/stock/{productId}?from=&to=`, `/api/stockadjustment` (CRUD + approve/cancel) |
| Settings | `GET /api/documentrunning`, `GET/PUT /api/documentrunning/{type}` |
| Upload | `POST /api/upload/image` (multipart, max 2 MB) |

Example:

```http
POST /api/auth/login
Content-Type: application/json

{ "USERNAME": "admin", "PASSWORD": "ChangeMe!123" }
```

## Project Structure

```
PP-ERP.Domain/          Entities
PP-ERP.DTO/             PARAM_* / RESULT_* DTOs, permission & document-type catalogs
PP-ERP.Application/     MediatR handlers (Organization/{Module}/Commands|Queries), interfaces
PP-ERP.Infrastructure/  DbContext, EF configurations, migrations, services
PP-ERP.API/             Controllers, JWT, permission attribute
PP-ERP.WEB/             Blazor pages, reusable components (ListPage, InfoPage), API client services
```

## Roadmap

- Sales: Quotation → Invoice (posts stock out through the same FIFO service) → Receipt
- Reports: purchases by vendor, sales by customer, outstanding POs
- Automated tests

---

# ภาษาไทย

## ภาพรวม

PP-ERP คือระบบ ERP ขนาดเล็กสำหรับธุรกิจที่มีหลายสาขา พัฒนาด้วย **.NET 8** ตามหลัก **Clean Architecture** ประกอบด้วย **REST API** (ASP.NET Core + MediatR) และ **เว็บแอป Blazor Server** (Syncfusion) ที่คุยกันผ่าน HTTP และยืนยันตัวตนด้วย JWT หน้าจอทั้งหมดเป็นภาษาไทย

## ฟีเจอร์

| โมดูล | รายละเอียด |
|---|---|
| **เข้าสู่ระบบ** | JWT, เข้ารหัสรหัสผ่านแบบ PBKDF2, รหัสผ่านแบบเก่าถูกแปลงเป็น hash อัตโนมัติเมื่อ login ครั้งแรก |
| **บทบาทและสิทธิ์** | กำหนดสิทธิ์รายโมดูล/รายการกระทำ (เช่น `PO.APPROVE`) ผ่านตาราง permission matrix |
| **องค์กร** | บริษัท (อัปโหลดโลโก้ขึ้น Azure Blob พร้อมย่อขนาด) และสาขา เลือกบริษัท/สาขาที่ทำงานได้จากแถบด้านบน |
| **ข้อมูลหลัก** | ผู้ขาย, ลูกค้า, สินค้า, หน่วยนับ, เงื่อนไขการชำระเงิน รหัสห้ามซ้ำ และลบไม่ได้ถ้ายังถูกใช้งานอยู่ |
| **จัดซื้อ** | ใบขอซื้อ (PR) → ใบสั่งซื้อ (PO) → ใบรับสินค้า (GR) ดึงเอกสารต่อกันได้ รับของบางส่วนได้ คำนวณ VAT/ส่วนลด สถานะ ร่าง → อนุมัติ → ปิด/ยกเลิก และปิดเอกสารต้นทางอัตโนมัติเมื่อครบ |
| **คลังสินค้า (FIFO)** | อนุมัติ GR แล้วตัดเข้าสต็อกทันที ยกเลิกแล้วคืนยอด คิดต้นทุนแบบ FIFO แบบ real-time รองรับเอกสารย้อนหลัง และไม่ยอมให้สต็อกติดลบ มีหน้าสต็อกคงเหลือ, สต็อกการ์ด และใบปรับปรุงสต็อก |
| **เลขที่เอกสารอัตโนมัติ** | ตั้งรูปแบบเลขที่ได้ตามประเภทเอกสารและสาขา (รองรับปี พ.ศ.) รีเซ็ตรายเดือน/รายปี ปลอดภัยเมื่อมีผู้ใช้หลายคนพร้อมกัน |

## วิธีรันโปรเจค (สรุป)

1. ติดตั้ง .NET 8 SDK, SQL Server Express และ `dotnet-ef`
2. ตั้งค่าความลับด้วย user-secrets ตามหัวข้อ [Configure](#2-configure) (ใน Development ไม่ต้องตั้ง `Jwt:Key`)
3. สร้างฐานข้อมูล: `dotnet ef database update --project PP-ERP.Infrastructure --startup-project PP-ERP.API`
4. สร้าง user แรกด้วย SQL ตามหัวข้อ [Create the first user](#4-create-the-first-user)
5. รัน API ก่อน แล้วค่อยรัน WEB จากนั้นเปิด https://localhost:7276

## แผนต่อไป

- ฝั่งขาย: ใบเสนอราคา → ใบขาย (ตัดสต็อกผ่าน FIFO) → ใบเสร็จ
- รายงานซื้อ/ขาย
- Automated tests
