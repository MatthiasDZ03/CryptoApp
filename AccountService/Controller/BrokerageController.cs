using AccountService.Auth;
using AccountService.Data;
using AccountService.Dtos;
using AccountService.Models;
using Microsoft.AspNetCore.Mvc;

namespace AccountService.Controllers;

[ApiController]
[Route("api/v1/brokerage")]
public class BrokerageController : ControllerBase
{
    private readonly AccountDbContext _db;

    public BrokerageController(AccountDbContext db)
    {
        _db = db;
    }

    // POST /api/v1/brokerage/execute-trade
    [HttpPost("execute-trade")]
    [ApiKey] // verändert Geld, deshalb abgesichert wie Deposit/Withdraw
    public async Task<ActionResult<ExecuteTradeResponse>> ExecuteTrade(ExecuteTradeRequest request)
    {
        var account = await _db.Accounts.FindAsync(request.AccountId);
        if (account == null)
        {
            return NotFound();
        }

        if (account.Status != AccountStatus.Active)
        {
            return Problem(detail: "Konto ist nicht aktiv.",
                statusCode: StatusCodes.Status422UnprocessableEntity);
        }

        var totalCost = request.Quantity * request.Price;

        if (request.Side == "BUY")
        {
            if (totalCost > account.Balance)
            {
                return Problem(detail: "Nicht genug Guthaben.",
                    statusCode: StatusCodes.Status422UnprocessableEntity);
            }
            account.Balance -= totalCost;
        }
        else // SELL
        {
            account.Balance += totalCost;
        }

        await _db.SaveChangesAsync();

        return Ok(new ExecuteTradeResponse
        {
            AccountId = account.Id,
            Symbol = request.Symbol.ToUpperInvariant(),
            Side = request.Side,
            TotalCost = totalCost,
            NewBalance = account.Balance
        });
    }
}