namespace piedteam_net1_2_hocmienphi.service.ProductService;

public interface IService
{
    Task<Response.CreateProductResponse> CreateProduct(Guid userId, Request.CreateProductRequest request);
    Task<Response.GetProductsResponse> GetProducts(Guid userId, string role, Request.GetProductsRequest request);
}
