using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Expense_Tracker.Models;

namespace Expense_Tracker.Controllers;

public class TransactionController(ApplicationDbContext context) : Controller
{
    // GET: Transaction
    public async Task<IActionResult> Index()
    {
        var transactions = await context.Transactions
            .Include(t => t.Category)
            .ToListAsync();
        return View(transactions);
    }

    // GET: Transaction/AddOrEdit
    public async Task<IActionResult> AddOrEdit(int id = 0)
    {
        PopulateCategoryDropdown();
        if (id == 0)
        {
            return View(new Transaction());
        }
        else
        {
            var transaction = await context.Transactions.FindAsync(id);
            if (transaction == null)
            {
                return NotFound();
            }
            return View(transaction);
        }
    }

    // POST: Transaction/AddOrEdit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddOrEdit([Bind("TransactionId,CategoryId,Amount,Note,Date")] Transaction transaction)
    {
        if (ModelState.IsValid)
        {
            if (transaction.TransactionId == 0)
                context.Add(transaction);
            else
                context.Update(transaction);
            await context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        PopulateCategoryDropdown(transaction.CategoryId);
        return View(transaction);
    }

    // POST: Transaction/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var transaction = await context.Transactions.FindAsync(id);
        if (transaction != null)
        {
            context.Transactions.Remove(transaction);
            await context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    // Helper: populate ViewBag with categories for the dropdown
    private void PopulateCategoryDropdown(object? selectedCategory = null)
    {
        ViewBag.Categories = context.Categories
            .OrderBy(c => c.Title)
            .Select(c => new { c.CategoryId, c.TitleWithIcon })
            .ToList();
        ViewBag.SelectedCategory = selectedCategory;
    }
}
