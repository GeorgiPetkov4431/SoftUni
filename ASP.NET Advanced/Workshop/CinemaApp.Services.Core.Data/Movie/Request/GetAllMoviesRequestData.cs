using System.ComponentModel.DataAnnotations;
using static CinemaApp.GCommon.InputValidationConstants.Movie;

namespace CinemaApp.Services.Core.Data.Movie.Request
{
    public class GetAllMoviesRequestData
    {
        [MaxLength(TitleMaxLength)]
        public string? SearchQuery { get; set; }

        [MaxLength(GenreMaxLength)]
        public string? GenreQuery { get; set; }

        [Range(ReleaseYearMinValue, ReleaseYearMaxValue)]
        public int? ReleaseYearQuery { get; set; }

        public int SkipEntries { get; set; }

        public int TakeEntries { get; set; }
    }
}
