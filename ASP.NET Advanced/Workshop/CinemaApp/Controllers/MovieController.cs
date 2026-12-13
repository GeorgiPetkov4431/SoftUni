using CinemaApp.Services.Core.Contracts;
using CinemaApp.Services.Core.Data.Movie.Enums;
using CinemaApp.Services.Core.Data.Movie.Request;
using CinemaApp.Services.Core.Data.Movie.Response;
using CinemaApp.Web.ViewModels.Movie;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

using static CinemaApp.GCommon.ApplicationConstants;
using static CinemaApp.GCommon.ErrorMessages;
using static CinemaApp.GCommon.ErrorMessages.Movie;

namespace CinemaApp.Web.Controllers
{
    public class MovieController : BaseController
    {
        private readonly IMovieService _movieService;
        private readonly IWatchlistService _watchlistService;
        private readonly UserManager<IdentityUser> _userManager;

        public MovieController(IMovieService movieService,
            IWatchlistService watchlistService,
            UserManager<IdentityUser> userManager)
        {
            this._movieService = movieService;
            this._watchlistService = watchlistService;
            this._userManager = userManager;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Index(MovieIndexViewModel inputModel)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            int totalMoviesCount = await this._movieService
                .GetMovieCountAsync();
            int totalPagesCount = (int)Math.Ceiling((double)totalMoviesCount / EntitiesPerPage);
            if (inputModel.PageNumber > totalPagesCount)
            {
                return BadRequest();
            }

            GetAllMoviesRequestData requestData = new GetAllMoviesRequestData
            {
                SearchQuery = inputModel.SearchQuery,
                GenreQuery = inputModel.GenreQuery,
                ReleaseYearQuery = inputModel.ReleaseYearQuery,
                SkipEntries = (inputModel.PageNumber - 1) * EntitiesPerPage,
                TakeEntries = EntitiesPerPage
            };

            IEnumerable<GetAllMoviesResponseModel> allMoviesResponseData = await this._movieService
                .GetAllMoviesAsync(requestData);

            bool hasFiltering = !(string.IsNullOrWhiteSpace(inputModel.SearchQuery)
                && string.IsNullOrWhiteSpace(inputModel.GenreQuery)
                && !inputModel.ReleaseYearQuery.HasValue);

            IEnumerable<MoviesIndexEntryViewModel> allMoviesViewModel = allMoviesResponseData
                .Select(m => new MoviesIndexEntryViewModel()
                {
                    Id = m.Id.ToString(),
                    Title = m.Title,
                    Genre = m.Genre,
                    Director = m.Director,
                    ReleaseDate = m.ReleaseDate.ToString(MovieReleaseDateFormat, CultureInfo.InvariantCulture),
                    ImageUrl = m.ImageUrl ?? DefaultImageUrl
                })
                .ToArray();

            MovieIndexViewModel indexViewModel = new MovieIndexViewModel()
            {
                SearchQuery = inputModel.SearchQuery,
                GenreQuery = inputModel.GenreQuery,
                ReleaseYearQuery = inputModel.ReleaseYearQuery,
                CurrentPage = inputModel.CurrentPage,
                TotalPages = totalPagesCount,
                PageNumber = inputModel.PageNumber
            };

            if (hasFiltering)
            {
                totalMoviesCount = await this._movieService
                    .GetMovieCountAsync(inputModel.SearchQuery, inputModel.GenreQuery, inputModel.ReleaseYearQuery);

                /* Reset pagination */
                indexViewModel.TotalPages = (int)Math.Ceiling((double)totalMoviesCount / EntitiesPerPage);
                indexViewModel.CurrentPage = 1;
                indexViewModel.PageNumber = 1;
            }

            if (IsUserAuthenticated())
            {
                IdentityUser? user = await this._userManager.FindByIdAsync(GetUserId()!);
                if (user == null)
                {
                    return BadRequest();
                }

                indexViewModel.IsUserManager = this._userManager
                    .IsInRoleAsync(user, ManagerRoleName).Result;

                foreach (MoviesIndexEntryViewModel movie in allMoviesViewModel)
                {
                    movie.IsInUserWatchlist = await this._watchlistService
                        .IsMovieInUserWatchlistAsync(GetUserId()!, Guid.Parse(movie.Id));
                }
            }

            indexViewModel.Movies = allMoviesViewModel;

            return View(allMoviesViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromForm] MovieFormInputModel input)
        {
            if (!ModelState.IsValid)
            {
                return View(input);
            }

            bool isReleaseDateValid = DateTime.TryParseExact(input.ReleaseDate,
                MovieReleaseDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime releaseDate);

            if (!isReleaseDateValid)
            {
                ModelState.AddModelError(nameof(MovieFormInputModel.ReleaseDate), ReleaseDateFormatMessage);
                return View(input);
            }

            CreateMovieRequestData createMovieRequestData = new CreateMovieRequestData
            {
                Title = input.Title,
                Genre = input.Genre,
                ReleaseDate = releaseDate,
                Duration = input.Duration,
                Director = input.Director,
                Description = input.Description,
                ImageUrl = input.ImageUrl
            };

            MovieServiceStatusResponseModel opStatusResponse = await this._movieService
                .CreateMovieAsync(createMovieRequestData);

            if (opStatusResponse.Status == MovieServiceResponseStatus.GeneralError)
            {
                ModelState.AddModelError(string.Empty, GeneralErrorMessage);
                return View(input);
            }

            return RedirectToAction(nameof(Index));
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Details([FromRoute] Guid? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            MovieExtendedDataResponseModel? movieExtendedData = await this._movieService
                .GetMovieExtendedDataByIdAsync(id.Value);

            if (movieExtendedData == null)
            {
                return NotFound();
            }

            MovieDetailsViewModel movieDetailsViewModel = new MovieDetailsViewModel()
            {
                Id = movieExtendedData.Id.ToString(),
                Title = movieExtendedData.Title,
                Genre = movieExtendedData.Genre,
                ReleaseDate = movieExtendedData.ReleaseDate.ToString(MovieReleaseDateFormat),
                ImageUrl = movieExtendedData.ImageUrl ?? DefaultImageUrl,
                Description = movieExtendedData.Description,
                Director = movieExtendedData.Director,
                Duration = movieExtendedData.Duration
            };

            return View(movieDetailsViewModel);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> DetailsPartial([FromRoute] Guid? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            MovieExtendedDataResponseModel? movieExtendedData = await this._movieService
                .GetMovieExtendedDataByIdAsync(id.Value);

            if (movieExtendedData == null)
            {
                return NotFound();
            }

            MovieDetailsViewModel movieDetailsViewModel = new MovieDetailsViewModel()
            {
                Id = movieExtendedData.Id.ToString(),
                Title = movieExtendedData.Title,
                Genre = movieExtendedData.Genre,
                ReleaseDate = movieExtendedData.ReleaseDate.ToString(MovieReleaseDateFormat),
                ImageUrl = movieExtendedData.ImageUrl ?? DefaultImageUrl,
                Description = movieExtendedData.Description,
                Director = movieExtendedData.Director,
                Duration = movieExtendedData.Duration
            };

            return PartialView("_MovieDetailsPartial", movieDetailsViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] Guid? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            MovieExtendedDataResponseModel? movieExtendedDataResponse = await this._movieService
                .GetMovieExtendedDataByIdAsync(id.Value);

            if (movieExtendedDataResponse == null)
            {
                return NotFound();
            }

            MovieFormInputModel movieFormModel = new MovieFormInputModel
            {
                Title = movieExtendedDataResponse.Title,
                Genre = movieExtendedDataResponse.Genre,
                Director = movieExtendedDataResponse.Director,
                Description = movieExtendedDataResponse.Description,
                Duration = movieExtendedDataResponse.Duration,
                ReleaseDate = movieExtendedDataResponse.ReleaseDate.ToString(MovieReleaseDateFormat),
                ImageUrl = movieExtendedDataResponse.ImageUrl
            };

            return View(movieFormModel);
        }


        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] Guid? id, [FromForm] MovieFormInputModel input)
        {
            if (id == null)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(input);
            }

