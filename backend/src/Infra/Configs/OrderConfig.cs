using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infra.Configs
{
    public class OrderConfig : IEntityTypeConfiguration<Order>
    {

        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("orders");
            builder.HasKey(e => e.Id);           
            builder.Property(e => e.IdTable);
            builder.Property(e => e.CreateAt).IsRequired();
            builder.Property(e => e.Status).IsRequired();

            builder.HasOne(e => e.Table)
                .WithMany(t => t.Orders)
                .HasForeignKey(e => e.IdTable)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
