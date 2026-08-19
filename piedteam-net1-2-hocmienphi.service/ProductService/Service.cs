using Microsoft.EntityFrameworkCore;
using piedteam_net1_2_hocmienphi.repository;
using piedteam_net1_2_hocmienphi.repository.entity;

namespace piedteam_net1_2_hocmienphi.service.ProductService;

public class Service : IService
{
    private readonly AppDbContext _appDbContext;
    
    public Service(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<Response.CreateProductResponse> CreateProduct(Guid userId, Request.CreateProductRequest request)
    {

        var sellerExists = await _appDbContext.Users.AnyAsync(x =>
            x.Id == userId &&
            x.Role == "seller" &&
            x.IsDeleted == false);

        if (!sellerExists)
            throw new UnauthorizedAccessException("Seller already exists");

        var categoryCount = await _appDbContext.Categories.CountAsync(x =>
            request.CategoryIds.Contains(x.Id));

        await using var transaction =
            await _appDbContext.Database.BeginTransactionAsync();

        try
        {
            var product = new Product
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Name = request.Name,
                Description = request.Description,
                Price = request.Price
            };

            var productCategories = request.CategoryIds
                .Select(categoryId => new ProductCategory
                {
                    Id = Guid.NewGuid(),
                    ProductId = product.Id,
                    CategoryId = categoryId
                })
                .ToList();

            _appDbContext.Products.Add(product);
            _appDbContext.ProductCategories.AddRange(productCategories);

            await _appDbContext.SaveChangesAsync();
            await transaction.CommitAsync();

            return new Response.CreateProductResponse
            {
                Id = product.Id,
                UserId = product.UserId,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                CategoryIds = request.CategoryIds
            };
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
        
    }

    public async Task<Response.GetProductsResponse> GetProducts(Guid userId, string role, Request.GetProductsRequest request)
    {

        var query = _appDbContext.Products.AsNoTracking().AsQueryable();

        if (role == "seller")
        {
            query = query.Where(x => x.UserId == userId);
        }
        else if (role != "user")
        {
            throw new UnauthorizedAccessException("Role không hợp lệ");
        }

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            query = query.Where(x =>
                x.Name.Contains(request.SearchTerm) ||
                (x.Description != null &&
                 x.Description.Contains(request.SearchTerm)));
        }

        var totalItems = await query.CountAsync();

        var items = await query
            .OrderBy(x => x.Price)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(x => new Response.GetProductItemResponse
            {
                Id = x.Id,
                UserId = x.UserId,
                Name = x.Name,
                Description = x.Description,
                Price = x.Price,
                CategoryIds = x.ProductCategories
                    .Select(pc => pc.CategoryId)
                    .ToList()
            })
            .ToListAsync();

        var totalPages = (int)Math.Ceiling(totalItems / (double)request.PageSize);

        return new Response.GetProductsResponse
        {
            Items = items,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalItems = totalItems,
            TotalPages = totalPages
        };
    }
}

