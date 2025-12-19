using Core.Entities;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

public class ProductsController(IUnitOfWork unitOfWork) : BaseApiController
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Product>>> GetProducts(
        [FromQuery] ProductSpecificationParams productSpecificationParams)
    {
        var specification = new ProductSpecification(productSpecificationParams);

        return await CreatePagedResult(unitOfWork.Repository<Product>(), specification,
            productSpecificationParams.PageIndex,
            productSpecificationParams.PageSize);
    }

    [HttpGet("{id:int}")] // api/products/1
    public async Task<ActionResult<Product>> GetProduct(int id)
    {
        var product = await unitOfWork.Repository<Product>().GetByIdAsync(id);
        return product == null ? NotFound() : product;
    }

    [HttpGet("brands")]
    public async Task<ActionResult<IReadOnlyList<string>>> GetBrands()
    {
        var specification = new BrandListSpecification();
        var products = await unitOfWork.Repository<Product>().GetAllWithSpec(specification);
        return Ok(products);
    }

    [HttpGet("types")]
    public async Task<ActionResult<IReadOnlyList<string>>> GetTypes()
    {
        var specification = new TypeListSpecification();
        var products = await unitOfWork.Repository<Product>().GetAllWithSpec(specification);
        return Ok(products);
    }

    [HttpPost]
    public async Task<ActionResult<Product>> CreateProduct(Product product)
    {
        unitOfWork.Repository<Product>().Add(product);

        if (await unitOfWork.Complete())
            return CreatedAtAction("GetProduct", new { id = product.Id }, product);

        await unitOfWork.Complete();
        return BadRequest("Error creating the product");
    }

    [HttpPut("{id:int}")] // api/products/1
    public async Task<ActionResult> UpdateProduct(int id, Product product)
    {
        if (product.Id != id || !_DoesProductExists(id))
            return BadRequest("Cannot update this product!");

        unitOfWork.Repository<Product>().Update(product);
        if (await unitOfWork.Complete()) return NoContent();

        return BadRequest("Error updating the product");
    }

    [HttpDelete("{id:int}")] // api/products/1
    public async Task<ActionResult> DeleteProduct(int id)
    {
        var productToRemove = await unitOfWork.Repository<Product>().GetByIdAsync(id);

        if (productToRemove == null) return NotFound();

        unitOfWork.Repository<Product>().Remove(productToRemove);
        if (await unitOfWork.Complete()) return NoContent();

        return BadRequest("Error deleting the product");
    }

    private bool _DoesProductExists(int id)
    {
        return unitOfWork.Repository<Product>().Exists(id);
    }
}