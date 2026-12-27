using LibraryManagementSystem.Application.Common;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Application.Loans.Commands
{
    public class BorrowBookHandler(IUnitOfWork _unitOfWork) : IRequestHandler<BorrowBookCommand, Result>
    {
        public async Task<Result> Handle(BorrowBookCommand request, CancellationToken cancellationToken)
        {
            var existingBook = await _unitOfWork.Books.GetBookByIdAsync(request.dto.BookId);
            if (existingBook == null)
            {
                return Result.Failure(BookErrors.NotFound);
            }

            if (existingBook.AvailableCopies <= 0)
            {
                return Result.Failure(BookErrors.NoCopiesAvailable);
            }

            existingBook.AvailableCopies--;

            var loan = new Loan
            {
                BookId = request.dto.BookId,
                MemberId = request.memberId,
                BorrowDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(request.dto.LoanDays),
                IsReturned = false
            };

            await _unitOfWork.Loans.AddLoanAsync(loan);
            await _unitOfWork.SaveChangesAsync();

            return Result.Success();
        }
    }
}
