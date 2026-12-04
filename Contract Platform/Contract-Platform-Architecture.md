# Contract Platform — Architecture & Business Flow

**Version:** 1.0  
**Status:** Draft / Architecture Baseline  
**Last Updated:** 2026-08-26

---

## 1. Vision

Contract Platform یک پلتفرم مستقل برای مدیریت چرخه عمر قراردادها بین سازمان‌ها، مراکز درمانی، شرکت‌های بیمه، بانک‌ها و سایر طرف‌های تجاری است.

هدف این است که منطق قرارداد از نرم‌افزارهای فعلی مانند **Sepid** و سایر محصولات جدا شود و به یک سرویس/پلتفرم مرکزی منتقل شود.

نرم‌افزارهای موجود نباید مستقیماً به دیتابیس Contract Platform دسترسی داشته باشند؛ ارتباط باید از طریق API و در صورت نیاز Event انجام شود.

---

## 2. Business Context

در سناریوی فعلی، Sepid با مراکز درمانی کار می‌کند و مراکز درمانی ممکن است با چندین شرکت بیمه قرارداد داشته باشند.

برای مثال:

- یک مرکز درمانی
- حدود 15 شرکت بیمه
- مرکز درمانی تعدادی از بیمه‌ها را برای همکاری انتخاب می‌کند.
- برای هر بیمه یک درخواست قرارداد ایجاد می‌شود.
- شرکت بیمه درخواست را بررسی می‌کند.
- در صورت تأیید، قرارداد از Template مربوط به آن بیمه ساخته می‌شود.
- قرارداد برای مرکز درمانی ارسال می‌شود.
- طرفین قرارداد می‌توانند قرارداد را بررسی و اصلاح کنند.
- پس از رسیدن به نسخه نهایی، قرارداد توسط طرفین با امضای الکترونیکی مبتنی بر OTP امضا می‌شود.
- پس از تکمیل امضا، قرارداد Active می‌شود.
- Sepid و سایر سیستم‌های مصرف‌کننده از طریق API/Event از وضعیت قرارداد مطلع می‌شوند.

این معماری نباید فقط برای بیمه طراحی شود. در آینده مشتریان می‌توانند شامل بانک‌ها یا سایر سازمان‌ها نیز باشند.

---

## 3. Architecture Goals

### 3.1 Multi-Tenant by Design

سیستم باید از ابتدا Multi-Tenant طراحی شود.

Tenant می‌تواند یک شرکت، سازمان یا مشتری مستقل باشد.

تمام موجودیت‌های اصلی باید در صورت نیاز قابلیت نسبت‌دادن به Tenant را داشته باشند.

هدف:

- امکان فروش پلتفرم به مشتریان مختلف
- جداسازی داده‌ها
- امکان تنظیمات اختصاصی برای هر مشتری
- امکان Templateهای اختصاصی
- امکان Workflowهای متفاوت
- جلوگیری از بازطراحی معماری هنگام اضافه شدن مشتری جدید

### 3.2 API First

تمام Integrationها باید از طریق API انجام شوند.

Sepid نباید مستقیماً دیتابیس Contract Platform را Query کند.

API ترجیحاً RESTful باشد؛ در آینده در صورت نیاز می‌توان gRPC را برای ارتباطات داخلی یا سناریوهای Performance-sensitive اضافه کرد.

### 3.3 Event-Driven Integration

برای تغییرات مهم، Event منتشر شود.

مثال:

- ContractCreated
- ContractSubmitted
- ContractApproved
- ContractRejected
- ContractVersionCreated
- ContractSigned
- ContractActivated
- ContractTerminated
- ContractExpired

سیستم‌هایی مانند Sepid می‌توانند در صورت نیاز Subscriber این Eventها باشند.

### 3.4 Version Everything

موارد مهم باید Version داشته باشند:

- Contract
- Contract Template
- Workflow
- Terms
- Document
- Approval
- Signature

هیچ تغییر مهمی نباید باعث از بین رفتن تاریخچه قبلی شود.

---

# 4. Proposed Architecture

پیشنهاد اصلی استفاده از **Clean Architecture** در کنار اصول Domain-Driven Design است.

ساختار پیشنهادی:

```text
ContractPlatform
│
├── Domain
│   ├── Entities
│   ├── ValueObjects
│   ├── Aggregates
│   ├── DomainEvents
│   ├── Enums
│   └── DomainServices
│
├── Application
│   ├── Commands
│   ├── Queries
│   ├── DTOs
│   ├── Interfaces
│   ├── Validators
│   └── Behaviors
│
├── Infrastructure
│   ├── Persistence
│   ├── Repositories
│   ├── ExternalServices
│   ├── OTP
│   ├── Messaging
│   └── FileStorage
│
└── API
    ├── Controllers / Endpoints
    ├── Authentication
    ├── Authorization
    ├── Middleware
    └── Contracts
```

