using Fall2025_Project3_tdottman.Data;
using Fall2025_Project3_tdottman.Models;
using Fall2025_Project3_tdottman.Models.ViewModels;
using Fall2025_Project3_tdottman.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Fall2025_Project3_tdottman.Controllers
{
    public class ActorsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IAIService _aiService;
        private readonly ISentimentService _sentimentService;

        public ActorsController(ApplicationDbContext context, IAIService aiService, ISentimentService sentimentService)
        {
            _context = context;
            _aiService = aiService;
            _sentimentService = sentimentService;
        }

        public async Task<IActionResult> Photo(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var actor = await _context.Actor.FirstOrDefaultAsync(a => a.Id == id);

            if (actor == null || actor.Photo == null)
            {
                return NotFound();
            }

            return File(actor.Photo, "image/jpg");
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
                .FirstOrDefaultAsync(m => m.Id == id);

            if (actor == null)
            {
                return NotFound();
            }

            // Get all movies with this actor
            var movies = await _context.ActorMovie
                .Include(am => am.Movie)
                .Where(am => am.ActorId == id)
                .Select(am => am.Movie)
                .ToListAsync();

            var tweets = await _aiService.GenerateActorTweetsAsync(actor.Name);

            var tweetsWithSentiment = tweets.Select(tweetText =>
            {
                var (score, label) = _sentimentService.AnalyzeSentiment(tweetText);
                return new TweetWithSentiment
                {
                    Tweet = tweetText,
                    SentimentScore = score,
                    SentimentLabel = label
                };
            }).ToList();

            var averageSentiment = tweetsWithSentiment.Any() ? tweetsWithSentiment.Average(t => t.SentimentScore) : 0;

            string sentimentDescription;
            if (averageSentiment >= 0.05) sentimentDescription = "Positive";
            else if (averageSentiment <= -0.05) sentimentDescription = "Negative";
            else sentimentDescription = "Neutral";

            var viewModel = new ActorDetailsViewModel
            {
                Actor = actor,
                Movies = movies,
                Tweets = tweetsWithSentiment,
                AverageSentiment = averageSentiment,
                SentimentDescription = sentimentDescription
            };

            return View(viewModel);
        }

        // GET: Actors/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Actors/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Gender,Age,IMDB_Link")] Actor actor, IFormFile? Photo)
        {
            if (ModelState.IsValid)
            {
                if (Photo != null && Photo.Length > 0)
                {
                    using var stream = new MemoryStream();
                    await Photo.CopyToAsync(stream);
                    actor.Photo = stream.ToArray();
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
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Gender,Age,IMDB_Link")] Actor actor, IFormFile? photo)
        {
            if (id != actor.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingPhoto = await _context.Actor.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);

                    if (photo != null && photo.Length > 0)
                    {
                        using var stream = new MemoryStream();
                        await photo.CopyToAsync(stream);
                        actor.Photo = stream.ToArray();
                    }
                    else
                    {
                        actor.Photo = existingPhoto?.Photo;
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
            var actor = await _context.Actor.FindAsync(id);
            if (actor != null)
            {
                _context.Actor.Remove(actor);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ActorExists(int id)
        {
            return _context.Actor.Any(e => e.Id == id);
        }
    }
}
