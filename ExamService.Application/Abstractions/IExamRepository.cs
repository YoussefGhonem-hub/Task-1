using ExamService.Domain.Entities;

namespace ExamService.Application.Abstractions;
public interface IExamRepository
{
    Task AddAsync(Exam exam);
    Task<Exam?> GetByIdAsync(Guid examId);
    Task SaveChangesAsync();
}