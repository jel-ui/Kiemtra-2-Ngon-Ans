namespace piedteam_net1_2_hocmienphi.repository.entity;

public class User
{
    public Guid Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string Role { get; set; }
    public bool IsDeleted { get; set; }
    public string Password { get; set; }
    
    public ICollection<Product> Products { get; set; }
    public ICollection<Order> Orders { get; set; }
    
}