            bool isReleaseDateValid = DateTime.TryParseExact(input.ReleaseDate,
                MovieReleaseDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime releaseDate);

            if (!isReleaseDateValid)
            {
                ModelState.AddModelError(nameof(MovieFormInputModel.ReleaseDate), ReleaseDateFormatMessage);
                return View(input);
            }

            EditMovieRequestData editMovieRequestData = new EditMovieRequestData
            {
                Id = id.Value,
                Title = input.Title,
                Genre = input.Genre,
                ReleaseDate = releaseDate,
                Duration = input.Duration,
                Director = input.Director,
                Description = input.Description,
                ImageUrl = input.ImageUrl
            };

            MovieServiceStatusResponseModel responseData = await this._movieService
                .EditMovieAsync(id.Value, editMovieRequestData);

            if (responseData.Status == MovieServiceResponseStatus.InvalidRequest)
            {
                return BadRequest();
            }

            if (responseData.Status == MovieServiceResponseStatus.NotFound)
            {
                return NotFound();
            }

            if (responseData.Status == MovieServiceResponseStatus.GeneralError)
            {
                ModelState.AddModelError(string.Empty, GeneralErrorMessage);
                return View(input);
            }

            return RedirectToAction(nameof(Details), new { id = id.Value.ToString() });
        }

        [HttpGet]
        public async Task<IActionResult> Delete([FromRoute] Guid? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            MovieBasicDataResponseModel? movieBasicData = await this._movieService
                .GetMovieBasicDataByIdAsync(id.Value);

            if (movieBasicData == null)
            {
                return NotFound();
            }

            MovieDeleteViewModel movieDeleteViewModel = new MovieDeleteViewModel
            {
                Id = movieBasicData.Id.ToString(),
                Title = movieBasicData.Title,
                ImageUrl = movieBasicData.ImageUrl ?? DefaultImageUrl
            };

            return View(movieDeleteViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Delete([FromRoute] Guid? id, [FromForm] MovieDeleteViewModel model)
        {
            if (id == null)
            {
                return BadRequest();
            }

            MovieServiceStatusResponseModel deleteStatus = await this._movieService
                .SoftDeleteMovieAsync(id.Value);

            if (deleteStatus.Status == MovieServiceResponseStatus.NotFound)
            {
                return NotFound();
            }

            if (deleteStatus.Status == MovieServiceResponseStatus.GeneralError)
            {
                ModelState.AddModelError(string.Empty, GeneralErrorMessage);
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
