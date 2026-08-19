namespace piedteam_net1_2_hocmienphi.repository.entity;

public class Order
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Name { get; set; }
    public string Status { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime CreateAtUtc { get; set; }
    
    public User User { get; set; }
    public ICollection<OrderDetail> OrderDetails { get; set; }
}