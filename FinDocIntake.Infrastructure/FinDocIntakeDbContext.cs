using FinDocIntake.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinDocIntake.Infrastructure
{
    public class FinDocIntakeDbContext : DbContext
    {
        public DbSet<Account> Accounts => Set<Account>();

        public DbSet<Transaction> Transactions => Set<Transaction>();

        public FinDocIntakeDbContext(DbContextOptions<FinDocIntakeDbContext> dbContextOptions)
            : base(dbContextOptions)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Account>(account =>
            {
                account.Property(a => a.AccountNumber)
                .HasMaxLength(20)
                .IsUnicode(false);

                account.Property(a => a.HolderName)
                .HasMaxLength(200);

                account.Property(a => a.BaseCurrency)
                .HasMaxLength(3)
                .IsFixedLength()
                .IsUnicode(false);
            });

            modelBuilder.Entity<Transaction>(transaction =>
            {

                transaction.ComplexProperty(t => t.Amount, money =>
                {
                    money.Property(m => m.Amount)
                        .HasColumnName("Amount")
                        .HasPrecision(19, 4);

                    money.Property(m => m.Currency)
                        .HasColumnName("Currency")
                        .HasMaxLength(3)
                        .IsFixedLength()
                        .IsUnicode(false);
                });

                transaction.Ignore(t => t.SignedAmount);

                transaction.Property(t => t.TransactionType)
                .HasConversion(
                    type => ((char)type).ToString(),
                    value => (TransactionType)value[0])
                .HasMaxLength(1)
                .IsFixedLength()
                .IsUnicode(false);

                transaction.Property(t => t.ExternalReference)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                transaction.Property(t => t.CreatedAtUtc)
                .HasDefaultValueSql("SYSUTCDATETIME()");

                transaction.HasOne<Account>()
                    .WithMany(a => a.Transactions)
                    .HasForeignKey(t => t.AccountId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

        }
    }
}
