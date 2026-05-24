namespace DanceStudioApp.Application.Exceptions;

public abstract class DanceStudioException : Exception
{
    protected DanceStudioException(string message) : base(message) { }
}

public class PastClassException : DanceStudioException
{
    public PastClassException(string message) : base(message) { }
}

public class DuplicateBookingException : DanceStudioException
{
    public DuplicateBookingException(string message) : base(message) { }
}

public class InsufficientCreditsException : DanceStudioException
{
    public InsufficientCreditsException(string message) : base(message) { }
}

public class BookingNotFoundException : DanceStudioException
{
    public BookingNotFoundException(string message) : base(message) { }
}