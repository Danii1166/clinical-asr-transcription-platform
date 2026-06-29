using ClinicalAsr.Api.Endpoints;
using ClinicalAsr.Application.DependencyInjection;
using ClinicalAsr.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
});

builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Clinical ASR Transcription Platform",
        Version = "v1",
        Description = "Multi-provider clinical transcription orchestration with evidence-mapped summaries."
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularDev", policy =>
        policy.SetIsOriginAllowed(origin =>
                origin.StartsWith("http://localhost:", StringComparison.OrdinalIgnoreCase)
                || origin.StartsWith("http://127.0.0.1:", StringComparison.OrdinalIgnoreCase))
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials());
});

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseCors("AngularDev");

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.MapGet("/health", () => Results.Ok(new
    {
        status = "Healthy",
        service = "ClinicalAsr.Api",
        utc = DateTimeOffset.UtcNow
    }))
    .WithName("Health")
    .WithTags("Health")
    .ExcludeFromDescription();

app.MapJobEndpoints();

app.Run();

public partial class Program;
