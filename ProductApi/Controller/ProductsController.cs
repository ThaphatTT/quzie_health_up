

using Microsoft.AspNetCore.Mvc;
using ProductAPI.Models;
using ProductAPI.Services;

namespace ProductAPI.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  public class ProductsController : ControllerBase
  {
    private readonly ProductsServices _productService;

    public ProductsController(ProductsServices productService)
    {
      _productService = productService;
    }

    [HttpGet]
    public ActionResult<List<Product>> getProductList()
    {
      var resp = _productService.getProductList();
      if (resp == null || resp.Count == 0)
      {
        return StatusCode(500, new { data = new List<Product>() });
      }
      return StatusCode(200, new { data = resp });
    }

    [HttpGet("{id}")]
    public ActionResult<List<Product>> getProductById(int id)
    {
      var resp = _productService.getProductById(id);
      if (resp == null)
      {
        return StatusCode(404, new { data = "Not Found" });
      }
      return StatusCode(200, new { data = resp });
    }

    [HttpPost]
    public ActionResult createProduct([FromBody] Product prod)
    {
      var resp = _productService.createProduct(prod);
      if (resp == null)
      {
        return StatusCode(500, new { data = "Not Found" });
      }
      return StatusCode(201, new { data = resp });
    }

    [HttpPut]
    public ActionResult updateProduct([FromBody] Product prod)
    {
      var resp = _productService.updateProduct(prod);
      if (resp == null)
      {
        return StatusCode(404, new { data = "Not Found" });
      }
      return StatusCode(200, new { data = resp });
    }

    [HttpDelete]
    public ActionResult DeleteProduct([FromBody] Product prod)
    {
      var resp = _productService.deleteProduct(prod);
      if (resp == null)
      {
        return StatusCode(404, new { data = "Not Found" });
      }
      return StatusCode(200, new { data = $"Deleted Success {prod.Id}" });
    }
  }
}