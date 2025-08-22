namespace ExamService.Domain.Entities;
public class StudentAnswer
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ExamSessionId { get; set; }
    public Guid QuestionId { get; set; }
    public Guid ChoiceId { get; set; }
}