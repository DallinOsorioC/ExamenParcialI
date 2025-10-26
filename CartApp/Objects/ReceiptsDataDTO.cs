using CartApp.Models;

public record ReceiptsDataDTO(
    decimal Subtotal,
    decimal Total,
    decimal Discount,
    decimal Vat,
    decimal Shipping,
    decimal Fragile,
    List<Item> Items
);
