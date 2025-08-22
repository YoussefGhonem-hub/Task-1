using ExamService.Application.Abstractions;
using ExamService.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace ExamService.Controllers;


[ApiController]
[Route("api/exams")]
public class ExamsController(IExamService examService) : ControllerBase
{
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] CreateExamRequest request)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        var result = await examService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { examId = result.ExamId }, result);
    }

    [HttpGet("{examId:guid}")]
    public async Task<IActionResult> GetById([FromRoute] Guid examId)
    {
        var exam = await examService.GetAsync(examId);
        return exam is null ? NotFound() : Ok(exam);
    }

    [HttpPost("{examId:guid}/start")]
    public async Task<IActionResult> Start([FromRoute] Guid examId, [FromBody] StartExamRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.StudentId)) return BadRequest("StudentId is required.");
        var res = await examService.StartAsync(examId, request);
        return res is null ? NotFound("Exam not found.") : Ok(res);
    }

    [HttpPost("{examId:guid}/submit")]
    public async Task<IActionResult> Submit([FromRoute] Guid examId, [FromBody] SubmitExamRequest request)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        var res = await examService.SubmitAsync(examId, request);
        return res is null ? NotFound("Exam or session not found.") : Ok(res);
    }
}