---

# 5. Domain Model

مدل دقیق در مرحله طراحی Domain تکمیل خواهد شد، اما موجودیت‌های اصلی احتمالاً شامل موارد زیر هستند:

## Tenant

نماینده یک مشتری/سازمان مستقل.

نمونه:

- Radisan
- Insurance Company A
- Bank A

## Party

طرف قرارداد.

نمونه:

- Healthcare Center
- Insurance Company
- Bank
- Other Organization

## Contract

قرارداد اصلی بین دو یا چند Party.

اطلاعات احتمالی:

- ContractId
- TenantId
- ContractNumber
- ContractType
- Status
- Parties
- CurrentVersion
- CreatedAt
- EffectiveFrom
- EffectiveTo

## ContractVersion

هر قرارداد می‌تواند چند نسخه داشته باشد.

مثال:

```text
Version 1 → Draft
Version 2 → Modified by Insurance
Version 3 → Modified by Healthcare Center
Version 4 → Final
```

نسخه‌های قبلی نباید حذف شوند.

## ContractTemplate

Template قابل استفاده برای تولید قرارداد.

Template می‌تواند به یک Tenant، ContractType یا Party خاص وابسته باشد.

## ContractRequest

درخواست اولیه برای ایجاد قرارداد.

مثلاً:

```text
Healthcare Center A
        ↓
Request cooperation with
        ↓
Insurance A
Insurance B
Insurance C
```

برای هر رابطه می‌توان یک ContractRequest مستقل ایجاد کرد.

## Approval

ثبت مراحل تأیید.

## Signature

اطلاعات مربوط به امضای الکترونیکی.

## Document

فایل/سند قرارداد یا نسخه PDF تولیدشده.

## Workflow

تعریف مراحل عبور قرارداد از درخواست تا فعال شدن.

---

# 6. Contract Lifecycle

وضعیت پیشنهادی:

```text
Draft
  ↓
Requested
  ↓
UnderReview
  ↓
Approved
  ↓
DraftGenerated
  ↓
Negotiation
  ↓
Final
  ↓
PendingSignature
  ↓
PartiallySigned
  ↓
Signed
  ↓
Active
```

حالت‌های دیگر:

```text
Rejected
Cancelled
Expired
Terminated
```

تغییر وضعیت باید کنترل‌شده و مطابق Business Rule باشد.

مثلاً:

```text
Draft → Active
```

نباید مستقیماً مجاز باشد.

---

# 7. Current Sepid Flow

در سیستم فعلی، مرکز درمانی شرکت‌های بیمه را انتخاب می‌کند.

مثال:

```text
Healthcare Center
      ↓
Select Insurance A
Select Insurance B
Select Insurance C
      ↓
Create Contract Requests
      ↓
Request Pool
      ↓
Insurance Company
      ↓
Review Requests
      ↓
Approve
      ↓
Generate Contract from Template
      ↓
Send Contract to Healthcare Center
      ↓
Review / Negotiation
      ↓
Signature
```

Contract Platform باید این Flow را مستقل و قابل توسعه کند.

---

# 8. Proposed New Flow

## Step 1 — انتخاب طرف قرارداد

مرکز درمانی در Sepid مشاهده می‌کند که چه سازمان‌هایی قابلیت همکاری دارند.

مثلاً:

```text
Insurance A
Insurance B
Insurance C
...
Insurance O
```

کاربر چند مورد را انتخاب می‌کند.

---

## Step 2 — ایجاد Contract Request

Sepid از API مرکزی استفاده می‌کند:

```http
POST /api/v1/contract-requests
```

نمونه مفهومی:

```json
{
  "requesterPartyId": "healthcare-center-id",
  "targetPartyId": "insurance-id",
  "contractType": "HealthcareInsurance",
  "metadata": {}
}
```

Contract Platform یک Request ایجاد می‌کند.

---

# 9. Request Pool

در سمت شرکت بیمه، درخواست‌ها در یک Pool قرار می‌گیرند.

مثلاً:

```text
New Requests
-----------------------------
Center A → Insurance
Center B → Insurance
Center C → Insurance
Center D → Insurance
```

اپراتور بیمه می‌تواند:

