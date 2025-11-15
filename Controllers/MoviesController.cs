using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Fall2025_Project3_dmmather.Data;
using Fall2025_Project3_dmmather.Models;
using Fall2025_Project3_dmmather.Services;
using Fall2025_Project3_dmmather.ViewModels;

namespace Fall2025_Project3_dmmather.Controllers;

public class MoviesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly AzureAIService _aiService;

    public MoviesController(ApplicationDbContext context, AzureAIService aiService)
    {
        _context = context;
        _aiService = aiService;
    }

    // GET: Movies
    public async Task<IActionResult> Index()
    {
        return View(await _context.Movie.ToListAsync());
    }

    // GET: Movies/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _context.Movie
            .Include(m => m.ActorMovies)
                .ThenInclude(am => am.Actor)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null)
        {
            return NotFound();
        }

        var viewModel = new MovieDetailsViewModel
        {
            Movie = movie,
            Actors = movie.ActorMovies.Select(am => am.Actor).ToList()
        };

        try
        {
            var reviews = await _aiService.GenerateMovieReviewsAsync(movie.Title, movie.Genre, movie.YearOfRelease);
            var reviewWithSentiments = new List<ReviewWithSentiment>();
            var totalCompound = 0.0;

            foreach (var review in reviews)
            {
                var sentiment = _aiService.AnalyzeSentiment(review);
                reviewWithSentiments.Add(new ReviewWithSentiment
                {
                    Review = review,
                    Sentiment = _aiService.GetOverallSentiment(sentiment.Compound),
                    CompoundScore = sentiment.Compound
                });
                totalCompound += sentiment.Compound;
            }

            viewModel.Reviews = reviewWithSentiments;
            var averageCompound = reviewWithSentiments.Count > 0 ? totalCompound / reviewWithSentiments.Count : 0;
            viewModel.OverallSentiment = _aiService.GetOverallSentiment(averageCompound);
        }
        catch (Exception)
        {
            viewModel.Reviews = new List<ReviewWithSentiment>();
            viewModel.OverallSentiment = "Unable to generate reviews";
        }

        return View(viewModel);
    }

    // GET: Movies/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Movies/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Title,IMDBHyperlink,Genre,YearOfRelease,Poster")] Movie movie, IFormFile? posterFile)
    {
        var duplicate = await _context.Movie
            .FirstOrDefaultAsync(m => m.Title == movie.Title || m.IMDBHyperlink == movie.IMDBHyperlink);
        
        if (duplicate != null)
        {
            ModelState.AddModelError("", "A movie with this title or IMDB link already exists.");
            return View(movie);
        }

        if (ModelState.IsValid)
        {
            if (posterFile != null && posterFile.Length > 0)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await posterFile.CopyToAsync(memoryStream);
                    movie.Poster = memoryStream.ToArray();
                }
            }

            _context.Add(movie);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(movie);
    }

    // GET: Movies/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _context.Movie.FindAsync(id);
        if (movie == null)
        {
            return NotFound();
        }
        return View(movie);
    }

    // POST: Movies/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,IMDBHyperlink,Genre,YearOfRelease,Poster")] Movie movie, IFormFile? posterFile)
    {
        if (id != movie.Id)
        {
            return NotFound();
        }

        var duplicate = await _context.Movie
            .FirstOrDefaultAsync(m => (m.Title == movie.Title || m.IMDBHyperlink == movie.IMDBHyperlink) && m.Id != movie.Id);
        
        if (duplicate != null)
        {
            ModelState.AddModelError("", "A movie with this title or IMDB link already exists.");
            return View(movie);
        }

        if (ModelState.IsValid)
        {
            try
            {
                if (posterFile != null && posterFile.Length > 0)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await posterFile.CopyToAsync(memoryStream);
                        movie.Poster = memoryStream.ToArray();
                    }
                }
                else
                {
                    var existingMovie = await _context.Movie.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
                    if (existingMovie != null)
                    {
                        movie.Poster = existingMovie.Poster;
                    }
                }

                _context.Update(movie);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MovieExists(movie.Id))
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
        return View(movie);
    }

    // GET: Movies/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _context.Movie
            .FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null)
        {
            return NotFound();
        }

        return View(movie);
    }

    // POST: Movies/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movie = await _context.Movie
            .Include(m => m.ActorMovies)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie != null)
        {
            _context.ActorMovie.RemoveRange(movie.ActorMovies);
            _context.Movie.Remove(movie);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool MovieExists(int id)
    {
        return _context.Movie.Any(e => e.Id == id);
    }
}

