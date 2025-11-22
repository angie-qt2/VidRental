using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VidRental.Data;

namespace VidRental.Controllers
{
    public class ModeofPaymentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ModeofPaymentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: ModeofPayments
        public async Task<IActionResult> Index()
        {
            return View(await _context.ModeofPayment.ToListAsync());
        }

        // GET: ModeofPayments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var modeofPayment = await _context.ModeofPayment
                .FirstOrDefaultAsync(m => m.Id == id);
            if (modeofPayment == null)
            {
                return NotFound();
            }

            return View(modeofPayment);
        }

        // GET: ModeofPayments/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ModeofPayments/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,TotalRental_Fee,Down_Payment,Balance,Payment_Method,Payment_Date")] ModeofPayment modeofPayment)
        {
            if (ModelState.IsValid)
            {
                _context.Add(modeofPayment);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(modeofPayment);
        }

        // GET: ModeofPayments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var modeofPayment = await _context.ModeofPayment.FindAsync(id);
            if (modeofPayment == null)
            {
                return NotFound();
            }
            return View(modeofPayment);
        }

        // POST: ModeofPayments/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TotalRental_Fee,Down_Payment,Balance,Payment_Method,Payment_Date")] ModeofPayment modeofPayment)
        {
            if (id != modeofPayment.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(modeofPayment);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ModeofPaymentExists(modeofPayment.Id))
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
            return View(modeofPayment);
        }

        // GET: ModeofPayments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var modeofPayment = await _context.ModeofPayment
                .FirstOrDefaultAsync(m => m.Id == id);
            if (modeofPayment == null)
            {
                return NotFound();
            }

            return View(modeofPayment);
        }

        // POST: ModeofPayments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var modeofPayment = await _context.ModeofPayment.FindAsync(id);
            if (modeofPayment != null)
            {
                _context.ModeofPayment.Remove(modeofPayment);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ModeofPaymentExists(int id)
        {
            return _context.ModeofPayment.Any(e => e.Id == id);
        }
    }
}
