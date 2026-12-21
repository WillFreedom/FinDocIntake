namespace FinDocIntake.Domain;

public record Money
{
    public decimal Amount { get; }
    public string Currency { get; }

    public Money(decimal amount, string currency)
    {
        if (currency is not [>= 'A' and <= 'Z', >= 'A' and <= 'Z', >= 'A' and <= 'Z'])
            throw new ArgumentException("Currency must be a 3-letter ISO code.", nameof(currency));
        Amount = amount;
        Currency = currency;
    }
}