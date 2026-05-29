namespace ShopApi;

public record CategoryDto(string Name);
public record CategoryResponse(int Id, string Name, int ProductCount);

public record ProductDto(string Name, decimal Price, int Stock, int CategoryId);
public record ProductResponse(int Id, string Name, decimal Price, int Stock, string CategoryName);

public record CustomerDto(string Name, string Email);
public record CustomerResponse(int Id, string Name, string Email);

public record OrderDto(int CustomerId, string ProductName, int Quantity, decimal TotalPrice);
public record OrderResponse(int Id, string CustomerName, string ProductName, int Quantity, decimal TotalPrice, DateTime CreatedAt);
