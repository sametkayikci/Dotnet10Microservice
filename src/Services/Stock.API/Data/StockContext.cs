namespace Stock.API.Data;

public class StockContext(DbContextOptions<StockContext> options) : DbContext(options)
{
    public DbSet<Entities.Stock> Stocks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.AddInboxStateEntity();
        modelBuilder.AddOutboxMessageEntity();
        modelBuilder.AddOutboxStateEntity();

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(StockContext).Assembly);
    }
}