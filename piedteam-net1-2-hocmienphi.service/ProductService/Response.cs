namespace piedteam_net1_2_hocmienphi.service.ProductService;

public class Response
{
    public class CreateProductResponse
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public List<Guid> CategoryIds { get; set; }
    }

    public class GetProductItemResponse
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public List<Guid> CategoryIds { get; set; }
    }

    public class GetProductsResponse
    {
        public List<GetProductItemResponse> Items { get; set; } 
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
    }
}
