using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Domain.Constants
{
    public class Roles
    {
        public const string Admin = "Admin";
        public const string Librarian = "Librarian";
        public const string Member = "Member";
        public const string Staff = $"{Admin},{Librarian}";
    }
}
