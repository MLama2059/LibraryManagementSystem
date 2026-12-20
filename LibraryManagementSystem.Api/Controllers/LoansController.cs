using FluentValidation;
using LibraryManagementSystem.Application.DTOs;
using LibraryManagementSystem.Application.Loans.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LibraryManagementSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class LoansController(ISender _sender) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> BorrowBook(BorrowBookDto dto, [FromServices] IValidator<BorrowBookCommand> _validator)
        {
            var memberId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (memberId is null)
            {
                return Unauthorized();
            }

            var command = new BorrowBookCommand(dto, memberId);

            var validationResult = await _validator.ValidateAsync(command);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.ToDictionary());
            }

            bool result = await _sender.Send(command);

            if (!result)
            {
                return BadRequest(new { Message = "The requested book is either not found or has no available copies remaining." });
            }

            return Ok(new { Message = "Book checked out successfully!" });
        }
    }
}
