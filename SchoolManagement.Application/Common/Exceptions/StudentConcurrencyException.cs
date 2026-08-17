namespace SchoolManagement.Application.Common.Exceptions;

public class StudentConcurrencyException : Exception
{
    public StudentConcurrencyException(string message)
        : base(message)
    {
    }
}