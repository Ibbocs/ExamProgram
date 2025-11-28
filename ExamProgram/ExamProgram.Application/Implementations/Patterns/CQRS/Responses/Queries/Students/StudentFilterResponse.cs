using ExamProgram.Domain.Models.DTOs.FilterResults;

namespace ExamProgram.Application.Implementations.Patterns.CQRS.Responses.Queries.Students;

public class StudentFilterResponse(List<FilteredStudentDto> filteredStudentsDto, long totalCount)
{
    public StudentFilterResponse() : this([], 0)
    {
    }

    public List<FilteredStudentDto> FilteredStudentsDto { get; set; } = filteredStudentsDto;
    public long TotalCount { get; set; } = totalCount;
}