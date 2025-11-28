using ExamProgram.Repository.Abstractions.Repositories;

namespace ExamProgram.Repository.Abstractions;

public interface IUnitOfWork
{
    int Commit();
    Task<int> CommitAsync();
    void BeginTransaction(bool isDapper = false);
    void RollbackTransaction(bool isDapper = false);
    void CommitTransaction(bool isDapper = false);

    public ILessonRepository LessonRepository { get; }
    public IStudentRepository StudentRepository { get; }
    public IExamRepository ExamRepository { get; }
}