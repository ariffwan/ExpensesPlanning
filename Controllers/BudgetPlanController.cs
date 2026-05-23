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
    public class BudgetPlanController : Controller
    {
        private readonly MyDbContext _context;

        public BudgetPlanController(MyDbContext context)
        {
            _context = context;
        }

        // GET: BudgetPlan
        public async Task<IActionResult> Index()
        {
            return View(await _context.BudgetPlan.ToListAsync());
        }

        // GET: BudgetPlan/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var budgetPlan = await _context.BudgetPlan
                .FirstOrDefaultAsync(m => m.budgetplanid == id);
            if (budgetPlan == null)
            {
                return NotFound();
            }

            return View(budgetPlan);
        }

        // GET: BudgetPlan/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: BudgetPlan/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("budgetplanid,month,year,createddate,accountid")] BudgetPlan budgetPlan)
        {
            if (ModelState.IsValid)
            {
                budgetPlan.budgetplanid = Guid.NewGuid();
                _context.Add(budgetPlan);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(budgetPlan);
        }

        // GET: BudgetPlan/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var budgetPlan = await _context.BudgetPlan.FindAsync(id);
            if (budgetPlan == null)
            {
                return NotFound();
            }
            return View(budgetPlan);
        }

        // POST: BudgetPlan/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("budgetplanid,month,year,createddate,accountid")] BudgetPlan budgetPlan)
        {
            if (id != budgetPlan.budgetplanid)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(budgetPlan);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BudgetPlanExists(budgetPlan.budgetplanid))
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
            return View(budgetPlan);
        }

        // GET: BudgetPlan/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var budgetPlan = await _context.BudgetPlan
                .FirstOrDefaultAsync(m => m.budgetplanid == id);
            if (budgetPlan == null)
            {
                return NotFound();
            }

            return View(budgetPlan);
        }

        // POST: BudgetPlan/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var budgetPlan = await _context.BudgetPlan.FindAsync(id);
            if (budgetPlan != null)
            {
                _context.BudgetPlan.Remove(budgetPlan);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BudgetPlanExists(Guid id)
        {
            return _context.BudgetPlan.Any(e => e.budgetplanid == id);
        }
    }
}
