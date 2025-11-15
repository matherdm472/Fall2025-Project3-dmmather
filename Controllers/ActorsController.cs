using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Fall2025_Project3_dmmather.Data;
using Fall2025_Project3_dmmather.Models;
using Fall2025_Project3_dmmather.Services;
using Fall2025_Project3_dmmather.ViewModels;

namespace Fall2025_Project3_dmmather.Controllers;

public class ActorsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly AzureAIService _aiService;

    public ActorsController(ApplicationDbContext context, AzureAIService aiService)
    {
        _context = context;
        _aiService = aiService;
    }

    // GET: Actors
    public async Task<IActionResult> Index()
    {
        return View(await _context.Actor.ToListAsync());
    }

    // GET: Actors/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var actor = await _context.Actor
            .Include(a => a.ActorMovies)
                .ThenInclude(am => am.Movie)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (actor == null)
        {
            return NotFound();
        }

        var viewModel = new ActorDetailsViewModel
        {
            Actor = actor,
            Movies = actor.ActorMovies.Select(am => am.Movie).ToList()
        };

        try
        {
            var tweets = await _aiService.GenerateActorTweetsAsync(actor.Name, actor.Gender, actor.Age);
            var tweetWithSentiments = new List<TweetWithSentiment>();
            var totalCompound = 0.0;

            foreach (var tweet in tweets)
            {
                var sentiment = _aiService.AnalyzeSentiment(tweet);
                tweetWithSentiments.Add(new TweetWithSentiment
                {
                    Tweet = tweet,
                    Sentiment = _aiService.GetOverallSentiment(sentiment.Compound),
                    CompoundScore = sentiment.Compound
                });
                totalCompound += sentiment.Compound;
            }

            viewModel.Tweets = tweetWithSentiments;
            var averageCompound = tweetWithSentiments.Count > 0 ? totalCompound / tweetWithSentiments.Count : 0;
            viewModel.OverallSentiment = _aiService.GetOverallSentiment(averageCompound);
        }
        catch (Exception)
        {
            viewModel.Tweets = new List<TweetWithSentiment>();
            viewModel.OverallSentiment = "Unable to generate tweets";
        }

        return View(viewModel);
    }

    // GET: Actors/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Actors/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name,Gender,Age,IMDBHyperlink,Photo")] Actor actor, IFormFile? photoFile)
    {
        var duplicate = await _context.Actor
            .FirstOrDefaultAsync(a => a.Name == actor.Name || a.IMDBHyperlink == actor.IMDBHyperlink);
        
        if (duplicate != null)
        {
            ModelState.AddModelError("", "An actor with this name or IMDB link already exists.");
            return View(actor);
        }

        if (ModelState.IsValid)
        {
            if (photoFile != null && photoFile.Length > 0)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await photoFile.CopyToAsync(memoryStream);
                    actor.Photo = memoryStream.ToArray();
                }
            }

            _context.Add(actor);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(actor);
    }

    // GET: Actors/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var actor = await _context.Actor.FindAsync(id);
        if (actor == null)
        {
            return NotFound();
        }
        return View(actor);
    }

    // POST: Actors/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Gender,Age,IMDBHyperlink,Photo")] Actor actor, IFormFile? photoFile)
    {
        if (id != actor.Id)
        {
            return NotFound();
        }

        var duplicate = await _context.Actor
            .FirstOrDefaultAsync(a => (a.Name == actor.Name || a.IMDBHyperlink == actor.IMDBHyperlink) && a.Id != actor.Id);
        
        if (duplicate != null)
        {
            ModelState.AddModelError("", "An actor with this name or IMDB link already exists.");
            return View(actor);
        }

        if (ModelState.IsValid)
        {
            try
            {
                if (photoFile != null && photoFile.Length > 0)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await photoFile.CopyToAsync(memoryStream);
                        actor.Photo = memoryStream.ToArray();
                    }
                }
                else
                {
                    var existingActor = await _context.Actor.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
                    if (existingActor != null)
                    {
                        actor.Photo = existingActor.Photo;
                    }
                }

                _context.Update(actor);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ActorExists(actor.Id))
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

    // GET: Actors/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var actor = await _context.Actor
            .FirstOrDefaultAsync(m => m.Id == id);
        if (actor == null)
        {
            return NotFound();
        }

        return View(actor);
    }

    // POST: Actors/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var actor = await _context.Actor
            .Include(a => a.ActorMovies)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (actor != null)
        {
            _context.ActorMovie.RemoveRange(actor.ActorMovies);
            _context.Actor.Remove(actor);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool ActorExists(int id)
    {
        return _context.Actor.Any(e => e.Id == id);
    }
}

