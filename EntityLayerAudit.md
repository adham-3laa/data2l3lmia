# Entity Layer Audit Report

## Date: 2026-05-05

---

## 1. Missing Files (فجوات)

### 1.1 Missing Interface: `IEntityBase`

| Found In | Line |
|----------|------|
| `AuditableSoftDeletableEntity.cs` | `public abstract class AuditableSoftDeletableEntity : IEntityBase` |

**المشكلة:** `AuditableSoftDeletableEntity` بيعمل implements لـ `IEntityBase` لكن مفيش ملف تعريف interface ده في الـ Entities folder.

---

### 1.2 Missing Entity: `ExternalAdvance`

| Found In | Line |
|----------|------|
| `FinancialAccount.cs` | `public virtual ICollection<ExternalAdvance> ExternalAdvances { get; set; }` |

**المشكلة:** `FinancialAccount` فيه navigation property لـ `ExternalAdvance` لكن الكيان ده مش موجود خالص.

---

### 1.3 Missing Enums (كلها)

| Enum Name | Used In |
|-----------|---------|
| `CarStatus` | `Car.cs` |
| `CarCondition` | `Car.cs` |
| `DepositStatus` | `CarDeposit.cs` |
| `DebtType` | `Debt.cs` |
| `DebtStatus` | `Debt.cs` |
| `SettlementStatus` | `Creditor.cs`, `Debtor.cs` |
| `PaymentMethod` | `DebtPayment.cs`, `InstallmentPayment.cs`, `PartnerLedgerEntry.cs` |
| `FinancialReferenceType` | `FinancialTransaction.cs`, `PartnerLedgerEntry.cs`, `TreasuryTransaction.cs` |
| `InstallmentContractStatus` | `InstallmentContract.cs` |
| `InstallmentScheduleStatus` | `InstallmentScheduleItem.cs` |
| `SaleMethod` | `Sale.cs` |
| `CommissionType` | `Sale.cs` |
| `RemainingMoneySaleMethod` | `Sale.cs` |
| `PartnerInvestmentStatus` | `PartnerInvestment.cs` |
| `PartnerLedgerEntryOwnerType` | `PartnerLedgerEntry.cs` |
| `PartnerLedgerEntryType` | `PartnerLedgerEntry.cs` |
| `LedgerEntryDirection` | `PartnerLedgerEntry.cs`, `TreasuryTransaction.cs` |
| `TreasuryOwnerType` | `TreasuryTransaction.cs` |

**الإجمالي: 18 enum ناقصة** — كلهم في `AlAlamiaCars.Data.Enums` namespace (حسب الـ using statements).

---

## 2. Namespace Issues

| File | Issue |
|------|-------|
| `InstallmentPayment.cs` | مفيش `namespace` declaration |
| `InstallmentScheduleItem.cs` | مفيش `namespace` declaration |

**الحالة:** مفيش `namespace AlAlamiaCars.Data.Entities;` في الملفين.

---

## 3. Potentially Unused Interfaces

| File | Status |
|------|--------|
| `IAuditableEntity.cs` | مش مستخدم من أي class |
| `ISoftDeletable.cs` | مش مستخدم من أي class |

**ملاحظة:** `AuditableSoftDeletableEntity` بيعمل implements لـ `IEntityBase` مباشرة مش لـ `IAuditableEntity` أو `ISoftDeletable` — رغم إنه بيعمل تعريف نفس الـ properties. ممكن يكون دول كان في plan سابق أو محتاجين refactoring.

**القرار:** خلّيهم زي ما هم (حسب طلب العميل).

---

## 4. Summary

| Category | Count |
|----------|-------|
| Missing Interface | 1 (`IEntityBase`) |
| Missing Entity | 1 (`ExternalAdvance`) |
| Missing Enums | 18 |
| Namespace Issues | 2 files |
| Potentially Unused Files | 2 (`IAuditableEntity`, `ISoftDeletable`) |

---

