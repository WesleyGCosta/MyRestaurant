using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infra.Configs
{
    public class OrderItemConfig : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<OrderItem> builder)
        {
            builder.ToTable("order_items");
            builder.HasKey(e => new { e.IdOrder, e.IdProduct });
            builder.Property(e => e.Quantity).IsRequired();
            builder.Property(e => e.UnitPrice).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(e => e.CreateAt).IsRequired();
            builder.HasOne(e => e.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(e => e.IdOrder)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(e => e.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(e => e.IdProduct)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
