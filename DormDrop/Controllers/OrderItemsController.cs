using DormDrop.Data;
using DormDrop.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DormDrop.Controllers
{
    public class OrderItemsController : Controller
    {
        private readonly AppDbContext _context;

        public OrderItemsController(AppDbContext context)
        {
            _context = context;
        }

        private void LoadProducts(int? selected = null)
        {
            var products = _context.Products
                .Select(p => new { p.ProductId, Label = p.Name + " (₱" + p.Price + ")" })
                .ToList();
            ViewData["ProductId"] = new SelectList(products, "ProductId", "Label", selected);
        }

        // Recalculates the order total after items change
        private async Task UpdateOrderTotal(int orderId)
        {
            var order = await _context.Orders.Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.OrderId == orderId);
            if (order == null) return;
            order.TotalAmount = order.OrderItems.Sum(i => i.Quantity * i.UnitPrice) + order.DeliveryFee;
            await _context.SaveChangesAsync();
        }

        // GET: OrderItems  (all items from all orders)
        public async Task<IActionResult> Index()
        {
            var items = await _context.OrderItems
                .Include(i => i.Order).ThenInclude(o => o!.Customer)
                .Include(i => i.Product)
                .OrderByDescending(i => i.OrderId)
                .ToListAsync();
            return View(items);
        }

        // GET: OrderItems/Create?orderId=5
        public async Task<IActionResult> Create(int? orderId)
        {
            if (orderId == null || !await _context.Orders.AnyAsync(o => o.OrderId == orderId))
                return RedirectToAction("Index", "Orders");

            LoadProducts();
            return View(new OrderItem { OrderId = orderId.Value, Quantity = 1 });
        }

        // POST: OrderItems/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("OrderId,ProductId,Quantity")] OrderItem item)
        {
            var product = await _context.Products.FindAsync(item.ProductId);
            if (product == null)
                ModelState.AddModelError("ProductId", "Please choose a product.");

            if (ModelState.IsValid && product != null)
            {
                item.UnitPrice = product.Price;   // copy today's price into the order
                _context.Add(item);
                await _context.SaveChangesAsync();
                await UpdateOrderTotal(item.OrderId);
                return RedirectToAction("Details", "Orders", new { id = item.OrderId });
            }
            LoadProducts(item.ProductId);
            return View(item);
        }

        // GET: OrderItems/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var item = await _context.OrderItems.FindAsync(id);
            if (item == null) return NotFound();

            LoadProducts(item.ProductId);
            return View(item);
        }

        // POST: OrderItems/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("OrderItemId,ProductId,Quantity")] OrderItem form)
        {
            if (id != form.OrderItemId) return NotFound();

            var item = await _context.OrderItems.FindAsync(id);
            if (item == null) return NotFound();

            var product = await _context.Products.FindAsync(form.ProductId);
            if (product == null)
                ModelState.AddModelError("ProductId", "Please choose a product.");

            ModelState.Remove("OrderId");
            if (ModelState.IsValid && product != null)
            {
                if (item.ProductId != form.ProductId)
                    item.UnitPrice = product.Price;   // new product, new price
                item.ProductId = form.ProductId;
                item.Quantity = form.Quantity;
                await _context.SaveChangesAsync();
                await UpdateOrderTotal(item.OrderId);
                return RedirectToAction("Details", "Orders", new { id = item.OrderId });
            }
            form.OrderId = item.OrderId;
            LoadProducts(form.ProductId);
            return View(form);
        }

        // GET: OrderItems/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var item = await _context.OrderItems
                .Include(i => i.Product)
                .FirstOrDefaultAsync(i => i.OrderItemId == id);
            if (item == null) return NotFound();

            return View(item);
        }

        // POST: OrderItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.OrderItems.FindAsync(id);
            if (item == null) return RedirectToAction("Index", "Orders");

            int orderId = item.OrderId;
            _context.OrderItems.Remove(item);
            await _context.SaveChangesAsync();
            await UpdateOrderTotal(orderId);
            return RedirectToAction("Details", "Orders", new { id = orderId });
        }
    }
}
