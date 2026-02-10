namespace Stock.API.Repositories;

public interface IStockRepository
{
    Task<IEnumerable<Entities.Stock>> GetStocks();
    Task<Entities.Stock?> GetStockByProductId(int productId);
    Task UpdateStock(Entities.Stock stock);
}

public class StockRepository(StockContext context) : IStockRepository
{
    private readonly StockContext _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<IEnumerable<Entities.Stock>> GetStocks()
    {
        return await _context.Stocks.ToListAsync();
    }

    public async Task<Entities.Stock?> GetStockByProductId(int productId)
    {
        return await _context.Stocks.FirstOrDefaultAsync(s => s.ProductId == productId);
    }

    public async Task UpdateStock(Entities.Stock stock)
    {
        _context.Stocks.Update(stock);
        await _context.SaveChangesAsync();
    }
}