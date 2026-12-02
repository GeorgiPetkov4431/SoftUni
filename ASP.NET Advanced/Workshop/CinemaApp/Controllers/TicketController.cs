using CinemaApp.Services.Core.Contracts;
using CinemaApp.Services.Core.Data.Ticket.Response;
using CinemaApp.Web.ViewModels.UserTicket;
using Microsoft.AspNetCore.Mvc;
using static CinemaApp.GCommon.ApplicationConstants;

namespace CinemaApp.Web.Controllers
{
    public class TicketController : BaseController
    {
        private readonly ITicketService _ticketService;

        public TicketController(ITicketService ticketService)
        {
            this._ticketService = ticketService;
        }

        public async Task<IActionResult> Index()
        {
            string userId = GetUserId()!;

            IEnumerable<GetUserAllTicketsResponseModel> responseData = await this._ticketService
                .GetUserAllTicketsByUserIdAsync(userId);

            IEnumerable<UserTicketIndexViewModel> indexViewModel = responseData
                .Select(t => new UserTicketIndexViewModel()
                {
                    CinemaName = t.CinemaName,
                    MovieTitle = t.MovieTitle,
                    MovieImageUrl = t.MovieImageUrl ?? DefaultImageUrl,
                    Price = t.Price.ToString(PricesFormat),
                    TicketsCount = t.Quantity.ToString()
                })
                .ToArray();

            return View(indexViewModel);
        }
    }
}