- مشاهده کند
- فیلتر کند
- Sort کند
- بررسی کند
- تأیید کند
- رد کند
- درخواست اطلاعات بیشتر کند

---

# 10. Approval

پس از تأیید اولیه:

```text
ContractRequest
      ↓
Approved
      ↓
Select Contract Template
      ↓
Generate Contract Draft
```

Template می‌تواند متعلق به:

- Tenant
- Contract Type
- Insurance
- Bank
- Business Unit

باشد.

---

# 11. Contract Negotiation

پس از تولید Draft، قرارداد برای طرف مقابل ارسال می‌شود.

هر دو طرف باید بتوانند:

- مشاهده قرارداد
- مشاهده نسخه
- پیشنهاد تغییر
- ایجاد Version جدید
- تأیید نسخه
- رد نسخه
- ارسال برای طرف مقابل

را انجام دهند.

مثال:

```text
Version 1
Insurance → Healthcare Center

Healthcare Center proposes changes

Version 2
Healthcare Center → Insurance

Insurance accepts

Version 3
Final
```

---

# 12. Electronic Signature

پس از Final شدن قرارداد:

```text
Final Contract
      ↓
Pending Signature
      ↓
Party A OTP
      ↓
Party A Signed
      ↓
Party B OTP
      ↓
Party B Signed
      ↓
Contract Signed
```

پس از تکمیل امضا:

```text
Contract → Active
```

اطلاعات مربوط به Signature باید قابل Audit باشد.

---

# 13. Integration with Sepid

Sepid نباید به Database سیستم قرارداد دسترسی داشته باشد.

### Bad

```text
Sepid
  ↓
Contract DB
```

### Good

```text
Sepid
  ↓
Contract API
  ↓
Contract Platform
  ↓
Contract DB
```

برای Event-driven integration:

```text
Contract Platform
        ↓
Message Broker
        ↓
Sepid
```

مثلاً:

```text
ContractActivated
```

Sepid پس از دریافت Event می‌تواند وضعیت قرارداد را در مدل داخلی خودش به‌روزرسانی کند.

---

# 14. Existing Contract Migration

یکی از مسائل مهم، وجود تعداد زیادی قرارداد فعلی در Sepid است.

دو استراتژی قابل بررسی است.

## Strategy A — Full Migration

قراردادهای موجود از Sepid استخراج و به Contract Platform منتقل شوند.

```text
Sepid DB
   ↓
Migration Tool
   ↓
Contract Platform
```

پس از Migration، Contract Platform منبع اصلی قراردادها خواهد بود.

## Strategy B — Gradual Migration

ابتدا قراردادهای قدیمی در Sepid باقی بمانند.

قراردادهای جدید از Contract Platform ایجاد شوند.

در یک بازه زمانی:

```text
Old Contracts → Sepid
New Contracts → Contract Platform
```

و سپس قراردادهای قدیمی نیز Migrated شوند.

### Recommendation

برای کاهش ریسک، **Gradual Migration** گزینه مناسب‌تری برای بررسی است.

---

# 15. Source of Truth

بعد از Migration کامل:

```text
Contract Platform
        ↓
Single Source of Truth
```

Sepid فقط داده‌های مورد نیاز عملیاتی خود را نگهداری می‌کند.

مثلاً Sepid می‌تواند بداند:

```text
Insurance X
Contract Status = Active
Valid From = ...
Valid To = ...
```

اما جزئیات کامل قرارداد در Contract Platform باقی می‌ماند.

---

# 16. Scalability Strategy

نباید از ابتدا سیستم را بیش از حد پیچیده کرد.

Architecture باید **Scalable by Design** باشد، نه اینکه از روز اول تمام اجزای Distributed System را اضافه کند.

مرحله اول می‌تواند:

```text
Contract API
    ↓
Application
    ↓
Domain
    ↓
Database
```

باشد.

بعداً می‌توان اضافه کرد:

```text
Message Broker
Event Bus
Distributed Cache
Document Storage
Search
Workflow Engine
Notification Service
```

این اجزا باید بر اساس نیاز واقعی اضافه شوند.

---

# 17. Future Customers

Contract Platform نباید Insurance-specific باشد.

مدل باید بتواند موارد زیر را پوشش دهد:

```text
Healthcare Center
        ↕
Insurance Company
```

و:

```text
Company
        ↕
Bank
```

و:

```text
Company A
        ↕
Company B
```

بنابراین به جای نام‌هایی مانند:

```text
InsuranceContract
```

در Core Domain بهتر است مفاهیم عمومی‌تری مانند:

```text
Contract
Party
ContractType
Agreement
Workflow
Template
```

