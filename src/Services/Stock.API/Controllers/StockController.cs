namespace Stock.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[EnableRateLimiting("fixed")]
public class StockController(IStockRepository repository) : ControllerBase
{
    private readonly IStockRepository _repository = repository ?? throw new ArgumentNullException(nameof(repository));

    [HttpGet("stocks")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<StockDto>))]
    public async Task<IActionResult> Stocks()
    {
        var stocks = await _repository.GetStocks();
        var stockDtos = stocks.Select(s => new StockDto(s.Id, s.ProductId, s.Count));
        return Ok(stockDtos);
    }
}