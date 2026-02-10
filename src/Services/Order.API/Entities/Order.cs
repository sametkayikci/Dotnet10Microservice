namespace Order.API.Entities;

public class Order
{
    public int Id { get; set; }
    public string UserName { get; set; }
    public decimal TotalPrice { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public string Status { get; set; } // See OrderStatusConstants
    public DateTime CreatedDate { get; set; }
}