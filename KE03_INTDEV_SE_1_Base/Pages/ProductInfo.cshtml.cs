using DataAccessLayer.Interfaces;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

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
    }
}
