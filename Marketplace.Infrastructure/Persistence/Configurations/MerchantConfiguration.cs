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
    public class MerchantConfiguration : IEntityTypeConfiguration<Merchant>
    {
        public void Configure(EntityTypeBuilder<Merchant> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.StoreName)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(x => x.WalletNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(x => x.CommissionRate)
                .HasColumnType("decimal(5,2)");

            builder.Property(x => x.TotalEarnings)
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.PendingPayout)
                .HasColumnType("decimal(18,2)");

            // One-to-Many مع Products
            builder.HasMany(x => x.Products)
                .WithOne(x => x.Merchant)
                .HasForeignKey(x => x.MerchantId)
                .OnDelete(DeleteBehavior.Cascade);

            // One-to-Many مع Payouts
            builder.HasMany(x => x.Payouts)
                .WithOne(x => x.Merchant)
                .HasForeignKey(x => x.MerchantId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}