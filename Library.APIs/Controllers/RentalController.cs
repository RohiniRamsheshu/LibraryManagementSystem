using Library.Development.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Library.APIs.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RentalController : ControllerBase
    {
        private readonly IRentalService _rentalService;

        public RentalController(IRentalService rentalService)
        {
            _rentalService = rentalService;
        }

        [HttpPost("rent")]
        public async Task<IActionResult> RentBook([FromQuery] int bookId, [FromQuery] int memberId)
        {
            var result = await _rentalService.RentBookAsync(bookId, memberId);
            return result ? Ok("Book rented successfully.") : BadRequest("Return failed.");
        }

        [HttpPost("return")]
        public async Task<IActionResult> ReturnBook([FromQuery] int bookId, [FromQuery] int memberId)
        {
            try
            {
                var message = await _rentalService.ReturnBookAsync(bookId, memberId);
                return Ok(new { message = message ?? "Book returned successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }


        
        [HttpGet("history")]
        public async Task<IActionResult> GetRentalHistory([FromQuery] int memberId)
        {
            try
            {
                var history = await _rentalService.GetRentalHistoryAsync(memberId);
                return Ok(history);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }


}
