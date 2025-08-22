using System.ComponentModel.DataAnnotations;

namespace ExamService.Application.DTOs;

public sealed record SubmitExamRequest(
    [property: Required] string StudentId,
    [property: MinLength(1)] List<SubmitAnswerDto> Answers
);

public sealed record SubmitAnswerDto(Guid QuestionId, Guid ChoiceId);

public sealed record SubmitExamResponse(
    Guid SessionId,
    int TotalQuestions,
    int CorrectAnswers,
    int Score // 0..100
);