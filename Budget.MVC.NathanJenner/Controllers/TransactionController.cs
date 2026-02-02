using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Budget.MVC.NathanJenner.Data;
using Budget.MVC.NathanJenner.Models;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Extensions.Caching.Memory;

namespace Budget.MVC.NathanJenner.Controllers
{
    public class TransactionController : Controller
    {
        private readonly ILogger<TransactionController> _logger;
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly string cacheKey = "transactionsCacheKey";

        public TransactionController(ILogger<TransactionController> logger, ApplicationDbContext context, IMemoryCache cache)
        {
            _logger = logger;
            _context = context;
            _cache = cache;
        }

        // GET: Transaction
        public async Task<IActionResult> Index(string searchString, int? categoryId, DateTime? startDate, DateTime? endDate, string sortBy = "date")
        {
            var query = _context.Transactions.Include(t => t.Category).AsQueryable();

            // Filter by search string (transaction name)
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(t => t.Name.Contains(searchString));
            }

            // Filter by category
            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(t => t.CategoryId == categoryId.Value);
            }

            // Filter by date range
            if (startDate.HasValue)
            {
                query = query.Where(t => t.Date >= startDate.Value);
            }
            if (endDate.HasValue)
            {
                query = query.Where(t => t.Date <= endDate.Value);
            }

            // Sorting
            query = sortBy switch
            {
                "name" => query.OrderBy(t => t.Name),
                "amount-asc" => query.OrderBy(t => t.Amount),
                "amount-desc" => query.OrderByDescending(t => t.Amount),
                "category" => query.OrderBy(t => t.Category.Name),
                _ => query.OrderByDescending(t => t.Date) // default: newest first
            };

            if(_cache.TryGetValue(cacheKey, out IEnumerable<TransactionModel> transactions))
            {
                _logger.LogInformation("^*Cache used*^");
            }
            else
            {
                _logger.LogInformation("^*Cache rebuilt*^");

                transactions = await query.ToListAsync();
                var cacheEntryOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromSeconds(0.5))
                    .SetAbsoluteExpiration(TimeSpan.FromSeconds(1))
                    .SetPriority(CacheItemPriority.Normal);

                _cache.Set(cacheKey, transactions, cacheEntryOptions);
            }

            var viewModel = new TransactionViewModel
            {
                TransactionModel = new TransactionModel
                {
                    CategoryId = categoryId ?? 0
                },
                Transactions = transactions,
                SearchString = searchString,
                CategoryList = new SelectList(_context.Categories, "Id", "Name", categoryId)
            };

            return View(viewModel);
        }

        // GET: Tranasaction/GetCreateForm (for modal)
        [HttpGet]
        public IActionResult GetCreateForm()
        {
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name");
            return PartialView("_CreateModal");
        }

        // POST: Transaction/CreateModal
        [HttpPost]
        public async Task<IActionResult> CreateModal([Bind("Id,Name,Amount,Date,CategoryId")] TransactionModel transactionModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(transactionModel);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Transaction created successfully" });
            }
            return Json(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
        }

        //GET: Transaction/GetEditForm/5
        [HttpGet]
        public async Task<IActionResult> GetEditForm(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }

            var transactionModel = await _context.Transactions.FindAsync(id);
            if(transactionModel == null)
            {
                return NotFound();
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name");
            return PartialView("_EditModal", transactionModel);
        }

        //POST: Transaction/EditModal/5
        [HttpPost]
        public async Task<IActionResult> EditModal(int id, [Bind("Id,Name,Amount,Date,CategoryId")] TransactionModel transactionModel)
        {
            if(id != transactionModel.Id)
            {
                return Json(new { success = false, message = "Invalid transaction ID" });
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(transactionModel);
                    await _context.SaveChangesAsync();
                    return Json(new { success = true, message = "Transaction updated successfully" });
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TransactionModelExists(transactionModel.Id))
                    {
                        return Json(new { success = false, message = "Transaction not found" });
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return Json(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
        }

        //GET: Transaction/GetDeleteConfirmation/5
        [HttpGet]
        public async Task<IActionResult> GetDeleteConfirmation(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transactionModel = await _context.Transactions
                .Include(t => t.Category)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (transactionModel == null)
            {
                return NotFound();
            }

            return PartialView("_DeleteModal", transactionModel);
        }

        // POST: Transaction/DeleteModal/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteModal(int id)
        {
            var transactionModel = await _context.Transactions.FindAsync(id);
            if (transactionModel != null)
            {
                _context.Transactions.Remove(transactionModel);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Transaction deleted successfully!" });
            }
            return Json(new { success = false, message = "Transaction not found" });
        }

        // -- Transaction Model validation --
        private bool TransactionModelExists(int id)
        {
            return _context.Transactions.Any(e => e.Id == id);
        }
    }
}
