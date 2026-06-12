using AiReportingBackend.Api.Data;
using AiReportingBackend.Api.Models;

namespace AiReportingBackend.Api.Services;

public class ReportingService(AppDbContext dbContext)
{
    private readonly AppDbContext _dbContext = dbContext;

    public Report Execute(ReportQuery query)
    {
        return query.ReportType switch
        {
            ReportType.CustomerCountPerCountry => GetCustomersByCountry(query),
            ReportType.CustomerCountPerCity => GetCustomersByCity(query),
            ReportType.CustomersWithoutRegion => GetCustomersWithoutRegion(query),
            ReportType.CustomerCountPerContactTitle => GetCustomersByContactTitle(query),
            ReportType.Customers => GetCustomers(query),

            ReportType.Unknown => new Report(
                "Ich konnte die Anfrage nicht eindeutig einem Report zuordnen.",
                "table",
                new { labels = Array.Empty<string>(), values = Array.Empty<int>() }
            ),

            _ => new Report(
                "Dieser Report-Typ ist noch nicht implementiert.",
                "table",
                new { labels = Array.Empty<string>(), values = Array.Empty<int>() }
            )
        };
    }
     
    private Report GetCustomersByCountry(ReportQuery query)
    {
        var data = _dbContext.Customers
            .GroupBy(customer => customer.Country)
            .Select(group => new
            {
                Label = group.Key ?? "Unknown",
                Count = group.Count()
            })
            .OrderByDescending(x => x.Count)
            .ToList();

        return ToChartReport("Hier ist die Anzahl der Kunden nach Land:", "bar", data);
    }

    private Report GetCustomersByCity(ReportQuery query)
    {
        var data = _dbContext.Customers
            .GroupBy(customer => customer.City)
            .Select(group => new
            {
                Label = group.Key ?? "Unknown",
                Count = group.Count()
            })
            .OrderByDescending(x => x.Count)
            .ToList();

        return ToChartReport("Hier ist die Anzahl der Kunden nach Stadt:", "bar", data);
    }

    private Report GetCustomersByContactTitle(ReportQuery query)
    {
        var data = _dbContext.Customers
            .GroupBy(customer => customer.ContactTitle)
            .Select(group => new
            {
                Label = group.Key ?? "Unknown",
                Count = group.Count()
            })
            .OrderByDescending(x => x.Count)
            .ToList();

        return ToChartReport("Hier ist die Anzahl der Kunden nach Kontaktrolle:", "bar", data);
    }

    private Report GetCustomersWithoutRegion(ReportQuery query)
    {
        var customers = _dbContext.Customers
            .Where(customer => string.IsNullOrWhiteSpace(customer.Region))
            .OrderBy(customer => customer.CompanyName)
            .Select(customer => new
            {
                customer.CustomerId,
                customer.CompanyName,
                customer.ContactName,
                customer.City,
                customer.Country
            })
            .ToList();

        return new Report(
            $"Es wurden {customers.Count} Kunden ohne Region gefunden:",
            "table",
            customers
        );
    }

    private Report GetCustomers(ReportQuery query)
    {
        var customersQuery = _dbContext.Customers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Country))
        {
            customersQuery = customersQuery.Where(c => c.Country == query.Country);
        }

        if (!string.IsNullOrWhiteSpace(query.City))
        {
            customersQuery = customersQuery.Where(c => c.City == query.City);
        }

        if (!string.IsNullOrWhiteSpace(query.Region))
        {
            customersQuery = customersQuery.Where(c => c.Region == query.Region);
        }

        if (!string.IsNullOrWhiteSpace(query.ContactTitle))
        {
            customersQuery = customersQuery.Where(c => c.ContactTitle == query.ContactTitle);
        }

        var customers = customersQuery
            .OrderBy(c => c.CompanyName)
            .Select(c => new
            {
                c.CustomerId,
                c.CompanyName,
                c.ContactName,
                c.ContactTitle,
                c.City,
                c.Region,
                c.Country
            })
            .ToList();

        return new Report(
            $"Es wurden {customers.Count} Kunden gefunden:",
            "table",
            customers
        );
    }

    private static Report ToChartReport(string answer, string chartType, IEnumerable<dynamic> data)
    {
        var items = data.ToList();

        return new Report(
            answer,
            chartType,
            new
            {
                labels = items.Select(x => (string)x.Label).ToArray(),
                values = items.Select(x => (int)x.Count).ToArray()
            }
        );
    }
}