استفاده شوند.

Business-specific behavior باید تا حد ممکن در Configuration/Policies/Extensions قرار گیرد.

---

# 18. Multi-Tenant Model

Tenant باید یکی از مفاهیم اصلی سیستم باشد.

مثال:

```text
Tenant A
 ├── Parties
 ├── Templates
 ├── Contracts
 ├── Workflows
 └── Settings

Tenant B
 ├── Parties
 ├── Templates
 ├── Contracts
 ├── Workflows
 └── Settings
```

تمام Queryها و Commandها باید Tenant Context را در نظر بگیرند.

نباید امکان دسترسی Tenant A به اطلاعات Tenant B وجود داشته باشد.

---

# 19. Security

سیستم قرارداد دارای داده‌های حساس است و باید Security از ابتدا بخشی از Architecture باشد.

موارد اصلی:

- Authentication
- Authorization
- Tenant Isolation
- Role-Based Access Control
- Permission-Based Access
- Audit Log
- Secure OTP
- Document Access Control
- Encryption where appropriate
- API Authentication
- Rate Limiting
- Secure File Storage

---

# 20. Audit Trail

تمام عملیات مهم باید قابل ردیابی باشند.

مثال:

```text
Who?
When?
From which Tenant?
What action?
On which Contract?
Which Version?
Previous Status?
New Status?
```

مثلاً:

```text
User A
2026-08-26 10:30
Contract #123
Version 4
Status: Negotiation → Final
```

Audit نباید به سادگی قابل حذف یا تغییر باشد.

---

# 21. File / Document Storage

Contract Platform نباید الزاماً فایل‌ها را داخل Database نگهداری کند.

بهتر است یک File Storage abstraction وجود داشته باشد.

مثال:

```text
Contract Platform
       ↓
IFileStorage
       ↓
File Server / Object Storage
```

این موضوع با معماری File Server Platform شرکت نیز هماهنگ است.

در آینده می‌توان Storage را تغییر داد بدون تغییر Domain.

---

# 22. API Principles

API باید:

- Versioned باشد
- RESTful باشد
- Authentication داشته باشد
- Authorization داشته باشد
- Idempotency را برای عملیات حساس در نظر بگیرد
- Pagination داشته باشد
- Filtering و Sorting داشته باشد
- استاندارد Error Response داشته باشد
- Correlation ID داشته باشد

نمونه:

```text
/api/v1/contracts
/api/v1/contracts/{id}
/api/v1/contracts/{id}/versions
/api/v1/contracts/{id}/approve
/api/v1/contracts/{id}/sign
/api/v1/contract-requests
/api/v1/templates
```

---

# 23. Architecture Principles

اصول اصلی تصمیم‌گیری:

1. **Multi-Tenant by Design**
2. **API First**
3. **Domain First**
4. **Clean Architecture**
5. **Loose Coupling**
6. **Event-Driven where useful**
7. **Version Everything**
8. **Single Source of Truth**
9. **No Direct Database Integration**
10. **Security by Design**
11. **Auditability**
12. **Scalable without Premature Complexity**
13. **Reusable Core + Configurable Business Rules**

---

# 24. Architecture Decision Records

## ADR-001 — Central Contract Platform

**Decision:**  
منطق قرارداد از Sepid جدا شده و در یک Contract Platform مستقل قرار گیرد.

**Reason:**  
جلوگیری از وابستگی مستقیم سیستم‌ها و امکان استفاده توسط بیمه، بانک و مشتریان آینده.

---

## ADR-002 — API Instead of Direct Database Access

**Decision:**  
سیستم‌هایی مانند Sepid فقط از API استفاده کنند.

**Reason:**  
کاهش Coupling، امنیت بیشتر و امکان تغییر Database بدون شکستن Integration.

---

## ADR-003 — Multi-Tenant

**Decision:**  
پلتفرم از ابتدا Multi-Tenant طراحی شود.

**Reason:**  
امکان فروش به چند مشتری و جلوگیری از بازطراحی آینده.

---

## ADR-004 — Clean Architecture

**Decision:**  
پیاده‌سازی با Clean Architecture و اصول DDD انجام شود.

**Reason:**  
جدا کردن Business Logic از Infrastructure و قابلیت توسعه Businessهای مختلف.

---

## ADR-005 — Event-Driven Integration

**Decision:**  
برای تغییرات مهم Contract Event منتشر شود.

**Reason:**  
کاهش Coupling و امکان اتصال چند سیستم مصرف‌کننده.

---

## ADR-006 — Contract Versioning

