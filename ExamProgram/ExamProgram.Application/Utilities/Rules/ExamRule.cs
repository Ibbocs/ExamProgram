using ExamProgram.Application.Utilities.BaseLogics.Rules;
using ExamProgram.Domain.Models.Entities;
using ExamProgram.Repository.Abstractions;

namespace ExamProgram.Application.Utilities.Rules;

public class ExamRule(IUnitOfWork unitOfWork) : BaseRule(unitOfWork)
{
}