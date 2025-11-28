using ExamProgram.Domain.Models.DTOs.FilterResults;

namespace ExamProgram.Application.Implementations.Patterns.CQRS.Responses.Queries.Exams;

public class ExamFilterResponse(List<FilteredExamDto> filteredExamsDto, long totalCount)
{
    public ExamFilterResponse() : this([], 0)
    {
    }

    public List<FilteredExamDto> FilteredExamsDto { get; set; } = filteredExamsDto;
    public long TotalCount { get; set; } = totalCount;
}