## 5. Entity Relationships Map

### Base Class Hierarchy
```
IEntityBase
    └── AuditableSoftDeletableEntity (IEntityBase)
            ├── EntityBase (Id)
            │       ├── CarColor
            │       ├── CarDeposit
            │       ├── CarDue
            │       ├── CarExpense
            │       ├── CarType
            │       ├── Creditor
            │       ├── CreditorPayment
            │       ├── Customer
            │       ├── Debt
            │       ├── Debtor
            │       ├── DebtorPayment
            │       ├── DebtPayment
            │       ├── FinancialAccount
            │       ├── FinancialTransaction
            │       ├── MonthlyClosing
            │       ├── MonthlyExpense
            │       ├── MonthlyExpensePayment
            │       ├── ShowroomExpense
            │       ├── Violation
            │       └── Workers
            ├── CarPartner
            ├── InstallmentContract
            ├── InstallmentPartner
            ├── PartnerInvestment
            ├── PartnerLedgerEntry
            ├── Sale
            ├── ShowroomAccount
            ├── ShowroomAccountPartner
            ├── Treasury
            └── TreasuryTransaction
```

### Key Entity Relationships
- `Car` ←→ `CarType` (many-to-one)
- `Car` ←→ `CarColor` (many-to-one)
- `Car` ←→ `Debt` (one-to-many)
- `Car` ←→ `Sale` (one-to-many)
- `Car` ←→ `CarExpense` (one-to-many)
- `Car` ←→ `CarDeposit` (one-to-many)
- `Car` ←→ `CarDue` (one-to-many)
- `Car` ←→ `Violation` (one-to-many)
- `Car` ←→ `InstallmentContract` (one-to-many)
- `Car` ←→ `PartnerInvestment` (one-to-many)
- `CarPartner` ←→ `PartnerInvestment` (one-to-many)
- `CarPartner` ←→ `PartnerLedgerEntry` (one-to-many)
- `Customer` ←→ `Debt` (one-to-many)
- `Customer` ←→ `CarDeposit` (one-to-many)
- `Customer` ←→ `FinancialTransaction` (one-to-many)
- `Debtor` ←→ `Debt` (one-to-many)
- `Debtor` ←→ `Sale` (one-to-many)
- `Debtor` ←→ `DebtorPayment` (one-to-many)
- `Debtor` ←→ `InstallmentContract` (one-to-many)
- `Creditor` ←→ `CreditorPayment` (one-to-many)
- `Debt` ←→ `DebtPayment` (one-to-many)
- `Sale` ←→ `Debt` (one-to-many)
- `Sale` ←→ `InstallmentContract` (one-to-one)
- `InstallmentContract` ←→ `InstallmentScheduleItem` (one-to-many)
- `InstallmentContract` ←→ `InstallmentPayment` (one-to-many)
- `InstallmentPartner` ←→ `InstallmentContract` (one-to-many)
- `InstallmentPartner` ←→ `Sale` (one-to-many)
- `InstallmentPartner` ←→ `PartnerLedgerEntry` (one-to-many)
- `FinancialAccount` ←→ `FinancialTransaction` (one-to-many)
- `FinancialAccount` ←→ `PartnerLedgerEntry` (one-to-many)
- `FinancialAccount` ←→ `DebtPayment` (one-to-many)
- `FinancialAccount` ←→ `CarDeposit` (one-to-many)
- `FinancialAccount` ←→ `ExternalAdvance` (one-to-many) **[MISSING ENTITY]**
- `ShowroomAccount` ←→ `ShowroomAccountPartner` (one-to-many)
- `ShowroomAccount` ←→ `PartnerLedgerEntry` (one-to-many)
- `ShowroomAccountPartner` ←→ `PartnerLedgerEntry` (one-to-many)
- `Treasury` ←→ `TreasuryTransaction` (one-to-many)
- `MonthlyExpense` ←→ `MonthlyExpensePayment` (one-to-many)
