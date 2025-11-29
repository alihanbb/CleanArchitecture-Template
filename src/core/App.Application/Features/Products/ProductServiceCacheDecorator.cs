using App.Application;
using App.Application.Contracts.Caching;
using App.Application.Features.Products;
using App.Application.Features.Products.Create;
using App.Application.Features.Products.Update;
using App.Application.Features.Products.UpdateStock;
using App.Application.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace App.Services.Products
{
   
    public class ProductServiceCacheDecorator : IProductService
    {
        private readonly IProductService _innerService;
        private readonly ICacheService _cacheService;
        private readonly ILogger<ProductServiceCacheDecorator> _logger;
        private readonly TimeSpan _cacheExpiration;

        private const string ProductByIdKeyPrefix = "product";
        private const string AllProductsKey = "products:all";
        private const string PagedProductsKeyPrefix = "products:page";

        public ProductServiceCacheDecorator(
            IProductService innerService,
            ICacheService cacheService,
            ILogger<ProductServiceCacheDecorator> logger,
            IOptions<CacheOptions> cacheOptions)
        {
            _innerService = innerService;
            _cacheService = cacheService;
            _logger = logger;
            _cacheExpiration = TimeSpan.FromMinutes(cacheOptions.Value.ProductCacheExpirationMinutes);
        }

        public async Task<ServiceResult<ProductDto?>> GetByIdAsync(int id)
        {
            var cacheKey = $"{ProductByIdKeyPrefix}:{id}";
            
            // Try to get from cache
            var cachedResult = await _cacheService.GetAsync<ServiceResult<ProductDto?>>(cacheKey);
            if (cachedResult != null)
            {
                _logger.LogInformation("Retrieved product {ProductId} from cache", id);
                return cachedResult;
            }

            var result = await _innerService.GetByIdAsync(id);

            if (result.IsSuccess && result.Data != null)
            {
                await _cacheService.SetAsync(cacheKey, result, _cacheExpiration);
                _logger.LogInformation("Cached product {ProductId}", id);
            }

            return result;
        }

        public async Task<ServiceResult<List<ProductDto>>> GetAllListAsync()
        {
            var cachedResult = await _cacheService.GetAsync<ServiceResult<List<ProductDto>>>(AllProductsKey);
            if (cachedResult != null)
            {
                _logger.LogInformation("Retrieved all products from cache");
                return cachedResult;
            }

            var result = await _innerService.GetAllListAsync();

            if (result.IsSuccess)
            {
                await _cacheService.SetAsync(AllProductsKey, result, _cacheExpiration);
                _logger.LogInformation("Cached all products");
            }

            return result;
        }

        public async Task<ServiceResult<List<ProductDto>>> GetPagedAllListAsync(int pageNumber, int pageSize)
        {
            var cacheKey = $"{PagedProductsKeyPrefix}:{pageNumber}:{pageSize}";
            
            var cachedResult = await _cacheService.GetAsync<ServiceResult<List<ProductDto>>>(cacheKey);
            if (cachedResult != null)
            {
                _logger.LogInformation("Retrieved paged products (page:{PageNumber}, size:{PageSize}) from cache", 
                    pageNumber, pageSize);
                return cachedResult;
            }

            var result = await _innerService.GetPagedAllListAsync(pageNumber, pageSize);

            if (result.IsSuccess)
            {
                await _cacheService.SetAsync(cacheKey, result, _cacheExpiration);
                _logger.LogInformation("Cached paged products (page:{PageNumber}, size:{PageSize})", 
                    pageNumber, pageSize);
            }

            return result;
        }

        public async Task<ServiceResult<List<ProductDto>>> GetTopPriceProductsAsync(int count)
        {
            var cacheKey = $"products:topprice:{count}";
            
            var cachedResult = await _cacheService.GetAsync<ServiceResult<List<ProductDto>>>(cacheKey);
            if (cachedResult != null)
            {
                _logger.LogInformation("Retrieved top {Count} price products from cache", count);
                return cachedResult;
            }

            var result = await _innerService.GetTopPriceProductsAsync(count);

            if (result.IsSuccess)
            {
                await _cacheService.SetAsync(cacheKey, result, _cacheExpiration);
                _logger.LogInformation("Cached top {Count} price products", count);
            }

            return result;
        }
        public async Task<ServiceResult<CreateProductResponse>> CreateAsync(CreateProductRequest request)
        {
            var result = await _innerService.CreateAsync(request);

            if (result.IsSuccess)
            {
                await InvalidateProductCaches();
                _logger.LogInformation("Invalidated product caches after creating product");
            }

            return result;
        }

        public async Task<ServiceResult> UpdateAsync(int id, UpdateProductRequest request)
        {
            var result = await _innerService.UpdateAsync(id, request);

            if (result.IsSuccess)
            {
                await InvalidateProductCaches(id);
                _logger.LogInformation("Invalidated product caches after updating product {ProductId}", id);
            }

            return result;
        }

        public async Task<ServiceResult> UpdateStockAsync(UpdateProductStockRequest request)
        {
            var result = await _innerService.UpdateStockAsync(request);

            if (result.IsSuccess)
            {
                await InvalidateProductCaches(request.ProductId);
                _logger.LogInformation("Invalidated product caches after updating stock for product {ProductId}", 
                    request.ProductId);
            }

            return result;
        }

        public async Task<ServiceResult> DeleteAsync(int id)
        {
            var result = await _innerService.DeleteAsync(id);

            if (result.IsSuccess)
            {
                await InvalidateProductCaches(id);
                _logger.LogInformation("Invalidated product caches after deleting product {ProductId}", id);
            }

            return result;
        }

        private async Task InvalidateProductCaches(int? productId = null)
        {
            if (productId.HasValue)
            {
                var cacheKey = $"{ProductByIdKeyPrefix}:{productId.Value}";
                await _cacheService.RemoveAsync(cacheKey);
            }

            await _cacheService.RemoveAsync(AllProductsKey);
            
        }
    }
}
