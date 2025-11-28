using ExamProgram.Application.Utilities.BaseLogics.Rules;
using ExamProgram.Repository.Abstractions;

namespace ExamProgram.Application.Utilities.Rules;

public class LessonRule(IUnitOfWork unitOfWork) : BaseRule(unitOfWork)
{
}