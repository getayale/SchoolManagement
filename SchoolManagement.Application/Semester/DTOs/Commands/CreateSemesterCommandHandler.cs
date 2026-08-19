using MediatR;
using SchoolManagement.Application.Common.Interfaces;
using SchoolManagement.Application.Semesters.DTOs;

namespace SchoolManagement.Application.Semesters.Commands;

public class CreateSemesterCommandHandler
    : IRequestHandler<
        CreateSemesterCommand,
        SemesterResponseDto>
{
    private readonly ISemesterService _semesterService;

    public CreateSemesterCommandHandler(
        ISemesterService semesterService)
    {
        _semesterService = semesterService;
    }

    public async Task<SemesterResponseDto> Handle(
        CreateSemesterCommand request,
        CancellationToken cancellationToken)
    {
        return await _semesterService.CreateAsync(
            request,
            cancellationToken);
    }
}