namespace Order.API.Repositories;

public interface IOrderRepository
{
    Task<IEnumerable<Entities.Order>> GetOrders();
    Task<Entities.Order> GetOrderById(int id);
    Task<Entities.Order> CreateOrder(Entities.Order order);
    Task UpdateOrder(Entities.Order order);
}

public class OrderRepository(OrderContext context) : IOrderRepository
{
    private readonly OrderContext _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<IEnumerable<Entities.Order>> GetOrders()
    {
        return await _context.Orders.ToListAsync();
    }

    public async Task<Entities.Order> GetOrderById(int id)
    {
        return (await _context.Orders.FindAsync(id))!;
    }

    public async Task<Entities.Order> CreateOrder(Entities.Order order)
    {
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        return order;
    }

    public async Task UpdateOrder(Entities.Order order)
    {
        _context.Entry(order).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }
}