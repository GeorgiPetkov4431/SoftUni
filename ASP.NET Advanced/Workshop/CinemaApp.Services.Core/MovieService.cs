using CinemaApp.Data.Models;
using CinemaApp.Data.Repository.Contracts;
using CinemaApp.Services.Common.Utilities;
using CinemaApp.Services.Core.Contracts;
using CinemaApp.Services.Core.Data.Movie.Enums;
using CinemaApp.Services.Core.Data.Movie.Request;
using CinemaApp.Services.Core.Data.Movie.Response;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CinemaApp.Services.Core
{
    public class MovieService : IMovieService
    {
        //private readonly CinemaAppDbContext _dbContext;
        private readonly IMovieRepository _movieRepository;

        private readonly BasicModelValidator _modelValidator;
        private readonly ILogger<MovieService> _logger;

        public MovieService(IMovieRepository movieRepository, ILogger<MovieService> logger)
        {
            this._movieRepository = movieRepository;
            this._modelValidator = new BasicModelValidator();
            this._logger = logger;
        }

        public async Task<IEnumerable<GetAllMoviesResponseModel>> GetAllMoviesAsync()
        {
            /* TODO: Implement Mapperly for auto generation of mapping code */
            IEnumerable<GetAllMoviesResponseModel> moviesResponseData = await this._movieRepository
                .AllAsNoTracking()
                .OrderBy(m => m.Title)
                .ThenBy(m => m.Id)
                .Where(m => m.IsDeleted == false)
                .Select(m => new GetAllMoviesResponseModel()
                {
                    Id = m.Id,
                    Title = m.Title,
                    Genre = m.Genre,
                    Director = m.Director,
                    ReleaseDate = m.ReleaseDate,
                    ImageUrl = m.ImageUrl
                })
                .ToArrayAsync();

            return moviesResponseData;
        }

        public async Task<IEnumerable<GetAllMoviesResponseModel>> GetAllMoviesAsync(GetAllMoviesRequestData requestData)
        {
            if (!this._modelValidator.IsValid(requestData))
            {
                return new List<GetAllMoviesResponseModel>();
            }

            IQueryable<Movie> getAllMoviesQuery = this._movieRepository
                .AllAsNoTracking();

            if (!string.IsNullOrWhiteSpace(requestData.SearchQuery))
            {
                /* TODO: Use Full-Text/Free-Text search when installation succeeds */
                getAllMoviesQuery = getAllMoviesQuery
                    .Where(m => EF.Functions.Like(m.Title, $"%{requestData.SearchQuery}%"));
            }

            if (!string.IsNullOrWhiteSpace(requestData.GenreQuery))
            {
                getAllMoviesQuery = getAllMoviesQuery
                    .Where(m => EF.Functions.Like(m.Genre, $"%{requestData.GenreQuery}%"));
            }

            if (requestData.ReleaseYearQuery.HasValue)
            {
                getAllMoviesQuery = getAllMoviesQuery
                    .Where(m => m.ReleaseDate.Year == requestData.ReleaseYearQuery.Value);
            }

            IEnumerable<GetAllMoviesResponseModel> moviesResponseData = await getAllMoviesQuery
                .OrderBy(m => m.Title)
                .ThenBy(m => m.Id)
                .Where(m => m.IsDeleted == false)
                .Select(m => new GetAllMoviesResponseModel()
                {
                    Id = m.Id,
                    Title = m.Title,
                    Genre = m.Genre,
                    Director = m.Director,
                    ReleaseDate = m.ReleaseDate,
                    ImageUrl = m.ImageUrl
                })
                .Skip(requestData.SkipEntries)
                .Take(requestData.TakeEntries)
                .ToArrayAsync();

            return moviesResponseData;
        }

        public async Task<MovieServiceStatusResponseModel> CreateMovieAsync(CreateMovieRequestData requestData)
        {
            MovieServiceStatusResponseModel response = new MovieServiceStatusResponseModel();
            bool isInputDataValid = this._modelValidator.IsValid(requestData);

            if (!isInputDataValid)
            {
                response.Status = MovieServiceResponseStatus.InvalidRequest;
                response.ErrorMessages = this._modelValidator.ValidationResults.Select(vr => vr.ErrorMessage);
            }
            else
            {
                Movie movie = new Movie()
                {
                    Title = requestData.Title,
                    Genre = requestData.Genre,
                    Director = requestData.Director,
                    ReleaseDate = requestData.ReleaseDate,
                    Duration = requestData.Duration,
                    Description = requestData.Description,
                    ImageUrl = requestData.ImageUrl
                };

                try
                {
                    await this._movieRepository.AddAsync(movie);
                    await this._movieRepository.SaveChangesAsync();

                    response.Status = MovieServiceResponseStatus.Success;
                }
                catch (DbUpdateException ex)
                {
                    /* TODO: Log the exception details for further analysis and debugging. */

                    response.Status = MovieServiceResponseStatus.GeneralError;
                    response.ErrorMessages = new List<string?>() { ex.Message };
                }
            }

            return response;
        }

        public async Task<MovieBasicDataResponseModel?> GetMovieBasicDataByIdAsync(Guid id)
        {
            MovieBasicDataResponseModel? responseData = null;
            Movie? movie = await this._movieRepository
                .FindByIdAsync(id);

            if (movie != null)
            {
                responseData = new MovieBasicDataResponseModel()
                {
                    Id = movie.Id,
                    Title = movie.Title,
                    Genre = movie.Genre,
                    ImageUrl = movie.ImageUrl
                };
            }

            return responseData;
        }

        public async Task<MovieExtendedDataResponseModel?> GetMovieExtendedDataByIdAsync(Guid id)
        {
            MovieExtendedDataResponseModel? responseData = null;
            Movie? movie = await this._movieRepository
                .FindByIdAsync(id);

            if (movie != null)
            {
                responseData = new MovieExtendedDataResponseModel()
                {
                    Id = movie.Id,
                    Title = movie.Title,
                    Genre = movie.Genre,
                    Director = movie.Director,
                    ReleaseDate = movie.ReleaseDate,
                    Duration = movie.Duration,
                    Description = movie.Description,
                    ImageUrl = movie.ImageUrl
                };
            }

            return responseData;
        }

        public async Task<MovieServiceStatusResponseModel> EditMovieAsync(Guid id, EditMovieRequestData requestData)
        {
            MovieServiceStatusResponseModel response = new MovieServiceStatusResponseModel()
            {
                Status = MovieServiceResponseStatus.GeneralError,
                ErrorMessages = new List<string?>()
            };

            Movie? movie = await this._movieRepository
                .FindByIdAsync(requestData.Id);

            if (movie == null)
            {
                response.Status = MovieServiceResponseStatus.NotFound;
            }

            bool isRequestDataValid = this._modelValidator.IsValid(requestData);
            if (!isRequestDataValid)
            {
                response.Status = MovieServiceResponseStatus.InvalidRequest;
                response.ErrorMessages = this._modelValidator.ValidationResults.Select(vr => vr.ErrorMessage);
            }

            try
            {
                if (movie != null)
                {
                    movie.Title = requestData.Title;
                    movie.Description = requestData.Description;
                    movie.ImageUrl = requestData.ImageUrl;
                    movie.Director = requestData.Director;
                    movie.Genre = requestData.Genre;
                    movie.ReleaseDate = requestData.ReleaseDate;
                    movie.Duration = requestData.Duration;

                    this._movieRepository.Update(movie);
                    await this._movieRepository.SaveChangesAsync();
 
                    response.Status = MovieServiceResponseStatus.Success;
                }
            }
            catch (DbUpdateException ex)
            {
                response.Status = MovieServiceResponseStatus.GeneralError;
                response.ErrorMessages = new List<string?>() { ex.Message };
            }

            return response;
        }

        public async Task<MovieServiceStatusResponseModel> SoftDeleteMovieAsync(Guid id)
        {
            MovieServiceStatusResponseModel response = new MovieServiceStatusResponseModel()
            {
                Status = MovieServiceResponseStatus.GeneralError,
                ErrorMessages = new List<string?>()
            };

            Movie? movie = await this._movieRepository
                .FindByIdAsync(id);

            if (movie == null)
            {
                response.Status = MovieServiceResponseStatus.NotFound;

                return response;
            }

            if (movie.IsDeleted)
            {
                this._logger.LogWarning($"Soft delete was performed for already-deleted entity! Entity ID: {id}");
                response.Status = MovieServiceResponseStatus.Success;
            }
            else
            {
                try
                {
                    this._movieRepository.SoftDelete(movie);
                    await this._movieRepository.SaveChangesAsync();

                    response.Status = MovieServiceResponseStatus.Success;
                }
                catch (Exception ex)
                {
                    response.Status = MovieServiceResponseStatus.GeneralError;
                    response.ErrorMessages = new List<string?>() { ex.Message };
                }
            }

            return response;
        }

        public async Task<MovieServiceStatusResponseModel> HardDeleteMovieAsync(Guid id)
        {
            MovieServiceStatusResponseModel response = new MovieServiceStatusResponseModel()
            {
                Status = MovieServiceResponseStatus.GeneralError,
                ErrorMessages = new List<string?>()
            };

            Movie? movie = await this._movieRepository
                .FindByIdAsync(id);

            if (movie == null)
            {
                response.Status = MovieServiceResponseStatus.NotFound;

                return response;
            }

            if (movie.IsDeleted)
            {
                this._logger.LogWarning($"Hard delete was performed for soft-deleted entity! Entity ID: {id}");
            }

            try
            {
                this._movieRepository.Remove(movie);
                await this._movieRepository.SaveChangesAsync();

                response.Status = MovieServiceResponseStatus.Success;
            }
            catch (Exception ex)
            {
                response.Status = MovieServiceResponseStatus.GeneralError;
                response.ErrorMessages = new List<string?>() { ex.Message };
            }

            return response;
        }

        public async Task<int> GetMovieCountAsync()
        {
            int movieCount = await this._movieRepository
                .AllAsNoTracking()
                .CountAsync();

            return movieCount;
        }

        public async Task<int> GetMovieCountAsync(string? searchQuery, string? genreQuery, int? releaseYearQuery)
        {
            IQueryable<Movie> dbMoviesQuery = this._movieRepository
                .AllAsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                dbMoviesQuery = dbMoviesQuery
                    .Where(m => EF.Functions.Like(m.Title, $"%{searchQuery}%"));
            }

            if (!string.IsNullOrWhiteSpace(genreQuery))
            {
                dbMoviesQuery = dbMoviesQuery
                    .Where(m => EF.Functions.Like(m.Genre, $"%{genreQuery}%"));
            }

            if (releaseYearQuery.HasValue)
            {
                dbMoviesQuery = dbMoviesQuery
                    .Where(m => m.ReleaseDate.Year == releaseYearQuery.Value);
            }

            int movieCount = await dbMoviesQuery.CountAsync();

            return movieCount;
        }
    }
}
