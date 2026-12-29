using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using InventoryManagement.Api.Models;
using System.Collections.Generic;
using System.Linq;

namespace InventoryManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {

        [HttpGet]
        public IActionResult GetProducts()
        {
            return Ok(products);
        }


        [HttpGet("{id}")]
        public IActionResult GetProductById(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null) {
                return NotFound();            
            }

            return Ok(product);
        }

        [HttpPost]
        public IActionResult CreateProduct(Product product)
        {
            product.Id = products.Max (p => p.Id) + 1;
            products.Add(product);
            
            return CreatedAtAction(
                nameof(GetProductById), 
                new { id = product.Id}, 
                product);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateProduct(int id, Product updatedProduct)
        {
            var product = products.FirstOrDefault (p => p.Id == id);
            if(product == null)
            {
                return NotFound();
            }

            product.Name = updatedProduct.Name;
            product.Description = updatedProduct.Description;
            product.Price = updatedProduct.Price;
            product.StockQuantity = updatedProduct.StockQuantity;

            return Ok(product);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var product = products.FirstOrDefault(p =>p.Id == id);
            if( product == null) 
            { 
                return NotFound();
            }
            products.Remove(product);
            return NoContent();
        }

        private List<Product> products = new List<Product>
        {
            new Product
            {
                Id = 1,
                Name = "Laptop",
                Price = 25000,
                StockQuantity = 10
            },
            new Product
            {
                Id = 2,
                Name = "Mouse",
                Description = "Wireless Mouse",
                Price = 750,
                StockQuantity = 25
            }
        };


    }



    
}
