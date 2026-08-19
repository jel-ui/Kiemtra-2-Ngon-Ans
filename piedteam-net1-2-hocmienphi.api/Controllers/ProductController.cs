using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using piedteam_net1_2_hocmienphi.service.Models;
using ProductService = piedteam_net1_2_hocmienphi.service.ProductService;

namespace piedteam_net1_2_hocmienphi.api.Controllers;

[ApiController]
[Route("api/v1/products")]
public class ProductController : ControllerBase
{
    private readonly ProductService.IService _productService;

    public ProductController(ProductService.IService productService)
    {
        _productService = productService;
    }

    [Authorize(Roles = "seller")]
    [HttpPost]
    public async Task<IActionResult> CreateProduct(ProductService.Request.CreateProductRequest request)
    {
        var userIdText = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdText, out var userId))
        {
            throw new UnauthorizedAccessException("Token not available");
        }

        var result = await _productService.CreateProduct(userId, request);

        return Created("", ResponseBuilder.SuccessResponse(result,
            "Create Successfully",
            HttpContext.TraceIdentifier));
    }

    [Authorize(Roles = "user,seller")]
    [HttpGet]
    public async Task<IActionResult> GetProducts(
        [FromQuery] ProductService.Request.GetProductsRequest request)
    {
        var userIdText =
            User.FindFirstValue(ClaimTypes.NameIdentifier);
        var role =
            User.FindFirstValue(ClaimTypes.Role);

        if (!Guid.TryParse(userIdText, out var userId))
            throw new UnauthorizedAccessException("Token not available");

        if (string.IsNullOrWhiteSpace(role))
            throw new UnauthorizedAccessException("Token doesn't have role");

        var result = await _productService.GetProducts(userId, role, request);

        return Ok(ResponseBuilder.SuccessResponse(result,
            "Lấy danh sách sản phẩm thành công",
            HttpContext.TraceIdentifier));
    }
}
