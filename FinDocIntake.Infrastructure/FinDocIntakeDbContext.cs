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
            
        }
    }
}
