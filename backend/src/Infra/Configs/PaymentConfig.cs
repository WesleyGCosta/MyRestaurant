using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infra.Configs
{
    internal class PaymentConfig : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable("payments");
            builder.HasKey(payment => payment.Id);
            builder.Property(payment => payment.IdOrder).IsRequired();
            builder.Property(payment => payment.Status).IsRequired();
            builder.Property(payment => payment.Amount).IsRequired().HasPrecision(18, 2);
            builder.Property(payment => payment.AmountReceived).IsRequired().HasPrecision(18, 2);
            builder.Property(payment => payment.PaymentMethod).IsRequired();
            builder.Property(payment => payment.PaymentAt).IsRequired();


            builder.HasOne(p => p.Order).WithMany(o => o.Payments).HasForeignKey(p => p.IdOrder);
        }
    }
}
