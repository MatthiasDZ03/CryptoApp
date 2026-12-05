using System.ComponentModel.DataAnnotations;

namespace AccountService.Dtos;




// POST /api/v1/brokerage/execute-trade  
public class ExecuteTradeRequest
{
    public Guid AccountId { get; set; }          // vorher: int mit [Range]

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

public class ExecuteTradeResponse
{
    public Guid AccountId { get; set; }          // vorher: int
    public string Symbol { get; set; } = string.Empty;
    public string Side { get; set; } = string.Empty;
    public decimal TotalCost { get; set; }
    public decimal NewBalance { get; set; }
}