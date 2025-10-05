using ICE_Task_2.Models;
using ICE_Task_2.Services;
using Microsoft.AspNetCore.Mvc;

namespace ICE_Task_2.Controllers
{
    public class ProductController : Controller
    {
        private readonly TableService _tableService;

        public ProductController()
        {
            _tableService = new TableService();
        }

        public async Task<IActionResult> Index()
        {
            var products = await _tableService.QueryProductsAsync("gear-surf-surfboards");
            return View(products);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProductEntity product)
        {
            if (ModelState.IsValid)
            {
                await _tableService.UpsertProductAsync(product);
                return RedirectToAction("Index");
            }
            return View(product);
        }

        public async Task<IActionResult> Details(string partitionKey, string rowKey)
        {
            var product = await _tableService.GetProductAsync(partitionKey, rowKey);
            return View(product);
        }
    }
}
