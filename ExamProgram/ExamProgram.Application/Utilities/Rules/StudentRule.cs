using ExamProgram.Application.Utilities.BaseLogics.Rules;
using ExamProgram.Repository.Abstractions;

namespace ExamProgram.Application.Utilities.Rules;

public class StudentRule(IUnitOfWork unitOfWork) : BaseRule(unitOfWork)
{
}