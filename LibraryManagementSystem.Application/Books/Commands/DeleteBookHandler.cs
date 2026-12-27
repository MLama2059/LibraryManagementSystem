using LibraryManagementSystem.Application.Common;
using LibraryManagementSystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Application.Books.Commands
{
    public class DeleteBookHandler(IUnitOfWork _unitOfWork) : IRequestHandler<DeleteBookCommand, Result>
    {
        public async Task<Result> Handle(DeleteBookCommand request, CancellationToken cancellationToken)
        {
            var existingBook = await _unitOfWork.Books.GetBookByIdAsync(request.id);

            if (existingBook == null)
            {
                return Result.Failure(BookErrors.NotFound);
            }

            _unitOfWork.Books.DeleteBook(existingBook);
            await _unitOfWork.SaveChangesAsync();
            return Result.Success();
        }
    }
}
