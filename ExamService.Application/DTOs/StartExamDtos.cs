namespace ExamService.Application.DTOs;

public sealed record StartExamRequest(string StudentId);

public sealed record StartExamResponse(
    Guid SessionId,
    DateTimeOffset StartedAt,
    DateTimeOffset ExpiresAt
);