using App.API.Attributes;
using App.Application.Features.Products;
using App.Application.Features.Products.Create;
using App.Application.Features.Products.Update;
using App.Application.Features.Products.UpdateStock;
using App.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace App.API.Controllers
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    [EnableRateLimiting("fixed")]
    public class ProductsController(IProductService productService) : CustomBaseController
    {
        [HttpGet]
        [RequirePermission("Product.Read")]
        [EnableRateLimiting("sliding")]
        public async Task<IActionResult> GetAll() => CreateActionResult(await productService.GetAllListAsync());


        [HttpGet("{pageNumber:int}/{pageSize:int}")]
        [RequirePermission("Product.Read")]
        [EnableRateLimiting("sliding")]
        public async Task<IActionResult> GetPagedAll(int pageNumber, int pageSize) =>
            CreateActionResult(await productService.GetPagedAllListAsync(pageNumber, pageSize));

        [HttpGet("{id:int}")]
        [RequirePermission("Product.Read")]
        public async Task<IActionResult> GetById(int id) => CreateActionResult(await productService.GetByIdAsync(id));


        [HttpPost]
        [RequirePermission("Product.Create")]
        [EnableRateLimiting("token")]
        public async Task<IActionResult> Create(CreateProductRequest request)
        {
            return CreateActionResult(await productService.CreateAsync(request));
        }

        [ServiceFilter(typeof(NotFoundFilter<Product, int>))]
        [HttpPut("{id:int}")]
        [RequirePermission("Product.Update")]
       
        public async Task<IActionResult> Update(int id, UpdateProductRequest request) =>
            CreateActionResult(await productService.UpdateAsync(id, request));

        [HttpPatch("stock")]
        [RequirePermission("Product.UpdateStock")]
        [EnableRateLimiting("concurrency")]
        public async Task<IActionResult> UpdateStock(UpdateProductStockRequest request) =>
            CreateActionResult(await productService.UpdateStockAsync(request));


        [ServiceFilter(typeof(NotFoundFilter<Product, int>))]
        [HttpDelete("{id:int}")]
        [RequirePermission("Product.Delete")]
        [EnableRateLimiting("sliding")]
        public async Task<IActionResult> Delete(int id) => CreateActionResult(await productService.DeleteAsync(id));
    }
}


