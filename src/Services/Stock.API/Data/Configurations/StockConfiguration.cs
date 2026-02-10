namespace Stock.API.Data.Configurations;

public sealed class StockConfiguration : IEntityTypeConfiguration<Entities.Stock>
{
    public void Configure(EntityTypeBuilder<Entities.Stock> builder)
    {
        builder.Property(s => s.RowVersion)
            .IsRowVersion();

        builder.HasData(
            new Entities.Stock { Id = 1, ProductId = 1, Count = 100 },
            new Entities.Stock { Id = 2, ProductId = 2, Count = 50 }
        );
    }
}