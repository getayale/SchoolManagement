namespace SchoolManagement.Application.Common.Exceptions;

public class DuplicateStudentException : Exception
{
    public DuplicateStudentException(string message)
        : base(message)
    {
    }
}