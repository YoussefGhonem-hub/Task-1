using ExamService.Application.Abstractions;
using ExamService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExamService.Infrastructure.Persistence;

public sealed class ExamSessionRepository : IExamSessionRepository
{
    private readonly AppDbContext _db;

    public ExamSessionRepository(AppDbContext db) => _db = db;

    public async Task<ExamSession?> GetByExamAndStudentAsync(Guid examId, string studentId) =>
        await _db.ExamSessions
            .Include(s => s.Answers)
            .FirstOrDefaultAsync(s => s.ExamId == examId && s.StudentId == studentId);

    public async Task AddAsync(ExamSession session) => await _db.ExamSessions.AddAsync(session);

    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}