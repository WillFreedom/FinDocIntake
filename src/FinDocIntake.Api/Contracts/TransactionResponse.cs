namespace FinDocIntake.Api.Contracts;

public record TransactionResponse(string ExternalReference, string Type, decimal Amount, 
    string Currency, DateOnly ValueDate, decimal SignedAmount);

