using ExamService.Application.DTOs;

namespace ExamService.Application.Abstractions;
public interface IExamService
{
    Task<CreateExamResponse> CreateAsync(CreateExamRequest request);
    Task<ExamResponse?> GetAsync(Guid examId);
    Task<StartExamResponse?> StartAsync(Guid examId, StartExamRequest request);
    Task<SubmitExamResponse?> SubmitAsync(Guid examId, SubmitExamRequest request);
}