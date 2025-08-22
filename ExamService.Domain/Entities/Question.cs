namespace ExamService.Domain.Entities;
public class Question
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Text { get; set; }

    public Guid CorrectChoiceId { get; set; }
    public List<Choice> Choices { get; set; } = new();

    // FK for Exam
    public Guid ExamId { get; set; }
}