using StoreApp.Core;

namespace StoreApp.Features.Products.Models;

public class Category : BaseModel
{
  public required string Title { get; set; }
  public ICollection<Product> Products { get; set; } = [];
}