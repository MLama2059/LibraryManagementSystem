using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Application.Common
{
    public enum ErrorType
    {
        Validation,
        NotFound,
        Conflict
    }

    public record Error(string Code, string Message, ErrorType Type);

    public class Result
    {
        public bool IsSuccess { get; }
        public Error? Error { get; }

        private Result(bool isSuccess, Error? error)
        {
            IsSuccess = isSuccess;
            Error = error;
        }

        public static Result Success() => new(true, null);
        public static Result Failure(Error error) => new(false, error);
    }
}
