using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infra.Configs
{
    public class TableConfig : IEntityTypeConfiguration<Table>
    {
        void IEntityTypeConfiguration<Table>.Configure(EntityTypeBuilder<Table> builder)
        {
            builder.ToTable("tables");
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Number).IsRequired();
            builder.HasIndex(t => t.Number).IsUnique();
            builder.Property(t => t.Status).IsRequired();
            builder.Property(t => t.Active).IsRequired();
        }
    }
}
