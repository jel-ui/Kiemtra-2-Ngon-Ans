namespace piedteam_net1_2_hocmienphi.repository.entity;

public class Product
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    
    public User? User { get; set; }
    public ICollection<OrderDetail> OrderDetails { get; set; }
    public ICollection<ProductCategory> ProductCategories { get; set; }
}