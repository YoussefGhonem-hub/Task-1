namespace ExamService.Domain.Entities;
public class Choice
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Text { get; set; }

    // FK for Question
    public Guid QuestionId { get; set; }
}