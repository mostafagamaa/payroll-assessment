using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payroll.Application.Employees;
using Payroll.Domain.Employees;

namespace Payroll.Infrastructure.Persistence.Configurations;

internal sealed class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    private const string MoneyColumnType = "decimal(18,2)";

    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("Employees");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.FullName).HasMaxLength(EmployeeRequestValidator.FullNameMaxLength).IsRequired();
        builder.Property(e => e.Email).HasMaxLength(EmployeeRequestValidator.EmailMaxLength).IsRequired();
        builder.Property(e => e.JobTitle).HasMaxLength(EmployeeRequestValidator.TextMaxLength).IsRequired();
        builder.Property(e => e.Department).HasMaxLength(EmployeeRequestValidator.TextMaxLength).IsRequired();
        builder.Property(e => e.BaseMonthlySalary).HasColumnType(MoneyColumnType);
        builder.Property(e => e.Status).HasConversion<string>().HasMaxLength(20);

        builder.HasIndex(e => e.Email).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.HasIndex(e => e.Department);
        builder.HasQueryFilter(e => !e.IsDeleted);

        ConfigurePayItems(builder.OwnsMany(e => e.Allowances), "EmployeeAllowances");
        ConfigurePayItems(builder.OwnsMany(e => e.Deductions), "EmployeeDeductions");
    }

    private static void ConfigurePayItems(OwnedNavigationBuilder<Employee, PayItem> items, string tableName)
    {
        items.ToTable(tableName);
        items.WithOwner().HasForeignKey("EmployeeId");
        items.Property<int>("Id");
        items.HasKey("Id");
        items.Property(i => i.Name).HasMaxLength(PayItemValidator.NameMaxLength).IsRequired();
        items.Property(i => i.Amount).HasColumnType(MoneyColumnType);
    }
}
