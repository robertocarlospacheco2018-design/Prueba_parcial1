
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionPeliculas.Models;
using GestionPeliculas.Data;

public class ActorsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ActorsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: ACTORS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Actores.ToListAsync());
    }

    // GET: ACTORS/Details/5
    public async Task<IActionResult> Details(int? actor_id)
    {
        if (actor_id == null)
        {
            return NotFound();
        }

        var actor = await _context.Actores
            .FirstOrDefaultAsync(m => m.actor_id == actor_id);
        if (actor == null)
        {
            return NotFound();
        }

        return View(actor);
    }

    // GET: ACTORS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ACTORS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("actor_id,nombre,apellido,fecha_nacimiento,nacionalidad,Peliculas")] Actor actor)
    {
        if (ModelState.IsValid)
        {
            _context.Add(actor);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(actor);
    }

    // GET: ACTORS/Edit/5
    public async Task<IActionResult> Edit(int? actor_id)
    {
        if (actor_id == null)
        {
            return NotFound();
        }

        var actor = await _context.Actores.FindAsync(actor_id);
        if (actor == null)
        {
            return NotFound();
        }
        return View(actor);
    }

    // POST: ACTORS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? actor_id, [Bind("actor_id,nombre,apellido,fecha_nacimiento,nacionalidad,Peliculas")] Actor actor)
    {
        if (actor_id != actor.actor_id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(actor);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ActorExists(actor.actor_id))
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
        return View(actor);
    }

    // GET: ACTORS/Delete/5
    public async Task<IActionResult> Delete(int? actor_id)
    {
        if (actor_id == null)
        {
            return NotFound();
        }

        var actor = await _context.Actores
            .FirstOrDefaultAsync(m => m.actor_id == actor_id);
        if (actor == null)
        {
            return NotFound();
        }

        return View(actor);
    }

    // POST: ACTORS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? actor_id)
    {
        var actor = await _context.Actores.FindAsync(actor_id);
        if (actor != null)
        {
            _context.Actores.Remove(actor);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ActorExists(int? actor_id)
    {
        return _context.Actores.Any(e => e.actor_id == actor_id);
    }
}
