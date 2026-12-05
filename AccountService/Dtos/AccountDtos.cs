using System.ComponentModel.DataAnnotations;

namespace AccountService.Dtos;

// POST /api/v1/accounts  
public class CreateAccountDto
{
    [Required]
    [StringLength(30, MinimumLength = 3)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Range(0, 1_000_000_000)]
    public decimal InitialBalance { get; set; }
}

// PUT /api/v1/accounts/{id}  (Account ändern)
public class UpdateAccountDto
{
    [Required]
    [StringLength(30, MinimumLength = 3)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}

// Antwort für GET/POST (das, was der Client sieht)
public class AccountResponseDto
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public decimal CashBalance { get; set; }
    public string Currency { get; set; } = "EUR";
}

// POST /api/v1/brokerage/execute-trade  
public class ExecuteTradeRequest
{
    [Range(1, int.MaxValue)]
    public int AccountId { get; set; }

    [Required]
    [StringLength(10, MinimumLength = 1)]
    public string Symbol { get; set; } = string.Empty;

    [Required]
    [RegularExpression("^(BUY|SELL)$", ErrorMessage = "Side must be BUY or SELL.")]
    public string Side { get; set; } = string.Empty;

    [Range(0.00000001, 1_000_000_000)]
    public decimal Quantity { get; set; }

    [Range(0.00000001, 1_000_000_000)]
    public decimal Price { get; set; }
}

// POST /api/v1/brokerage/execute-trade  
public class ExecuteTradeResponse
{
    public int AccountId { get; set; }
    public string Symbol { get; set; } = string.Empty;
    public string Side { get; set; } = string.Empty;
    public decimal TotalCost { get; set; }
    public decimal NewBalance { get; set; }
}