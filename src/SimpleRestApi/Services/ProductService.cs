using Microsoft.EntityFrameworkCore;
using SimpleRestApi.Data;
using SimpleRestApi.DTOs;
using SimpleRestApi.Mappings;

namespace SimpleRestApi.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _context;

    public ProductService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PaginatedResponse<ProductDto>> GetAllAsync(PaginationParams paginationParams)
    {
        var query = _context.Products
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAt);

        var totalItems = await query.CountAsync();

        var products = await query
            .Skip(paginationParams.Skip)
            .Take(paginationParams.PageSize)
            .ToListAsync();

        var totalPages = (int)Math.Ceiling(totalItems / (double)paginationParams.PageSize);

        return new PaginatedResponse<ProductDto>
        {
            Items = products.Select(p => p.ToDto()),
            Page = paginationParams.Page,
            PageSize = paginationParams.PageSize,
            TotalItems = totalItems,
            TotalPages = totalPages
        };
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

        return product?.ToDto();
    }

    public async Task<ProductDto> CreateAsync(CreateProductRequest request)
    {
        var product = request.ToEntity();

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return product.ToDto();
    }

    public async Task<ProductDto?> UpdateAsync(int id, UpdateProductRequest request)
    {
        var product = await _context.Products.FindAsync(id);

        if (product is null)
        {
            return null;
        }

        product.UpdateFrom(request);
        await _context.SaveChangesAsync();

        return product.ToDto();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if (product is null)
        {
            return false;
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return true;
    }
}
