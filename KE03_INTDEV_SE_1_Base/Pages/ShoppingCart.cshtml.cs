using DataAccessLayer.Interfaces;
using DataAccessLayer.Models;
using DataAccessLayer.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace KE03_INTDEV_SE_1_Base.Pages
{
    public class ShoppingCartModel : PageModel
    {
        private readonly ILogger<ShoppingCartModel> _logger;
        private readonly ICustomerRepository _customerRepository;
        private readonly IOrderRepository _orderRepository;
        public IList<Customer> Customers { get; set; }
        public ShoppingCartModel(ILogger<ShoppingCartModel> logger, ICustomerRepository CustomerRepository, IOrderRepository OrderRepository)
        {
            _logger = logger;
            _customerRepository = CustomerRepository;
            Customers = new List<Customer>();
            _orderRepository = OrderRepository;
        }
        public List<CartItem> CartItems { get; set; }

        public void OnGet()
        {
            var session = HttpContext.Session.GetString("cart");

            if (session != null)
            {
                CartItems = JsonSerializer.Deserialize<List<CartItem>>(session);
            }
            else
            {
                CartItems = new List<CartItem>();
            }
            Customers = _customerRepository.GetAllCustomers().ToList();
            _logger.LogInformation($"getting all {Customers.Count} customers");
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
        public IActionResult OnPostRemove(int id)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(x => x.ProductId == id);

            if (item != null)
            {
                cart.Remove(item);
            }

            SaveCart(cart);
            TempData["ShowModal"] = true;
            return RedirectToPage();
        }
        public IActionResult OnPostRemoveAll()
        {
            var cart = GetCart();
            cart.Clear();
            SaveCart(cart);
            return RedirectToPage();
        }
        //public IActionResult OnPostPlaceOrder()
        //{
        //    var cart = GetCart();
        //    var waarde = Request.Form["customers"];
        //    var customer = CustomerRepository.
        //    var order = new Order { Customer = waarde}
        //    cart.Clear();
        //    SaveCart(cart);
        //    return RedirectToPage();
        //}
    }
}
