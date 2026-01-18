using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using JakesWebApp.Data;
using JakesWebApp.Models;
using Microsoft.AspNetCore.Authorization;

namespace JakesWebApp.Controllers
{
    
    public class JakesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public JakesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Jakes
        public async Task<IActionResult> Index()
        {
            return View(await _context.Jake.ToListAsync());
        }

        //Get : Jakes/showsearchform
        [Authorize]
        public async Task<IActionResult> ShowSearchForm()
        {
            return View();
        }

        // GET: Jakes/showsearchResults
        public async Task<IActionResult> ShowSearchResults(String SearchPhrase)
        {
            return View("Index", await _context.Jake.Where( j => j.JakeQuestion.Contains
            (SearchPhrase)).ToListAsync());
        }

        // GET: Jakes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jake = await _context.Jake
                .FirstOrDefaultAsync(m => m.id == id);
            if (jake == null)
            {
                return NotFound();
            }

            return View(jake);
        }

        [Microsoft.AspNetCore.Authorization.Authorize]
        
        // GET: Jakes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Jakes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("id,JakeQuestion,JakeAnswer")] Jake jake)
        {
            if (ModelState.IsValid)
            {
                _context.Add(jake);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(jake);
        }

        // GET: Jakes/Edit/5

        [Microsoft.AspNetCore.Authorization.Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jake = await _context.Jake.FindAsync(id);
            if (jake == null)
            {
                return NotFound();
            }
            return View(jake);
        }

        // POST: Jakes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("id,JakeQuestion,JakeAnswer")] Jake jake)
        {
            if (id != jake.id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(jake);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!JakeExists(jake.id))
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
            return View(jake);
        }

        // GET: Jakes/Delete/5

        [Microsoft.AspNetCore.Authorization.Authorize]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jake = await _context.Jake
                .FirstOrDefaultAsync(m => m.id == id);
            if (jake == null)
            {
                return NotFound();
            }

            return View(jake);
        }

        // POST: Jakes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]

        [Microsoft.AspNetCore.Authorization.Authorize]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var jake = await _context.Jake.FindAsync(id);
            if (jake != null)
            {
                _context.Jake.Remove(jake);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool JakeExists(int id)
        {
            return _context.Jake.Any(e => e.id == id);
        }
    }
}
