using System.Collections.Generic;
using TestMVC.Models;
namespace TestMVC.Services
{
    public class ProductService : List<ProductModel>
    {
        public ProductService()
        {
            Add(new ProductModel { Id = 1, Name = "Product A", Price = 10.0m });
            Add(new ProductModel { Id = 2, Name = "Product B", Price = 20.0m });
            Add(new ProductModel { Id = 3, Name = "Product C", Price = 30.0m });
        }
    }
}