using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Expense_Tracker.Models;

namespace Expense_Tracker.Controllers;

public class CategoryController(ApplicationDbContext context) : Controller
{
    // GET: Category
    public async Task<IActionResult> Index()
    {
        var categories = await context.Categories.ToListAsync();
        return View(categories);
    }

    // GET: Category/AddOrEdit
    public IActionResult AddOrEdit(int id = 0)
    {
        if (id == 0)
        {
            return View(new Category());
        }
        else
        {
            var category = context.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }
    }

    // POST: Category/AddOrEdit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddOrEdit([Bind("CategoryId,Title,Icon,Type")] Category category)
    {
        if (ModelState.IsValid)
        {
            if (category.CategoryId == 0)
                context.Add(category);
            else
                context.Update(category);
            await context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(category);
    }

    // POST: Category/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var category = await context.Categories.FindAsync(id);
        if (category != null)
        {
            context.Categories.Remove(category);
            await context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
