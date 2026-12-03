using CinemaApp.Services.Core.Contracts;
using CinemaApp.Services.Core.Data.Projection.Response;
using CinemaApp.Services.Core.Data.Ticket.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using static CinemaApp.GCommon.InputValidationConstants.Ticket;

namespace CinemaApp.Web.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketApiController : ControllerBase
    {
        private readonly ITicketService _ticketService;
        private readonly IProjectionService _projectionService;

        public TicketApiController(ITicketService ticketService, IProjectionService projectionService)
        {
            this._ticketService = ticketService;
            this._projectionService = projectionService;
        }

        [Authorize]
        [AutoValidateAntiforgeryToken]
        [HttpGet("[action]")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> BuyTiket([FromForm] Guid? projectionId, [FromForm] int quantity)
        {
            if (!projectionId.HasValue || quantity <= MinimumPurchaseQuantity)
            {
                return BadRequest();
            }

            int ticketsAvalable = await this._projectionService
                .GetProjectionAvailabilityAsync(projectionId.Value);
            int ticketsBought = await this._ticketService
                .GetBoughtTicketsPerProjectionAsync(projectionId.Value);

            if (ticketsBought + quantity > ticketsAvalable)
            {
                return BadRequest("The available tickets are less than the selected quantity!");
            }

            BuyTicketsRequestModel requestData = new BuyTicketsRequestModel
            {
                ProjectionId = projectionId.Value,
                Quantity = quantity,
                UserId = GetUserId()!
            };

            bool ticketBuySuccess = await this._ticketService
                .BuyTicketsByUserIdAndProjectionIdAsync(requestData);

            if (!ticketBuySuccess)
            {
                return NotFound();
            }

            return Ok();
        }

        private string? GetUserId()
        {
            return this.User.FindFirstValue(ClaimTypes.NameIdentifier);
        }
    }
}
