using LibraryManagementSystem.Application.Common;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Interfaces;
using MediatR;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Application.Books.Commands
{
    public class UpdateBookHandler(IUnitOfWork _unitOfWork) : IRequestHandler<UpdateBookCommand, Result>
    {
        public async Task<Result> Handle(UpdateBookCommand request, CancellationToken cancellationToken)
        {
            var existingBook = await _unitOfWork.Books.GetBookByIdAsync(request.id);
            if (existingBook == null)
            {
                return Result.Failure(BookErrors.NotFound);
            }

            // Calculate the inventory delta (difference)
            int copiesOnLoan = existingBook.TotalCopies - existingBook.AvailableCopies;
            if (request.dto.TotalCopies < copiesOnLoan)
            {
                return Result.Failure(BookErrors.TotalBelowCopiesOnLoan(copiesOnLoan));
            }

            existingBook.Title = request.dto.Title;
            existingBook.Author = request.dto.Author;
            existingBook.ISBN = request.dto.ISBN;
            existingBook.Genre = request.dto.Genre;
            existingBook.TotalCopies = request.dto.TotalCopies;
            existingBook.AvailableCopies = request.dto.TotalCopies - copiesOnLoan;

            _unitOfWork.Books.UpdateBook(existingBook);
            await _unitOfWork.SaveChangesAsync();
            return Result.Success();
        }
    }
}
