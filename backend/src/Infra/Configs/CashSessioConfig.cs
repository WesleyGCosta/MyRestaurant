using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infra.Configs
{
    internal class CashSessioConfig : IEntityTypeConfiguration<CashSession>
    {
        public void Configure(EntityTypeBuilder<CashSession> builder)
        {
            builder.ToTable("cash_sessions");

            builder.HasKey(e => e.Id);
            builder.Property(e => e.OpenedAt).IsRequired();
            builder.Property(e => e.OpenedBy).IsRequired();
            builder.Property(e => e.OpeningAmount).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(e => e.ClosedAt).IsRequired(false);
            builder.Property(e => e.ClosedBy).IsRequired(false);
            builder.Property(e => e.ClosingAmount).IsRequired(false).HasColumnType("decimal(18,2)");
        }
    }
}
