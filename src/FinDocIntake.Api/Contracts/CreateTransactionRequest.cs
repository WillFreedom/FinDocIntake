namespace FinDocIntake.Api.Contracts;

public record CreateTransactionRequest(string Type, decimal Amount,
    string Currency, string ExternalReference, DateOnly ValueDate);

