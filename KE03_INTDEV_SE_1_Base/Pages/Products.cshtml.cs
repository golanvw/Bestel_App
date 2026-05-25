using DataAccessLayer.Interfaces;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace KE03_INTDEV_SE_1_Base.Pages
{
    public class ProductsModel : PageModel
    {
        private readonly ILogger<ProductsModel> _logger;
        private readonly IProductRepository _productRepository;
        public IList<Product> Products { get; set; }
        public ProductsModel(ILogger<ProductsModel> logger, IProductRepository productRepository)
        {
            _logger = logger;
            _productRepository = productRepository;
            Products = new List<Product>();
        }
        public void OnGet()
        {
            Products = _productRepository.GetAllProducts().ToList();
            _logger.LogInformation($"getting all {Products.Count} customers");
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
            TempData["ShowModal"] = true;

            SaveCart(cart);

            return RedirectToPage();
        }
    }
}
