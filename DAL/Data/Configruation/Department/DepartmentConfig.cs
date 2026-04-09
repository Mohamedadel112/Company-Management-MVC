using Demo2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Data.Configruation;

public class DepartmentConfig : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {

        builder.Property(x => x.Id).UseIdentityColumn(10, 10);
        builder.Property(x => x.Name).HasColumnType("NVARCHAR(50)").IsRequired();
        builder.Property(x => x.Code).HasColumnType("NVARCHAR(50)").IsRequired();
        builder.Property(x => x.LastModifiedOn).HasComputedColumnSql("GETDATE()");
        builder.Property(x => x.CreateOn).HasDefaultValueSql("GETDATE()").IsRequired();

        builder.HasMany(d => d.Employees)
               .WithOne(e => e.Department)
               .HasForeignKey(e => e.DeptId)
               .OnDelete(DeleteBehavior.SetNull);

    }
}
