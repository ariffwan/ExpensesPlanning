using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ExpensesPlanning.Models;

namespace ExpensesPlanning.Controllers
{
    public class BudgetDetailController : Controller
    {
        private readonly MyDbContext _context;

        public BudgetDetailController(MyDbContext context)
        {
            _context = context;
        }

        // GET: BudgetDetail
        public async Task<IActionResult> Index()
        {
            return View(await _context.BudgetDetail.ToListAsync());
        }

        // GET: BudgetDetail/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var budgetDetail = await _context.BudgetDetail
                .FirstOrDefaultAsync(m => m.budgetdetailid == id);
            if (budgetDetail == null)
            {
                return NotFound();
            }

            return View(budgetDetail);
        }

        // GET: BudgetDetail/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: BudgetDetail/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("budgetdetailid,name,plannedamount,actualamount,differencesamount,remarks,budgetplanid")] BudgetDetail budgetDetail)
        {
            if (ModelState.IsValid)
            {
                budgetDetail.budgetdetailid = Guid.NewGuid();
                _context.Add(budgetDetail);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(budgetDetail);
        }

        // GET: BudgetDetail/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var budgetDetail = await _context.BudgetDetail.FindAsync(id);
            if (budgetDetail == null)
            {
                return NotFound();
            }
            return View(budgetDetail);
        }

        // POST: BudgetDetail/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("budgetdetailid,name,plannedamount,actualamount,differencesamount,remarks,budgetplanid")] BudgetDetail budgetDetail)
        {
            if (id != budgetDetail.budgetdetailid)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(budgetDetail);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BudgetDetailExists(budgetDetail.budgetdetailid))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(budgetDetail);
        }

        // GET: BudgetDetail/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var budgetDetail = await _context.BudgetDetail
                .FirstOrDefaultAsync(m => m.budgetdetailid == id);
            if (budgetDetail == null)
            {
                return NotFound();
            }

            return View(budgetDetail);
        }

        // POST: BudgetDetail/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var budgetDetail = await _context.BudgetDetail.FindAsync(id);
            if (budgetDetail != null)
            {
                _context.BudgetDetail.Remove(budgetDetail);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BudgetDetailExists(Guid id)
        {
            return _context.BudgetDetail.Any(e => e.budgetdetailid == id);
        }
    }
}
