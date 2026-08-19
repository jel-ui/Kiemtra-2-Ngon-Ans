namespace piedteam_net1_2_hocmienphi.repository.entity;

public class ProductCategory
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Guid CategoryId { get; set; }
    
    public Category? Category { get; set; }
    public Product? Product { get; set; }
    
}