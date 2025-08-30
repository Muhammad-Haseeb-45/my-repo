using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using application.Models;

namespace application.Controllers
{
    public class userTBLsController : Controller
    {
        private readonly studentdbcontext _context;

        public userTBLsController(studentdbcontext context)
        {
            _context = context;
        }

        // GET: userTBLs
        public async Task<IActionResult> Index()
        {
            return View(await _context.Users.ToListAsync());
        }

        // GET: userTBLs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userTBL = await _context.Users
                .FirstOrDefaultAsync(m => m.Id == id);
            if (userTBL == null)
            {
                return NotFound();
            }

            return View(userTBL);
        }

        // GET: userTBLs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: userTBLs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Email,Password,ConformPassword,Age,Gender")] userTBL userTBL)
        {
            if (ModelState.IsValid)
            {
                _context.Add(userTBL);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(userTBL);
        }

        // GET: userTBLs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userTBL = await _context.Users.FindAsync(id);
            if (userTBL == null)
            {
                return NotFound();
            }
            return View(userTBL);
        }

        // POST: userTBLs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Email,Password,ConformPassword,Age,Gender")] userTBL userTBL)
        {
            if (id != userTBL.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(userTBL);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!userTBLExists(userTBL.Id))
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
            return View(userTBL);
        }

        // GET: userTBLs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userTBL = await _context.Users
                .FirstOrDefaultAsync(m => m.Id == id);
            if (userTBL == null)
            {
                return NotFound();
            }

            return View(userTBL);
        }

        // POST: userTBLs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userTBL = await _context.Users.FindAsync(id);
            if (userTBL != null)
            {
                _context.Users.Remove(userTBL);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool userTBLExists(int id)
        {
            return _context.Users.Any(e => e.Id == id);
        }
    }
}
