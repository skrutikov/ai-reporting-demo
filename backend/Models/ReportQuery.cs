namespace AiReportingBackend.Api.Models;

public enum ReportType
{
    Unknown,

    CustomerCountPerCountry,
    CustomerCountPerCity,
    CustomerCountPerContactTitle,

    CustomersWithoutRegion,
    Customers
}

public record ReportQuery(
    ReportType ReportType,
    string Visualization,
    string? Country,
    string? City,
    string? Region,
    string? ContactTitle
);