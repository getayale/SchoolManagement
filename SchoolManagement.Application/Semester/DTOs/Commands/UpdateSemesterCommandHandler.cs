using MediatR;
using SchoolManagement.Application.Common.Interfaces;
using SchoolManagement.Application.Semesters.DTOs;

namespace SchoolManagement.Application.Semesters.Commands;

public class UpdateSemesterCommandHandler
    : IRequestHandler<
        UpdateSemesterCommand,
        SemesterResponseDto?>
{
    private readonly ISemesterService _semesterService;

    public UpdateSemesterCommandHandler(
        ISemesterService semesterService)
    {
        _semesterService = semesterService;
    }

    public async Task<SemesterResponseDto?> Handle(
        UpdateSemesterCommand request,
        CancellationToken cancellationToken)
    {
        return await _semesterService.UpdateAsync(
            request.Id,
            request,
            cancellationToken);
    }
}