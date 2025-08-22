using ExamService.Domain.Entities;

namespace ExamService.Application.Abstractions;
public interface IExamSessionRepository
{
    Task<ExamSession?> GetByExamAndStudentAsync(Guid examId, string studentId);
    Task AddAsync(ExamSession session);
    Task SaveChangesAsync();
}