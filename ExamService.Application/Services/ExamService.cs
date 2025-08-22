using ExamService.Application.Abstractions;
using ExamService.Application.DTOs;
using ExamService.Domain.Entities;

namespace ExamService.Application.Services;

public sealed class ExamService : IExamService
{
    private readonly IExamRepository _examRepo;
    private readonly IExamSessionRepository _sessionRepo;

    public ExamService(IExamRepository examRepo, IExamSessionRepository sessionRepo)
    {
        _examRepo = examRepo;
        _sessionRepo = sessionRepo;
    }

    public async Task<CreateExamResponse> CreateAsync(CreateExamRequest request)
    {
        var exam = new Exam
        {
            Title = request.Title.Trim(),
            DurationMinutes = request.DurationMinutes,
            Questions = request.Questions.Select(q =>
            {
                var choices = q.Choices.Select(c => new Choice { Text = c.Trim() }).ToList();
                if (q.CorrectChoiceIndex < 0 || q.CorrectChoiceIndex >= choices.Count)
                    throw new ArgumentOutOfRangeException(nameof(q.CorrectChoiceIndex), "CorrectChoiceIndex is out of range.");
                var correctChoiceId = choices[q.CorrectChoiceIndex].Id;

                return new Question
                {
                    Text = q.Text.Trim(),
                    Choices = choices,
                    CorrectChoiceId = correctChoiceId
                };
            }).ToList()
        };

        await _examRepo.AddAsync(exam);
        await _examRepo.SaveChangesAsync();
        return new CreateExamResponse(exam.Id);
    }

    public async Task<ExamResponse?> GetAsync(Guid examId)
    {
        var exam = await _examRepo.GetByIdAsync(examId);
        if (exam is null) return null;

        return new ExamResponse(
            exam.Id,
            exam.Title,
            exam.DurationMinutes,
            exam.Questions
                .Select(q => new QuestionView(
                    q.Id,
                    q.Text,
                    q.Choices.Select(c => new ChoiceView(c.Id, c.Text)).ToList()
                ))
                .ToList()
        );
    }

    public async Task<StartExamResponse?> StartAsync(Guid examId, StartExamRequest request)
    {
        var exam = await _examRepo.GetByIdAsync(examId);
        if (exam is null) return null;

        var existing = await _sessionRepo.GetByExamAndStudentAsync(examId, request.StudentId);
        var startedAt = existing?.StartedAt ?? DateTimeOffset.UtcNow;

        if (existing is null)
        {
            var session = new ExamSession
            {
                ExamId = examId,
                StudentId = request.StudentId,
                StartedAt = startedAt
            };
            await _sessionRepo.AddAsync(session);
            await _sessionRepo.SaveChangesAsync();
            existing = session;
        }

        var expires = startedAt.AddMinutes(exam.DurationMinutes);
        return new StartExamResponse(existing.Id, startedAt, expires);
    }

    public async Task<SubmitExamResponse?> SubmitAsync(Guid examId, SubmitExamRequest request)
    {
        var exam = await _examRepo.GetByIdAsync(examId);
        if (exam is null) return null;

        var session = await _sessionRepo.GetByExamAndStudentAsync(examId, request.StudentId);
        if (session is null) return null;

        if (session.SubmittedAt is not null)
        {
            // Idempotency: return last result
            var total = exam.Questions.Count;
            var correct = session.Score is int s
                ? (int)Math.Round(total * (s / 100.0))
                : session.Answers.Count(a =>
                    exam.Questions.Any(q => q.Id == a.QuestionId && q.CorrectChoiceId == a.ChoiceId));
            return new SubmitExamResponse(session.Id, total, correct, session.Score ?? 0);
        }

        // evaluate
        var answersByQ = request.Answers.ToDictionary(a => a.QuestionId, a => a.ChoiceId);
        var totalQuestions = exam.Questions.Count;
        var correctAnswers = exam.Questions.Count(q =>
            answersByQ.TryGetValue(q.Id, out var chosen) && chosen == q.CorrectChoiceId
        );
        var score = (int)Math.Round(100.0 * correctAnswers / Math.Max(1, totalQuestions));

        // store answers and finalize
        session.Answers = request.Answers.Select(a => new StudentAnswer
        {
            ExamSessionId = session.Id,
            QuestionId = a.QuestionId,
            ChoiceId = a.ChoiceId
        }).ToList();
        session.Score = score;
        session.SubmittedAt = DateTimeOffset.UtcNow;

        await _sessionRepo.SaveChangesAsync();

        return new SubmitExamResponse(session.Id, totalQuestions, correctAnswers, score);
    }
}