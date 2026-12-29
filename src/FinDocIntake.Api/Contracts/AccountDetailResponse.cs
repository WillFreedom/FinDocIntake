namespace FinDocIntake.Api.Contracts;

public record AccountDetailResponse(string AccountNumber, string HolderName, 
    string BaseCurrency, DateOnly OpeningDate, DateOnly? ClosingDate);

