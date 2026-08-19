namespace piedteam_net1_2_hocmienphi.repository.entity;

public class Category
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public Guid? ParentId {get; set;}
    
    public Category Parent { get; set; }
    public ICollection<ProductCategory> ProductCategories { get; set; }
    public ICollection<Category> Children { get; set; }
}