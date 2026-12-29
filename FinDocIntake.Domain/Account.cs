namespace FinDocIntake.Domain;

public class Account
{
    public long AccountId { get; set; }
    public required string  AccountNumber { get; set; }
    public required string HolderName { get; set; }
    public required string BaseCurrency { get; set; }
    public DateOnly OpenedOn { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateOnly? ClosedOn { get; set; }

    public ICollection<Transaction> Transactions { get; } = [];
}