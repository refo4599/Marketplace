using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Marketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Marketplace.Infrastructure.Persistence.Configurations
{
    public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Amount)
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.CommissionAmount)
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.MerchantAmount)
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.GatewayReference)
                .HasMaxLength(100);

            builder.HasIndex(x => x.GatewayReference)
                .IsUnique();

            // One-to-One مع Payout
            builder.HasOne(x => x.Payout)
                .WithOne(x => x.Transaction)
                .HasForeignKey<MerchantPayout>(x => x.TransactionId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}