namespace Order.API.DTOs;

public record OrderDto(
    int Id,
    string UserName,
    decimal TotalPrice,
    int ProductId,
    int Quantity,
    string Status,
    DateTime CreatedDate);

public record CheckoutOrderDto(
    string UserName,
    decimal TotalPrice,
    int ProductId,
    int Quantity);