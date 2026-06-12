namespace AiReportingBackend.Api.Models;

public record Report(
    string Answer,
    string ChartType,
    object Data
);