**Decision:**  
هر تغییر مهم در قرارداد یک Version جدید ایجاد کند.

**Reason:**  
Auditability، Legal Traceability و امکان بازسازی تاریخچه قرارداد.

---

## ADR-007 — Gradual Migration

**Decision:**  
برای قراردادهای فعلی Sepid، Migration تدریجی به عنوان گزینه ترجیحی بررسی شود.

**Reason:**  
کاهش ریسک و امکان اجرای سیستم جدید بدون مهاجرت Big Bang.

---

# 25. Suggested Implementation Roadmap

## Phase 1 — Foundation

- Solution structure
- Clean Architecture
- Tenant
- Authentication / Authorization
- Party
- Contract
- Contract Request
- Contract Template
- Basic Workflow
- Database
- REST API

## Phase 2 — Contract Lifecycle

- Versioning
- Approval
- Negotiation
- Status transitions
- Audit Trail
- Document generation

## Phase 3 — Signature

- OTP provider
- Electronic signature workflow
- Signature audit
- Final contract generation

## Phase 4 — Sepid Integration

- Sepid API integration
- Contract Request integration
- Contract status API
- Existing contract migration
- Event integration

## Phase 5 — Platformization

- Message Broker
- Notification Service
- Advanced Workflow
- File Platform integration
- Search
- Reporting
- Tenant-specific configuration

## Phase 6 — External Customers

- Insurance onboarding
- Bank onboarding
- Customer-specific templates
- Customer-specific policies
- Billing / Licensing if required

---

# 26. Initial MVP Scope

برای جلوگیری از Overengineering، MVP بهتر است فقط این موارد را داشته باشد:

```text
Tenant
Party
Contract
ContractRequest
ContractTemplate
ContractVersion
Approval
Signature
AuditLog
Document
```

و Flow اصلی:

```text
Request
  ↓
Review
  ↓
Approve
  ↓
Generate Draft
  ↓
Negotiate
  ↓
Final
  ↓
OTP Signature
  ↓
Active
```

بعد از اثبات Flow، قابلیت‌های Distributed و Advanced اضافه شوند.

---

# 27. Important Open Questions

این موارد قبل از Implementation کامل باید مشخص شوند:

- Tenant دقیقاً چه موجودیتی است؟
- آیا هر Party می‌تواند در چند Tenant حضور داشته باشد؟
- قرارداد چندطرفه خواهد بود یا فقط دوطرفه؟
- Workflow برای هر Tenant قابل تنظیم است؟
- Templateها با چه Engineای ساخته شوند؟
- فرمت نهایی قرارداد PDF خواهد بود؟
- امضای OTP از چه Providerای انجام می‌شود؟
- اعتبار حقوقی امضای الکترونیکی چگونه تأمین می‌شود؟
- آیا نیاز به امضای چندمرحله‌ای داریم؟
- File Server فعلی به عنوان Storage استفاده شود یا Object Storage؟
- Message Broker از ابتدا لازم است یا در Phase بعد؟
- آیا Contract Platform خودش Identity خواهد داشت یا از Identity Platform موجود استفاده می‌کند؟
- سطح Isolation دیتابیس برای Tenantها چیست؟
- Retention و حذف قانونی اسناد چگونه خواهد بود؟
- قراردادهای فعلی Sepid دقیقاً چگونه Mapping می‌شوند؟

---

# 28. Final Architectural Direction

تصمیم فعلی این است که Contract Platform به عنوان یک **Platform مستقل، Multi-Tenant، API-First و مبتنی بر Clean Architecture + DDD** ساخته شود.

Sepid و سایر محصولات شرکت نباید مالک منطق اصلی قرارداد باشند.

مدل هدف:

```text
                    ┌──────────────────┐
                    │ Contract Platform│
                    │                  │
                    │ Domain           │
                    │ Contract         │
                    │ Workflow         │
                    │ Template         │
                    │ Versioning       │
                    │ Approval         │
                    │ Signature        │
                    │ Audit            │
                    └────────┬─────────┘
                             │
              ┌──────────────┼──────────────┐
              │              │              │
            REST           Events          Files
              │              │              │
              ↓              ↓              ↓
           Sepid          Other Apps     File Platform
              │
              ↓
      Healthcare Centers

              ↕
       Insurance / Bank /
       Other Organizations
```

هدف نهایی این نیست که فقط یک سیستم قرارداد برای Sepid ساخته شود.

هدف، ساخت یک **Contract Platform قابل فروش و قابل استفاده مجدد** برای محصولات و مشتریان مختلف شرکت است.
