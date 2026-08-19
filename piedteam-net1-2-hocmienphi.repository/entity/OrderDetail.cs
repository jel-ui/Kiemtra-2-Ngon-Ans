namespace piedteam_net1_2_hocmienphi.repository.entity;

public class OrderDetail
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    
    public Order Order { get; set; }
    public Product Product { get; set; }
    
}