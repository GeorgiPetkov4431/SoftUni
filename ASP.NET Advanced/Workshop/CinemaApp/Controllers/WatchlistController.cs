using CinemaApp.Services.Core.Contracts;
using CinemaApp.Services.Core.Data.Watchlist.Enums;
using CinemaApp.Services.Core.Data.Watchlist.Response;
using CinemaApp.Web.ViewModels.Watchlist;
using Microsoft.AspNetCore.Mvc;

using static CinemaApp.GCommon.ApplicationConstants;

namespace CinemaApp.Web.Controllers
{
    public class WatchlistController : BaseController
    {
        private readonly IWatchlistService _watchlistService;

        public WatchlistController(IWatchlistService watchlistService)
        {
            this._watchlistService = watchlistService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            string? userId = GetUserId()!;

            UserFullWatchlistResponseData watchlistResponseData = await this._watchlistService
                .GetUserFullWatchlistDataAsync(userId);

            IEnumerable<WatchlistMovieViewModel> watchlistMoviesViewModel = watchlistResponseData
                .Movies
                .Select(m => new WatchlistMovieViewModel()
                {
                    Id = m.Id.ToString(),
                    Title = m.Title,
                    Genre = m.Genre,
                    ReleaseDate = m.ReleaseDate.ToString(MovieReleaseDateFormat),
                    ImageUrl = m.ImageUrl ?? DefaultImageUrl
                })
                .ToArray();

            return View(watchlistMoviesViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromForm] Guid? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            string userId = GetUserId()!;
            WatchlistServiceStatusResponseModel responseData = await this._watchlistService
                .AddMovieToWatchlistAsync(userId, id.Value);

            if (responseData.Status == WatchlistServiceResponseStatus.InvalidReference)
            {
                return NotFound();
            }

            if (responseData.Status == WatchlistServiceResponseStatus.GeneralError)
            {
                /* TODO: Add JS notification about the error */

            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Remove([FromForm] Guid? id, [FromQuery] string? returnUrl)
        {
            if (id == null)
            {
                return BadRequest();
            }

            string userId = GetUserId()!;
            WatchlistServiceStatusResponseModel responseData = await this._watchlistService
                .RemoveMovieFromWatchlistAsync(userId, id.Value);

            if (responseData.Status == WatchlistServiceResponseStatus.InvalidReference)
            {
                return NotFound();
            }

            if (responseData.Status == WatchlistServiceResponseStatus.GeneralError)
            {
                /* TODO: Add JS notification about the error */
            }

            if (returnUrl != null)
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
