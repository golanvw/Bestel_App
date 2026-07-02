using DataAccessLayer.Interfaces;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KE03_INTDEV_SE_1_Base.Pages
{
    public class OrderHistoryModel : PageModel
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ILogger<OrderHistoryModel> _logger;

        public IList<Order> Orders { get; set; } = new List<Order>();
        public OrderHistoryModel(
            IOrderRepository orderRepository,
            ILogger<OrderHistoryModel> logger)
        {
            _orderRepository = orderRepository;
            _logger = logger;
        }
        public void OnGet()
        {
            Orders = _orderRepository.GetAllOrders().ToList();
            _logger.LogInformation($"Aantal orders: {Orders.Count}");
        }
    }
}
