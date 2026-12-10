namespace GomixBakery.Domain.Entities;

public class OrderItem
{
    public int Id { get; set; }
    public Order? Order { get; set; }
    public int OrderId { get; set; }
    public Bread? Bread { get; set; }
    public int BreadId { get; set; }
    public int Quantity { get; set; }
    public int UnitPrice { get; set; }
}