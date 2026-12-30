using System.ComponentModel.DataAnnotations;

namespace FinDocIntake.Api.Contracts;

public record CreateTransactionRequest(
    [Required] string Type,
    [Range(0.0001, 999_999_999_999)] decimal Amount,
    [Required, RegularExpression("^[A-Z]{3}$")] string Currency,
    [Required, StringLength(50)] string ExternalReference,
    [Required] DateOnly? ValueDate);