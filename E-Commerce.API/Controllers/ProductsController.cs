using E_Commerce.Application.Common;
using E_Commerce.Application.DTOS.Products;
using E_Commerce.Application.Services;
using E_Commerce.Domain.Entites.Products;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(ProductService productservice) : APIBaseController
    {
        #region Get All Products
        [HttpGet]
        [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
       
          public async Task<ActionResult<IReadOnlyList<ProductDto>>> GetAllProducts(CancellationToken ct)
            {
            var products = await productservice.GetAllProductsAsync(ct);
            return ToActionResult(products);
            }
        #endregion

        #region Get Product
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<ActionResult<ProductDto>> GetProduct(int id, CancellationToken ct)
        {
            var product = await productservice.GetProductAsync(id, ct);
            return ToActionResult(product);
        }
        #endregion

        #region Get All Brands
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<BrandDto>>> GetAllBrands(CancellationToken ct)
        => ToActionResult(await productservice.GetAllBrandsAsync(ct));
        #endregion

        #region Get All Types
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<TypeDto>>> GetAllTypes(CancellationToken ct)
        => ToActionResult(await productservice.GetAllTypesAsync(ct));
        #endregion
    }
}

