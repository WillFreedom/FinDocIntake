using System;
using System.Collections.Generic;
using System.Text;

namespace FinDocIntake.Domain
{
    public class Transaction
    {
        public long TransactionId { get; set; } 
        public required long AccountId { get; init; } 
        public required TransactionType TransactionType { get; init; }
        public required Money Amount { 
            get;
            init
            {
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value.Amount);
                field = value;
            }
        }
        public DateOnly ValueDate { get; init; }
        public required string ExternalReference {  get; init; }
        public DateTime CreatedAtUtc { get; init; }
        public Money SignedAmount => TransactionType switch
        {
            TransactionType.Credit => Amount,
            TransactionType.Debit => new Money(-Amount.Amount, Amount.Currency),
            _ => throw new InvalidOperationException($"Unknown transaction type: {TransactionType}")

        };
    }
}
