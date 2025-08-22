using System.ComponentModel.DataAnnotations;

namespace ExamService.Application.DTOs;


public sealed record class CreateExamRequest
{
    [Required]
    public string Title { get; init; } = string.Empty;

    [Range(1, 24 * 60)]
    public int DurationMinutes { get; init; }

    [MinLength(1)]
    public List<CreateQuestionDto> Questions { get; init; } = new();
}
public sealed record CreateExamResponse(Guid ExamId);

public sealed record class CreateQuestionDto
{
    [Required]
    public string Text { get; init; } = string.Empty;

    [MinLength(2)]
    public List<string> Choices { get; init; } = new();

    [Range(0, int.MaxValue)]
    public int CorrectChoiceIndex { get; init; }
}

// Response DTOs can stay as-is (positional) since they aren't model-bound from requests.
public sealed record ExamResponse(
    Guid Id, string Title, int DurationMinutes, IReadOnlyList<QuestionView> Questions);

public sealed record QuestionView(Guid Id, string Text, IReadOnlyList<ChoiceView> Choices);
public sealed record ChoiceView(Guid Id, string Text);