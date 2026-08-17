using MediatR;
using SchoolManagement.Application.Common.Interfaces;

namespace SchoolManagement.Application.Students.Commands;

public class DeleteStudentCommandHandler
    : IRequestHandler<DeleteStudentCommand, bool>
{
    private readonly IStudentService _studentService;

    public DeleteStudentCommandHandler(
        IStudentService studentService)
    {
        _studentService = studentService;
    }

    public async Task<bool> Handle(
        DeleteStudentCommand request,
        CancellationToken cancellationToken)
    {
        return await _studentService.DeleteAsync(
            request.Id,
            cancellationToken);
    }
}