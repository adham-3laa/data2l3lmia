using System.Linq.Expressions;
using System.Reflection;
using AlAlamiaCars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace AlAlamiaCars.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // Core
    public DbSet<Car> Cars => Set<Car>();
    public DbSet<CarExpense> CarExpenses => Set<CarExpense>();
    public DbSet<ShowroomExpense> ShowroomExpenses => Set<ShowroomExpense>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<InstallmentContract> InstallmentContracts => Set<InstallmentContract>();
    public DbSet<InstallmentScheduleItem> InstallmentScheduleItems => Set<InstallmentScheduleItem>();
    public DbSet<InstallmentPayment> InstallmentPayments => Set<InstallmentPayment>();
    // جدول شركاء السيارات.
    public DbSet<CarPartner> CarPartners => Set<CarPartner>();
    // جدول شركاء الأقساط.
    public DbSet<InstallmentPartner> InstallmentPartners => Set<InstallmentPartner>();
    // جدول استثمارات شركاء السيارات في السيارات.
    public DbSet<PartnerInvestment> PartnerInvestments => Set<PartnerInvestment>();
    // جدول قيود دفاتر الشركاء والحسابات.
    public DbSet<PartnerLedgerEntry> PartnerLedgerEntries => Set<PartnerLedgerEntry>();
    // جدول حساب المعرض التشغيلي.
    public DbSet<ShowroomAccount> ShowroomAccounts => Set<ShowroomAccount>();
    // جدول شركاء حساب المعرض.
    public DbSet<ShowroomAccountPartner> ShowroomAccountPartners => Set<ShowroomAccountPartner>();
    // جدول الخزنة الفعلية التي تجمع كل الكاش الموجود في السيستم.
    public DbSet<Treasury> Treasuries => Set<Treasury>();
    // جدول حركات الخزنة الفعلية.
    public DbSet<TreasuryTransaction> TreasuryTransactions => Set<TreasuryTransaction>();

    // Lookups
    public DbSet<CarColor> CarColors => Set<CarColor>();
    public DbSet<CarType> CarTypes => Set<CarType>();

    // Appendix B Financial
    public DbSet<FinancialAccount> FinancialAccounts => Set<FinancialAccount>();
    public DbSet<FinancialTransaction> FinancialTransactions => Set<FinancialTransaction>();
    public DbSet<Debt> Debts => Set<Debt>();
    public DbSet<DebtPayment> DebtPayments => Set<DebtPayment>();
    public DbSet<CarDeposit> CarDeposits => Set<CarDeposit>();
    public DbSet<CarDue> CarDues => Set<CarDue>();
    public DbSet<MonthlyClosing> MonthlyClosings => Set<MonthlyClosing>();
    public DbSet<MonthlyExpense> MonthlyExpenses => Set<MonthlyExpense>();
    public DbSet<MonthlyExpensePayment> MonthlyExpensePayments => Set<MonthlyExpensePayment>();
    public DbSet<Violation> Violations => Set<Violation>();

    // Debtors & Creditors
    public DbSet<Debtor> Debtors => Set<Debtor>();
    public DbSet<DebtorPayment> DebtorPayments => Set<DebtorPayment>();
    public DbSet<Creditor> Creditors => Set<Creditor>();
    public DbSet<CreditorPayment> CreditorPayments => Set<CreditorPayment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        ApplyDecimalPrecisionConvention(modelBuilder);
        ApplySoftDeleteQueryFilters(modelBuilder);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ApplyAuditInformation();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        ApplyAuditInformation();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void ApplyAuditInformation()
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<IAuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.UpdatedAt = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Property(audit => audit.CreatedAt).IsModified = false;
                entry.Entity.UpdatedAt = now;
            }
        }
    }

    private static void ApplyDecimalPrecisionConvention(ModelBuilder modelBuilder)
    {
        IEnumerable<IMutableProperty> decimalProperties = modelBuilder.Model
            .GetEntityTypes()
            .SelectMany(entityType => entityType.GetProperties())
            .Where(property => property.ClrType == typeof(decimal) || property.ClrType == typeof(decimal?));

        foreach (var property in decimalProperties.Where(property => property.GetPrecision() is null))
        {
            property.SetPrecision(18);
            property.SetScale(2);
        }
    }

    private static void ApplySoftDeleteQueryFilters(ModelBuilder modelBuilder)
    {
        var entityTypes = modelBuilder.Model
            .GetEntityTypes()
            .Where(entityType => typeof(ISoftDeletable).IsAssignableFrom(entityType.ClrType));

        foreach (var entityType in entityTypes)
        {
            var parameter = Expression.Parameter(entityType.ClrType, "entity");
            var isDeletedProperty = Expression.Property(parameter, nameof(ISoftDeletable.IsDeleted));
            var notDeletedCondition = Expression.Equal(isDeletedProperty, Expression.Constant(false));
            var lambda = Expression.Lambda(notDeletedCondition, parameter);

            modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
        }
    }
}
