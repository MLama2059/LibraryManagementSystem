using LibraryManagementSystem.Application.Common;
using LibraryManagementSystem.Application.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Application.Loans.Commands
{
    public record BorrowBookCommand(BorrowBookDto dto, string memberId) : IRequest<Result>;
}
