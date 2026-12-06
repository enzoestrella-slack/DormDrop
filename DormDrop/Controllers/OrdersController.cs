using DormDrop.Data;
using DormDrop.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DormDrop.Controllers
{
    public class OrdersController : Controller
    {
        private readonly AppDbContext _context;

        public OrdersController(AppDbContext context)
        {
            _context = context;
        }

        // Dropdown choices shared by Create and Edit
        private void LoadDropdowns(Order? order = null)
        {
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "Name", order?.CustomerId);
            ViewData["OrderStatus"] = new SelectList(
                new[] { "Confirmed", "Preparing", "Out for Delivery", "Delivered" }, order?.OrderStatus);
            ViewData["PaymentMethod"] = new SelectList(new[] { "Cash", "GCash" }, order?.PaymentMethod);
        }

        // GET: Orders
        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders
                .Include(o => o.Customer)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
            return View(orders);
        }

        // GET: Orders/Details/5  (also lists the items in the order)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems).ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.OrderId == id);
            if (order == null) return NotFound();

            return View(order);
        }

        // GET: Orders/Create
        public IActionResult Create()
        {
            LoadDropdowns();
            return View(new Order());
        }

        // POST: Orders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("OrderId,OrderStatus,DeliveryAddress,DeliverySchedule,PaymentMethod,DeliveryFee,CustomerId")] Order order)
        {
            if (ModelState.IsValid)
            {
                order.OrderDate = DateTime.Now;
                order.TotalAmount = order.DeliveryFee;   // no items yet
                _context.Add(order);
                await _context.SaveChangesAsync();
                // Go straight to the order so items can be added
                return RedirectToAction(nameof(Details), new { id = order.OrderId });
            }
            LoadDropdowns(order);
            return View(order);
        }

        // GET: Orders/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound();

            LoadDropdowns(order);
            return View(order);
        }

        // POST: Orders/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("OrderId,OrderStatus,DeliveryAddress,DeliverySchedule,PaymentMethod,DeliveryFee,CustomerId")] Order form)
        {
            if (id != form.OrderId) return NotFound();

            var order = await _context.Orders.Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.OrderId == id);
            if (order == null) return NotFound();

            if (ModelState.IsValid)
            {
                order.OrderStatus = form.OrderStatus;
                order.DeliveryAddress = form.DeliveryAddress;
                order.DeliverySchedule = form.DeliverySchedule;
                order.PaymentMethod = form.PaymentMethod;
                order.DeliveryFee = form.DeliveryFee;
                order.CustomerId = form.CustomerId;
                order.TotalAmount = order.OrderItems.Sum(i => i.Quantity * i.UnitPrice) + order.DeliveryFee;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            LoadDropdowns(form);
            return View(form);
        }

        // GET: Orders/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var order = await _context.Orders
                .Include(o => o.Customer)
                .FirstOrDefaultAsync(o => o.OrderId == id);
            if (order == null) return NotFound();

            return View(order);
        }

        // POST: Orders/Delete/5  (deletes the order and its items)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var order = await _context.Orders.Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.OrderId == id);
            if (order != null)
            {
                _context.OrderItems.RemoveRange(order.OrderItems);
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
