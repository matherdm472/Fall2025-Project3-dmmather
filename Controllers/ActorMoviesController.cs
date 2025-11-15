using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Fall2025_Project3_dmmather.Data;
using Fall2025_Project3_dmmather.Models;

namespace Fall2025_Project3_dmmather.Controllers;

public class ActorMoviesController : Controller
{
    private readonly ApplicationDbContext _context;

    public ActorMoviesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: ActorMovies
    public async Task<IActionResult> Index()
    {
        var applicationDbContext = _context.ActorMovie
            .Include(a => a.Actor)
            .Include(a => a.Movie);
        return View(await applicationDbContext.ToListAsync());
    }

    // GET: ActorMovies/Create
    public IActionResult Create()
    {
        ViewData["ActorId"] = new SelectList(_context.Actor, "Id", "Name");
        ViewData["MovieId"] = new SelectList(_context.Movie, "Id", "Title");
        return View();
    }

    // POST: ActorMovies/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int ActorId, int MovieId)
    {
        if (ActorId == 0)
        {
            ModelState.AddModelError("ActorId", "Please select an actor.");
        }
        if (MovieId == 0)
        {
            ModelState.AddModelError("MovieId", "Please select a movie.");
        }

        if (ActorId != 0 && MovieId != 0)
        {
            var exists = await _context.ActorMovie
                .AnyAsync(am => am.ActorId == ActorId && am.MovieId == MovieId);

            if (exists)
            {
                ModelState.AddModelError("", "This actor-movie relationship already exists.");
            }
        }

        if (ModelState.IsValid)
        {
            var actorMovie = new ActorMovie
            {
                ActorId = ActorId,
                MovieId = MovieId
            };
            _context.Add(actorMovie);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewData["ActorId"] = new SelectList(_context.Actor, "Id", "Name", ActorId);
        ViewData["MovieId"] = new SelectList(_context.Movie, "Id", "Title", MovieId);
        return View(new ActorMovie { ActorId = ActorId, MovieId = MovieId });
    }

    // GET: ActorMovies/Details/5
    public async Task<IActionResult> Details(int? actorId, int? movieId)
    {
        if (actorId == null || movieId == null)
        {
            return NotFound();
        }

        var actorMovie = await _context.ActorMovie
            .Include(a => a.Actor)
            .Include(a => a.Movie)
            .FirstOrDefaultAsync(m => m.ActorId == actorId && m.MovieId == movieId);

        if (actorMovie == null)
        {
            return NotFound();
        }

        return View(actorMovie);
    }

    // GET: ActorMovies/Edit/5
    public async Task<IActionResult> Edit(int? actorId, int? movieId)
    {
        if (actorId == null || movieId == null)
        {
            return NotFound();
        }

        var actorMovie = await _context.ActorMovie
            .Include(a => a.Actor)
            .Include(a => a.Movie)
            .FirstOrDefaultAsync(m => m.ActorId == actorId && m.MovieId == movieId);

        if (actorMovie == null)
        {
            return NotFound();
        }

        ViewData["ActorId"] = new SelectList(_context.Actor, "Id", "Name", actorMovie.ActorId);
        ViewData["MovieId"] = new SelectList(_context.Movie, "Id", "Title", actorMovie.MovieId);
        return View(actorMovie);
    }

    // POST: ActorMovies/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int originalActorId, int originalMovieId, [Bind("ActorId,MovieId")] ActorMovie actorMovie)
    {
        if (actorMovie.ActorId == 0)
        {
            ModelState.AddModelError("ActorId", "Please select an actor.");
        }
        if (actorMovie.MovieId == 0)
        {
            ModelState.AddModelError("MovieId", "Please select a movie.");
        }

        if (actorMovie.ActorId != 0 && actorMovie.MovieId != 0 && (actorMovie.ActorId != originalActorId || actorMovie.MovieId != originalMovieId))
        {
            var exists = await _context.ActorMovie
                .AnyAsync(am => am.ActorId == actorMovie.ActorId && am.MovieId == actorMovie.MovieId);

            if (exists)
            {
                ModelState.AddModelError("", "This actor-movie relationship already exists.");
            }
        }

        if (ModelState.IsValid)
        {
            var existingActorMovie = await _context.ActorMovie
                .FirstOrDefaultAsync(m => m.ActorId == originalActorId && m.MovieId == originalMovieId);

            if (existingActorMovie == null)
            {
                return NotFound();
            }

            _context.ActorMovie.Remove(existingActorMovie);
            _context.Add(actorMovie);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewData["ActorId"] = new SelectList(_context.Actor, "Id", "Name", actorMovie.ActorId);
        ViewData["MovieId"] = new SelectList(_context.Movie, "Id", "Title", actorMovie.MovieId);
        var model = await _context.ActorMovie
            .Include(a => a.Actor)
            .Include(a => a.Movie)
            .FirstOrDefaultAsync(m => m.ActorId == originalActorId && m.MovieId == originalMovieId);
        return View(model);
    }

    // GET: ActorMovies/Delete/5
    public async Task<IActionResult> Delete(int? actorId, int? movieId)
    {
        if (actorId == null || movieId == null)
        {
            return NotFound();
        }

        var actorMovie = await _context.ActorMovie
            .Include(a => a.Actor)
            .Include(a => a.Movie)
            .FirstOrDefaultAsync(m => m.ActorId == actorId && m.MovieId == movieId);

        if (actorMovie == null)
        {
            return NotFound();
        }

        return View(actorMovie);
    }

    // POST: ActorMovies/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int actorId, int movieId)
    {
        var actorMovie = await _context.ActorMovie
            .FirstOrDefaultAsync(m => m.ActorId == actorId && m.MovieId == movieId);

        if (actorMovie != null)
        {
            _context.ActorMovie.Remove(actorMovie);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}

