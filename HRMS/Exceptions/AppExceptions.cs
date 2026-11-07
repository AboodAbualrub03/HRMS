namespace HRMS.Exceptions
{
    public abstract class AppException : Exception
    {
        public abstract int StatusCode { get; }

        protected AppException(string message) : base(message)
        {
        }
    }

    public class BadRequestException : AppException
    {
        public override int StatusCode => StatusCodes.Status400BadRequest;

        public BadRequestException(string message) : base(message)
        {
        }
    }

    public class UnauthorizedException : AppException
    {
        public override int StatusCode => StatusCodes.Status401Unauthorized;

        public UnauthorizedException(string message) : base(message)
        {
        }
    }

    public class NotFoundException : AppException
    {
        public override int StatusCode => StatusCodes.Status404NotFound;

        public NotFoundException(string message) : base(message)
        {
        }
    }
}
