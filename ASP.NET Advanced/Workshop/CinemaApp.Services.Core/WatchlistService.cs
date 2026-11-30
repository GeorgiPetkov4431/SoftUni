using CinemaApp.Data.Models;
using CinemaApp.Data.Repository.Contracts;
using CinemaApp.Services.Core.Contracts;
using CinemaApp.Services.Core.Data.Watchlist.Enums;
using CinemaApp.Services.Core.Data.Watchlist.Response;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CinemaApp.Services.Core
{
    public class WatchlistService : IWatchlistService
    {
        private readonly IUserMovieRepository _userMovieRepository;
        private readonly IMovieRepository _movieRepository;
        private readonly UserManager<IdentityUser> _userManager;

        public WatchlistService(IUserMovieRepository userMovieRepository,
            IMovieRepository movieRepository,
            UserManager<IdentityUser> userManager)
        {
            this._userMovieRepository = userMovieRepository;
            this._movieRepository = movieRepository;
            this._userManager = userManager;
        }

        public async Task<UserFullWatchlistResponseData> GetUserFullWatchlistDataAsync(string userId)
        {
            IEnumerable<WatchlistMovieDataModel> userWatchlistMoviesData = await this._userMovieRepository
                .AllAsNoTracking()
                .Where(um => um.UserId.ToLower() == userId.ToLower())
                .Select(um => um.Movie)
                .Select(m => new WatchlistMovieDataModel()
                {
                    Id = m.Id,
                    Title = m.Title,
                    Genre = m.Genre,
                    ReleaseDate = m.ReleaseDate,
                    ImageUrl = m.ImageUrl
                })
                .OrderBy(m => m.Title)
                .ThenBy(m => m.Genre)
                .ToArrayAsync();

            UserFullWatchlistResponseData userFullWatchlistResponseData = new UserFullWatchlistResponseData()
            {
                Movies = userWatchlistMoviesData
            };

            return userFullWatchlistResponseData;
        }

        public async Task<bool> IsMovieInUserWatchlistAsync(string userId, Guid movieId)
        {
            bool isMovieInWatchlistResponse = await this._userMovieRepository
                .AllAsNoTracking()
                .AnyAsync(um => um.UserId.ToLower() == userId.ToLower() && um.MovieId == movieId);

            return isMovieInWatchlistResponse;
        }

        public async Task<WatchlistServiceStatusResponseModel> AddMovieToWatchlistAsync(string userId, Guid movieId)
        {
            WatchlistServiceStatusResponseModel responseData = new WatchlistServiceStatusResponseModel()
            {
                Status = WatchlistServiceResponseStatus.GeneralError,
                ErrorMessages = new List<string?>()
            };

            IdentityUser? user = await this._userManager.FindByIdAsync(userId);

            bool movieExists = await this._movieRepository
                .AllAsNoTracking()
                .AnyAsync(m => m.Id == movieId);

            if (!movieExists)
            {
                responseData.Status = WatchlistServiceResponseStatus.InvalidReference;
                responseData.ErrorMessages.Add("Referenced movie does not exist!");
            }

            if (user == null)
            {
                responseData.Status = WatchlistServiceResponseStatus.InvalidReference;
                responseData.ErrorMessages.Add("Referenced user does not exist!");
            }

            bool watchlistEntryExists = await this._userMovieRepository
                .AllAsNoTracking()
                .AnyAsync(m => m.MovieId == movieId && m.UserId.ToLower() == userId.ToLower());

            if (watchlistEntryExists)
            {
                responseData.Status = WatchlistServiceResponseStatus.DuplicatedEntry;
            }
            else
            {
                try
                {
                    UserMovie userMovie = new UserMovie()
                    {
                        UserId = userId,
                        MovieId = movieId
                    };

                    await this._userMovieRepository.AddAsync(userMovie);
                    await this._userMovieRepository.SaveChangesAsync();

                    responseData.Status = WatchlistServiceResponseStatus.Success;
                }
                catch (Exception ex)
                {
                    responseData.Status = WatchlistServiceResponseStatus.GeneralError;
                    responseData.ErrorMessages = new List<string?>() { ex.Message };
                }
            }

            return responseData;
        }

        public async Task<WatchlistServiceStatusResponseModel> RemoveMovieFromWatchlistAsync(string userId, Guid movieId)
        {
            WatchlistServiceStatusResponseModel responseData = new WatchlistServiceStatusResponseModel()
            {
                Status = WatchlistServiceResponseStatus.GeneralError,
                ErrorMessages = new List<string?>()
            };

            IdentityUser? user = await this._userManager.FindByIdAsync(userId);

            bool movieExists = await this._movieRepository
                .AllAsNoTracking()
                .AnyAsync(m => m.Id == movieId);

            if (!movieExists)
            {
                responseData.Status = WatchlistServiceResponseStatus.InvalidReference;
                responseData.ErrorMessages.Add("Referenced movie does not exist!");
            }

            if (user == null)
            {
                responseData.Status = WatchlistServiceResponseStatus.InvalidReference;
                responseData.ErrorMessages.Add("Referenced user does not exist!");
            }

            UserMovie? watchlistEntry = await this._userMovieRepository
                .All()
                .SingleOrDefaultAsync(m => m.MovieId == movieId && m.UserId.ToLower() == userId.ToLower());

            if (watchlistEntry == null)
            {
                responseData.Status = WatchlistServiceResponseStatus.EntityNotFound;
            }
            else
            {
                try
                {
                    this._userMovieRepository.Remove(watchlistEntry);
                    await this._userMovieRepository.SaveChangesAsync();

                    responseData.Status = WatchlistServiceResponseStatus.Success;
                }
                catch (Exception ex)
                {
                    responseData.Status = WatchlistServiceResponseStatus.GeneralError;
                    responseData.ErrorMessages = new List<string?>() { ex.Message };
                }
            }

            return responseData;
        }
    }
}
