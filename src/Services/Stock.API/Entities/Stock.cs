namespace Stock.API.Entities;

public class Stock
{
    public int Id { get; init; }
    public int ProductId { get; init; }
    public int Count { get; set; }

    [Timestamp]
    public uint RowVersion { get; init; }
}