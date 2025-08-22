namespace ExamService.Domain.Entities;
public class ExamSession
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ExamId { get; set; }
    public required string StudentId { get; set; }
    public DateTimeOffset StartedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? SubmittedAt { get; set; }

    public int? Score { get; set; } // 0-100

    public List<StudentAnswer> Answers { get; set; } = new();
}