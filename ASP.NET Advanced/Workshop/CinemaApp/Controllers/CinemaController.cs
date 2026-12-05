using CinemaApp.Services.Core.Contracts;
using CinemaApp.Services.Core.Data.Cinema.Response;
using CinemaApp.Web.ViewModels.Cinema;
using CinemaApp.Web.ViewModels.CinemaMovie;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static CinemaApp.GCommon.ApplicationConstants;

namespace CinemaApp.Web.Controllers
{
    public class CinemaController : BaseController
    {
        private readonly ICinemaService _cinemaService;

        public CinemaController(ICinemaService cinemaService)
        {
            this._cinemaService = cinemaService;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<GetAllCinemasResponseModel> responseData = await this._cinemaService
                .GetAllCinemasAsync();

            IEnumerable<CinemaIndexViewModel> indexViewModel = responseData
                .Select(c => new CinemaIndexViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    Location = c.Location
                })
                .ToArray();

            return View(indexViewModel);
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("{action}/{slug}/{id}")]
        public async Task<IActionResult> Program([FromRoute] Guid? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            CinemaProgramResponseModel? responseData = await this._cinemaService
                .GetCinemaProgramByIdAsync(id.Value);

            if (responseData == null)
            {
                return NotFound();
            }

            IEnumerable<CinemaMovieViewModel> movies = responseData.Movies
                .Select(m => new CinemaMovieViewModel()
                {
                    Id = m.Id,
                    Title = m.Title,
                    Director = m.Director,
                    ImageUrl = m.ImageUrl ?? DefaultImageUrl
                })
                .ToArray();
            
            string cinemaName = (await this._cinemaService
                .GetCinemaNameByIdAsync(id.Value))!;

            CinemaProgramViewModel programViewModel = new CinemaProgramViewModel()
            {
                CinemaId = id.Value,
                CinemaName = cinemaName,
                Movies = movies
            };

            return View(programViewModel);
        }
    }
}
