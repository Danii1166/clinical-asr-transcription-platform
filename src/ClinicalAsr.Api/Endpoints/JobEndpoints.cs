using ClinicalAsr.Application.Dtos;
using ClinicalAsr.Application.UseCases;
using ClinicalAsr.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace ClinicalAsr.Api.Endpoints;

public static class JobEndpoints
{
    public static IEndpointRouteBuilder MapJobEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/jobs")
            .WithTags("Jobs");

        group.MapGet("/", async (ListJobs listJobs, CancellationToken ct) =>
            {
                var jobs = await listJobs.ExecuteAsync(ct);
                return Results.Ok(jobs);
            })
            .WithName("ListJobs")
            .Produces<IReadOnlyList<JobDto>>();

        group.MapGet("/{id:guid}", async (Guid id, GetJob getJob, CancellationToken ct) =>
            {
                var job = await getJob.ExecuteAsync(id, ct);
                return job is null
                    ? Results.Problem(
                        detail: $"Job '{id}' was not found.",
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Job not found")
                    : Results.Ok(job);
            })
            .WithName("GetJob")
            .Produces<JobDto>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/", async (
                [FromBody] CreateJobRequest request,
                StartTranscription start,
                CancellationToken ct) =>
            {
                if (string.IsNullOrWhiteSpace(request.FileName))
                {
                    return Results.Problem(
                        detail: "FileName is required.",
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "Invalid request");
                }

                var job = await start.ExecuteAsync(request, null, ct);
                return Results.Created($"/api/jobs/{job.Id}", job);
            })
            .WithName("CreateJob")
            .Produces<JobDto>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest);

        group.MapPost("/{id:guid}/summary", async (
                Guid id,
                GenerateSummary generateSummary,
                CancellationToken ct) =>
            {
                try
                {
                    var summary = await generateSummary.ExecuteAsync(id, ct);
                    return Results.Ok(summary);
                }
                catch (KeyNotFoundException ex)
                {
                    return Results.Problem(
                        detail: ex.Message,
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Job not found");
                }
                catch (InvalidOperationException ex)
                {
                    return Results.Problem(
                        detail: ex.Message,
                        statusCode: StatusCodes.Status409Conflict,
                        title: "Job not ready");
                }
            })
            .WithName("GenerateSummary")
            .Produces<ClinicalSummaryDto>()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        app.MapGet("/api/providers", () =>
            {
                var providers = Enum.GetValues<TranscriptionProviderKind>()
                    .Select(p => new { name = p.ToString(), value = (int)p });
                return Results.Ok(providers);
            })
            .WithName("ListProviders")
            .WithTags("Jobs");

        return app;
    }
}
