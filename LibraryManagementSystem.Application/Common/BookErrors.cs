using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Application.Common
{
    public class BookErrors
    {
        public static readonly Error NotFound = new("Book.NotFound", "The book was not found.", ErrorType.NotFound);

        public static readonly Error NoCopiesAvailable = new("Book.NoCopiesAvailable", "No copies of this book are currently available.", ErrorType.Conflict);

        public static Error TotalBelowCopiesOnLoan(int onLoan) =>
            new("Book.TotalBelowCopiesOnLoan", $"Total copies cannot be lower than the {onLoan} copies currently on loan.", ErrorType.Conflict);
    }
}
