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
        .Include(a => a.Transactions)
        .AsNoTracking()
        .OrderBy(a => a.AccountNumber)
        .ToListAsync(ct));

        group.MapGet("/{accountNumber}", async (FinDocIntakeDbContext db, CancellationToken ct, string accountNumber) =>
        {
            var account = await db.Accounts.AsNoTracking().SingleOrDefaultAsync(a => a.AccountNumber == accountNumber, ct);

            return account is null
                ? Results.NotFound()
                : Results.Ok(account);
        });
    }
}