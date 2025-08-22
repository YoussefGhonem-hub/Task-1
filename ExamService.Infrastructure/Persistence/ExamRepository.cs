using ExamService.Application.Abstractions;
using ExamService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExamService.Infrastructure.Persistence;

public sealed class ExamRepository : IExamRepository
{
    private readonly AppDbContext _db;

    public ExamRepository(AppDbContext db) => _db = db;

    public async Task AddAsync(Exam exam) => await _db.Exams.AddAsync(exam);

    public async Task<Exam?> GetByIdAsync(Guid examId) =>
        await _db.Exams
            .Include(e => e.Questions)
                .ThenInclude(q => q.Choices)
            .FirstOrDefaultAsync(e => e.Id == examId);

    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}