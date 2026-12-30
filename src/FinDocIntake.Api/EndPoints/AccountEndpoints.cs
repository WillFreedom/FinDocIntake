using FinDocIntake.Api.Contracts;
using FinDocIntake.Domain;
using FinDocIntake.Infrastructure;
using Microsoft.Data.SqlClient;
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

        group.MapPost("/{accountNumber}/transactions", async (
        string accountNumber,
        CreateTransactionRequest request,
        FinDocIntakeDbContext db,
        CancellationToken ct) =>
        {
            var account = await db.Accounts
            .Where(a => a.AccountNumber == accountNumber)
            .Select(a => new { a.AccountId, a.ClosedOn })
            .SingleOrDefaultAsync(ct);

            if (account is null)
                return Results.NotFound();
            if (account.ClosedOn is not null)
                return Results.Conflict($"Account '{accountNumber}' is closed.");

            TransactionType? type = request.Type switch
            {
                "Credit" => TransactionType.Credit,
                "Debit" => TransactionType.Debit,
                _ => null
            };

            if (type is null)
                return Results.BadRequest("Type must be 'Credit' or 'Debit'.");

            var transaction = new Transaction
            {
                AccountId = account.AccountId, 
                Amount = new Money (request.Amount, request.Currency),
                ExternalReference = request.ExternalReference,
                TransactionType = type.Value,
                ValueDate = request.ValueDate!.Value
            };

            db.Transactions.Add(transaction);
            try
            {
                await db.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                return Results.Conflict(
                    $"A transaction with reference '{request.ExternalReference}' already exists for this account.");
            }

            var response = new TransactionResponse(
                transaction.ExternalReference,
                transaction.TransactionType.ToString(),
                transaction.Amount.Amount,
                transaction.Amount.Currency,
                transaction.ValueDate,
                transaction.SignedAmount.Amount);

            return Results.Created($"/accounts/{accountNumber}/transactions", response);
        });
    }
}