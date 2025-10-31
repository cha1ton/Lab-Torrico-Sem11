using Lab_Torrico_Sem11.Data;
using Lab_Torrico_Sem11.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Lab_Torrico_Sem11.Controllers
{
    public class InvoicesController : Controller
    {
        private readonly AppDbContext _context;

        public InvoicesController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var invoices = await _context.Invoices.Include(i => i.Customer).ToListAsync();
            return View(invoices);
        }

        public async Task<IActionResult> Details(int id)
        {
            var invoice = await _context.Invoices
                .Include(i => i.Details).ThenInclude(d => d.Product)
                .Include(i => i.Customer)
                .FirstOrDefaultAsync(i => i.idInvoices == id);
            if (invoice == null) return NotFound();
            return View(invoice);
        }

        public async Task<IActionResult> Create()
        {
            var customers = await _context.Customers
                .Select(c => new { c.idCustomers, FullName = (c.FirstName ?? "") + " " + (c.LastName ?? "") })
                .ToListAsync();
            ViewData["Customers"] = new SelectList(customers, "idCustomers", "FullName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Invoice invoice)
        {
            if (ModelState.IsValid)
            {
                _context.Invoices.Add(invoice);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // If invalid, reload customers for the dropdown
            var customers = await _context.Customers
                .Select(c => new { c.idCustomers, FullName = (c.FirstName ?? "") + " " + (c.LastName ?? "") })
                .ToListAsync();
            ViewData["Customers"] = new SelectList(customers, "idCustomers", "FullName", invoice.Customers_idCustomers);

            return View(invoice);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var invoice = await _context.Invoices.FindAsync(id);
            if (invoice == null) return NotFound();
            return View(invoice);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var invoice = await _context.Invoices.FindAsync(id);
            if (invoice == null) return NotFound();

            invoice.IsDeleted = true;
            _context.Invoices.Update(invoice);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Deleted management
        public async Task<IActionResult> Deleted()
        {
            var deleted = await _context.Invoices.IgnoreQueryFilters().Include(i => i.Customer).Where(i => i.IsDeleted).ToListAsync();
            return View(deleted);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(int id)
        {
            var invoice = await _context.Invoices.IgnoreQueryFilters().FirstOrDefaultAsync(i => i.idInvoices == id);
            if (invoice == null) return NotFound();
            invoice.IsDeleted = false;
            _context.Invoices.Update(invoice);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Deleted));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HardDelete(int id)
        {
            var invoice = await _context.Invoices.IgnoreQueryFilters().FirstOrDefaultAsync(i => i.idInvoices == id);
            if (invoice == null) return NotFound();
            _context.Invoices.Remove(invoice);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Deleted));
        }
    }
}