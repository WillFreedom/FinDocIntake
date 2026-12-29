using FinDocIntake.Api.Contracts;
using FinDocIntake.Domain;
using FinDocIntake.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace FinDocIntake.Api.Endpoints;

public static class AccountEndpoints
{
    public static void MapAccountEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/accounts");

        group.MapGet("/", async (FinDocIntakeDbContext db, CancellationToken ct) =>
        await db.Accounts
        .AsNoTracking()
        .OrderBy(a => a.AccountNumber)
        .Select(a => new AccountSummaryResponse(
            a.AccountNumber,
            a.HolderName,
            a.BaseCurrency,
            a.ClosedOn == null))
        .ToListAsync(ct));

        group.MapGet("/{accountNumber}", async (FinDocIntakeDbContext db, CancellationToken ct, string accountNumber) =>
        {
            var account = await db.Accounts
            .Where(a => a.AccountNumber == accountNumber)
            .Select(a => new AccountDetailResponse(
                a.AccountNumber, a.HolderName, a.BaseCurrency, a.OpenedOn, a.ClosedOn))
            .SingleOrDefaultAsync(ct);

            return account is null
                ? Results.NotFound()
                : Results.Ok(account);
        });

        group.MapGet("/{accountNumber}/transactions", async (FinDocIntakeDbContext db, CancellationToken ct, string accountNumber) =>
        {
            var accountId = await db.Accounts
                .Where(a => a.AccountNumber == accountNumber)
                .Select(a => (long?)a.AccountId)
                .SingleOrDefaultAsync(ct);

            if (accountId is null)
                return Results.NotFound();

            var transactions = await db.Transactions
                .Where(t => t.AccountId == accountId)
                .OrderBy(t => t.ValueDate)
                .ThenBy(t => t.TransactionId)
                .Select(t => new TransactionResponse(
                    t.ExternalReference,
                    t.TransactionType == TransactionType.Credit ? "Credit" : "Debit",
                    t.Amount.Amount,
                    t.Amount.Currency,
                    t.ValueDate,
                    t.TransactionType == TransactionType.Credit ? t.Amount.Amount : -t.Amount.Amount
                    ))
                .ToListAsync(ct);

            return Results.Ok(transactions);
        });
    }
}