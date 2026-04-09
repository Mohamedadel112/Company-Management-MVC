using DAL.Entities;
using DAL.Entities.Comman.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace DAL.Data.Configruation;

public class EmployeeConfig : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.Property(e => e.name).HasColumnType("VARCHAR(30)").IsRequired();
        builder.Property(e => e.Address).HasColumnType("VARCHAR(100)");
        builder.Property(e => e.Salary).HasColumnType("decimal(8,2)");
        builder.Property(e => e.gender).HasConversion(gender => gender.ToString(), gender => (Gender)Enum.Parse(typeof(Gender), gender));
        builder.Property(e => e.EmployeeType).HasConversion(type => type.ToString(), type => (EmployeeType)Enum.Parse(typeof(EmployeeType), type));
        builder.Property(x => x.LastModifiedOn).HasComputedColumnSql("GETDATE()");
        builder.Property(x => x.CreateOn).HasDefaultValueSql("GETDATE()");
    }
}
