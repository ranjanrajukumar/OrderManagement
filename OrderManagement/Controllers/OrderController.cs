using Microsoft.AspNetCore.Mvc;
using OrderManagement.Models;
using OrderManagement.Services;

namespace OrderManagement.Controllers
{
    public class OrderController : Controller
    {
        private readonly IOrderService _service;

        public OrderController(IOrderService service)
        {
            _service = service;
        }

    
        public async Task<IActionResult> Index(
    int? orderId,
    string customerName,
    string mobileNo)
        {
            var orders = await _service.GetAllAsync();

            if (orderId.HasValue)
            {
                orders = orders
                    .Where(x => x.OrderId == orderId)
                    .ToList();
            }

            if (!string.IsNullOrEmpty(customerName))
            {
                orders = orders
                    .Where(x => x.CustomerName.Contains(customerName))
                    .ToList();
            }

            if (!string.IsNullOrEmpty(mobileNo))
            {
                orders = orders
                    .Where(x => x.MobileNo.Contains(mobileNo))
                    .ToList();
            }

            return View(orders);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(OrderHeader order)
        {

          
            if (ModelState.IsValid)
            {
                await _service.AddAsync(order);
                return RedirectToAction(nameof(Index));
            }

            return View(order);
        }

        public async Task<IActionResult> Edit(int id)
        {
            return View(await _service.GetByIdAsync(id));
        }

        [HttpPost]
        public async Task<IActionResult> Edit(OrderHeader order)
        {
            await _service.UpdateAsync(order);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);

            TempData["Success"] =
                "Order Form deleted successfully";

            return RedirectToAction(nameof(Index));
        }
    }
}