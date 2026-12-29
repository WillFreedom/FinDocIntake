namespace FinDocIntake.Api.Contracts;

public record AccountSummaryResponse(
    string AccountNumber,
    string HolderName,
    string BaseCurrency,
    bool IsOpen);