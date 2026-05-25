using DataAccessLayer;
using DataAccessLayer.Interfaces;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace KE03_INTDEV_SE_1_Base.Pages
{
    public class ProductInfoModel : PageModel
    {
        private readonly ILogger<ProductInfoModel> _logger;
        private readonly IProductRepository _productRepository;
        public Product Product { get; set; }
        public ProductInfoModel(ILogger<ProductInfoModel> logger, IProductRepository productRepository)
        {
            _logger = logger;
            _productRepository = productRepository;
            Product = new Product();
        }
        public void OnGet(int id)
        {
            Product = _productRepository.GetProductById(id);
            _logger.LogInformation($"product tonen met id: {Product.Id}");
            
        }
        private List<CartItem> GetCart()
        {
            var session = HttpContext.Session.GetString("cart");

            if (session == null)
                return new List<CartItem>();

            return JsonSerializer.Deserialize<List<CartItem>>(session);
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetString("cart", JsonSerializer.Serialize(cart));
        }
        public IActionResult OnPostAddToCart(int id)
        {
            var cart = GetCart();

            var product = _productRepository.GetProductById(id);

            var existingItem = cart.FirstOrDefault(c => c.ProductId == id);

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    Name = product.Name,
                    Price = product.Price,
                    Quantity = 1
                });
            }

            SaveCart(cart);

            return RedirectToPage();
        }
    }
}
