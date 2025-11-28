using ExamProgram.Domain.Models.DTOs.FilterResults;
using ExamProgram.Domain.Models.Entities;

namespace ExamProgram.Application.Implementations.Patterns.CQRS.Responses.Queries.Lessons;

public class LessonFilterResponse(List<FilteredLessonDto> filteredLessonsDto, long totalCount)
{
    public LessonFilterResponse() : this([], 0)
    {
    }

    public List<FilteredLessonDto> FilteredLessonsDto { get; set; } = filteredLessonsDto;
    public long TotalCount { get; set; } = totalCount;
}