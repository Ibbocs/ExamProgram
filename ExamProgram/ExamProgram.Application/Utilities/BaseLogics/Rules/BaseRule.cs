using ExamProgram.Domain.Models.Entities;
using ExamProgram.Repository.Abstractions;

namespace ExamProgram.Application.Utilities.BaseLogics.Rules;

public abstract class BaseRule(IUnitOfWork unitOfWork)
{
    public virtual async Task<(bool Success, Lesson Entity)> LessonMustBeExist(int id,
        bool isTracking = false)
    {
        var result = await unitOfWork.LessonRepository.GetByIdAsync(id, isTracking);
        if (result.Id == -1)
            return (false, result);
        return (true, result);
    }

    public virtual async Task<(bool Success, Student Entity)> StudentMustBeExist(int id,
        bool isTracking = false)
    {
        var result = await unitOfWork.StudentRepository.GetByIdAsync(id, isTracking);
        if (result.Id == -1)
            return (false, result);
        return (true, result);
    }

    public virtual async Task<(bool Success, Exam Entity)> ExamMustBeExist(int id,
        bool isTracking = false)
    {
        var result = await unitOfWork.ExamRepository.GetByIdAsync(id, isTracking);
        if (result.Id == -1)
            return (false, result);
        return (true, result);
    }
}