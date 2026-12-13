using CinemaApp.Services.Core.Data.Movie.Request;
using CinemaApp.Services.Core.Data.Movie.Response;

namespace CinemaApp.Services.Core.Contracts
{
    public interface IMovieService
    {
        Task<IEnumerable<GetAllMoviesResponseModel>> GetAllMoviesAsync();

        Task<IEnumerable<GetAllMoviesResponseModel>> GetAllMoviesAsync(GetAllMoviesRequestData requestData);

        Task<MovieServiceStatusResponseModel> CreateMovieAsync(CreateMovieRequestData requestData);

        Task<MovieBasicDataResponseModel?> GetMovieBasicDataByIdAsync(Guid id);

        Task<MovieExtendedDataResponseModel?> GetMovieExtendedDataByIdAsync(Guid id);

        Task<MovieServiceStatusResponseModel> EditMovieAsync(Guid id, EditMovieRequestData requestData);

        Task<MovieServiceStatusResponseModel> SoftDeleteMovieAsync(Guid id);

        Task<MovieServiceStatusResponseModel> HardDeleteMovieAsync(Guid id);

        Task<int> GetMovieCountAsync();

        Task<int> GetMovieCountAsync(string? searchQuery, string? genreQuery, int? releaseYearQuery);
    }
}
