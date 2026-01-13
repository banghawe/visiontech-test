using Microsoft.AspNetCore.Mvc;
using SimpleRestApi.DTOs;
using SimpleRestApi.Services;

namespace SimpleRestApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    /// <summary>
    /// Gets all products with pagination
    /// </summary>
    /// <param name="paginationParams">Pagination parameters (page number and page size)</param>
    /// <remarks>
    /// Returns a paginated list of products sorted by creation date (newest first).
    ///
    /// Query parameters:
    /// - page: Page number (default: 1, min: 1)
    /// - pageSize: Items per page (default: 10, min: 1, max: 100)
    ///
    /// Example: GET /api/products?page=2&amp;pageSize=20
    /// </remarks>
    /// <response code="200">Returns the paginated list of products</response>
    /// <response code="400">Invalid pagination parameters</response>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResponse<ProductDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PaginatedResponse<ProductDto>>> GetAll([FromQuery] PaginationParams paginationParams)
    {
        var products = await _productService.GetAllAsync(paginationParams);
        return Ok(products);
    }

    /// <summary>
    /// Gets a product by ID
    /// </summary>
    /// <param name="id">The product ID</param>
    /// <response code="200">Returns the product</response>
    /// <response code="404">Product not found</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDto>> GetById(int id)
    {
        var product = await _productService.GetByIdAsync(id);

        if (product is null)
        {
            return NotFound();
        }

        return Ok(product);
    }

    /// <summary>
    /// Creates a new product
    /// </summary>
    /// <param name="request">The product data</param>
    /// <remarks>
    /// Sample request:
    ///
    ///     POST /api/products
    ///     {
    ///         "name": "Laptop Pro",
    ///         "description": "High-performance laptop",
    ///         "price": 999.99
    ///     }
    /// </remarks>
    /// <response code="201">Product created successfully</response>
    /// <response code="400">Invalid input data</response>
    [HttpPost]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProductDto>> Create([FromBody] CreateProductRequest request)
    {
        var product = await _productService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    /// <summary>
    /// Updates an existing product
    /// </summary>
    /// <param name="id">The product ID to update</param>
    /// <param name="request">The updated product data</param>
    /// <response code="200">Product updated successfully</response>
    /// <response code="400">Invalid input data</response>
    /// <response code="404">Product not found</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProductDto>> Update(int id, [FromBody] UpdateProductRequest request)
    {
        var product = await _productService.UpdateAsync(id, request);

        if (product is null)
        {
            return NotFound();
        }

        return Ok(product);
    }

    /// <summary>
    /// Deletes a product
    /// </summary>
    /// <param name="id">The product ID to delete</param>
    /// <response code="204">Product deleted successfully</response>
    /// <response code="404">Product not found</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _productService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
