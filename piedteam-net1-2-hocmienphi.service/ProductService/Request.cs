namespace piedteam_net1_2_hocmienphi.service.ProductService;

public class Request
{
    public class CreateProductRequest
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public List<Guid> CategoryIds { get; set; }
    }
    
    public class GetProductsRequest
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string? SearchTerm  {get; set;}
    }
}