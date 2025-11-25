using App.API.Attributes;
using App.Application.Features.Categories;
using App.Application.Features.Categories.Create;
using App.Application.Features.Categories.Update;
using App.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace App.API.Controllers
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [EnableRateLimiting("fixed")]
    [ApiController]


    public class CategoriesController(ICategoryService categoryService) : CustomBaseController
    {
        [HttpGet]
        [RequirePermission("Category.Read")]
        public async Task<IActionResult> GetAll() => CreateActionResult(await categoryService.GetAllListAsync());

        [HttpGet("{id:int}")]
        [RequirePermission("Category.Read")]
        public async Task<IActionResult> GetId(int id) => CreateActionResult(await categoryService.GetByIdAsync(id));

        [HttpGet("{id:int}/products")]
        [RequirePermission("Category.Read")]
        public async Task<IActionResult> GetCategoryWithProducts(int id) =>
            CreateActionResult(await categoryService.GetCategoryWithProductsAsync(id));

        [HttpGet("products")]
        [RequirePermission("Category.Read")]
        public async Task<IActionResult> GetCategoryWithProductsList() =>
            CreateActionResult(await categoryService.GetCategoryWithProductsAsync());

        [HttpPost]
        [RequirePermission("Category.Create")]
        [EnableRateLimiting("token")]
        public async Task<IActionResult> Create(CreateCategoryRequest request) =>
            CreateActionResult(await categoryService.CreateAsync(request));

        [ServiceFilter(typeof(NotFoundFilter<Category, int>))]
        [HttpPut("{id:int}")]
        [RequirePermission("Category.Update")]
        public async Task<IActionResult> Update(int id, UpdateCategoryRequest request) =>
            CreateActionResult(await categoryService.UpdateAsync(id, request));

        [ServiceFilter(typeof(NotFoundFilter<Category, int>))]
        [HttpDelete("{id:int}")]
        [RequirePermission("Category.Delete")]
        public async Task<IActionResult> Delete(int id) => CreateActionResult(await categoryService.DeleteAsync(id));
    }
}