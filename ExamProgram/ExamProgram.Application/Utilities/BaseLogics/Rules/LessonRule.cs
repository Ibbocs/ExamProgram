using ExamProgram.Repository.Abstractions;

namespace ExamProgram.Application.Utilities.BaseLogics.Rules;

public class LessonRule(IUnitOfWork unitOfWork) : BaseRule(unitOfWork)
{
}