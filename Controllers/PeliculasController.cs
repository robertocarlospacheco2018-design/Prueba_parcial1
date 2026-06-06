
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionPeliculas.Models;
using GestionPeliculas.Data;

public class PeliculasController : Controller
{
    private readonly ApplicationDbContext _context;

    public PeliculasController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: PELICULAS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Peliculas.ToListAsync());
    }

    // GET: PELICULAS/Details/5
    public async Task<IActionResult> Details(int? pelicula_id)
    {
        if (pelicula_id == null)
        {
            return NotFound();
        }

        var pelicula = await _context.Peliculas
            .FirstOrDefaultAsync(m => m.pelicula_id == pelicula_id);
        if (pelicula == null)
        {
            return NotFound();
        }

        return View(pelicula);
    }

    // GET: PELICULAS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: PELICULAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("pelicula_id,titulo,genero,año,director,Actores")] Pelicula pelicula)
    {
        if (ModelState.IsValid)
        {
            _context.Add(pelicula);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(pelicula);
    }

    // GET: PELICULAS/Edit/5
    public async Task<IActionResult> Edit(int? pelicula_id)
    {
        if (pelicula_id == null)
        {
            return NotFound();
        }

        var pelicula = await _context.Peliculas.FindAsync(pelicula_id);
        if (pelicula == null)
        {
            return NotFound();
        }
        return View(pelicula);
    }

    // POST: PELICULAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? pelicula_id, [Bind("pelicula_id,titulo,genero,año,director,Actores")] Pelicula pelicula)
    {
        if (pelicula_id != pelicula.pelicula_id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(pelicula);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PeliculaExists(pelicula.pelicula_id))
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
        return View(pelicula);
    }

    // GET: PELICULAS/Delete/5
    public async Task<IActionResult> Delete(int? pelicula_id)
    {
        if (pelicula_id == null)
        {
            return NotFound();
        }

        var pelicula = await _context.Peliculas
            .FirstOrDefaultAsync(m => m.pelicula_id == pelicula_id);
        if (pelicula == null)
        {
            return NotFound();
        }

        return View(pelicula);
    }

    // POST: PELICULAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? pelicula_id)
    {
        var pelicula = await _context.Peliculas.FindAsync(pelicula_id);
        if (pelicula != null)
        {
            _context.Peliculas.Remove(pelicula);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool PeliculaExists(int? pelicula_id)
    {
        return _context.Peliculas.Any(e => e.pelicula_id == pelicula_id);
    }
}
