using ProductAPI.Models;

namespace ProductAPI.Services
{
  public class ProductsServices
  {
    private readonly List<Product> _products = new();

    public List<Product> getProductList()
    {
      for (int i = 0; i < 10; i++)
      {
        _products.Add(new Product
        {
          Id = 0,
          Name = "",
          Price = 0,
          CreatedAt = DateTime.UtcNow
        });
      }
      return _products;
    }

    public Product getProductById(int id)
    {
      if (id == null || id == 0)
      {
        return new Product();
      }

      var product = _products.FindAll(r => r.Id == id);
      if (product == null || product.Count == 0)
      {
        return new Product();
      }
      return product[0];
    }

    public Product createProduct(Product prod)
    {
      if (prod == null)
      {
        return new Product();
      }

      return new Product
      {
        Id = prod.Id,
        Name = prod.Name,
        Price = prod.Price,
        CreatedAt = DateTime.UtcNow,
      };
    }

    public Product updateProduct(Product prod)
    {
      if (prod == null)
      {
        return new Product();
      }

      if (prod.Id == 0)
      {
        return new Product();
      }

      var product = _products.FindAll(r => r.Id == prod.Id);
      if (product == null || product.Count == 0)
      {
        return new Product();
      }

      foreach (var item in product)
      {
        if (item.Id == prod.Id) continue;
        item.Id = prod.Id;
        item.Name = prod.Name;
        item.Price = prod.Price;
      }

      return new Product
      {
        Id = prod.Id,
        Name = prod.Name,
        Price = prod.Price,
        CreatedAt = DateTime.UtcNow,
      };
    }

    public Product deleteProduct(Product prod)
    {
      if (prod == null)
      {
        return null;
      }

      if (prod.Id == 0)
      {
        return null;
      }

      var product = _products.FindAll(r => r.Id == prod.Id);
      if (product == null || product.Count == 0)
      {
        return null;
      }

      return new Product
      {
        Id = prod.Id,
        Name = prod.Name,
        Price = prod.Price,
        CreatedAt = DateTime.UtcNow,
      };
    }

  }
}