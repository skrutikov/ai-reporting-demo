using System.Text.Json;
using AiReportingBackend.Api.Models;
using OpenAI.Chat;

namespace AiReportingBackend.Api.Services;

public class AiReportQueryService(ChatClient chatClient)
{
    public async Task<ReportQuery> ParseAsync(string message)
    {
        var reportTypes = string.Join(",", Enum.GetNames<ReportType>().Select(name => $"\"{name}\""));

        var schemaJson = $$"""
{
	"type": "object",
	"properties": {
		"reportType": {
			"type": "string",
			"enum": [{{reportTypes}}]
		},
		"visualization": {
			"type": "string",
			"enum": ["bar", "table"]
		},
		"country": {
			"type": ["string", "null"]
		},
		"city": {
			"type": ["string", "null"]
		},
		"region": {
			"type": ["string", "null"]
		},
		"contactTitle": {
			"type": ["string", "null"]
		}
	},
	"required": [
		"reportType",
		"visualization",
		"country",
		"city",
		"region",
		"contactTitle"
	],
	"additionalProperties": false
}
""";

        var options = new ChatCompletionOptions
        {
            ResponseFormat = ChatResponseFormat.CreateJsonSchemaFormat(
                jsonSchemaFormatName: "report_query",
                jsonSchema: BinaryData.FromString(schemaJson),
                jsonSchemaIsStrict: true)
        };

        var messages = new List<ChatMessage>
        {
            new SystemChatMessage($"""
            You convert user questions about the Northwind Customers table into a report query.

            Extract filters only if explicitly mentioned:
            - country: e.g. Germany, France, USA
            - city: e.g. London, Berlin, Paris
            - region: e.g. WA, CA
            - contactTitle: e.g. Owner, Sales Representative
            
            Use null for filters that are not mentioned.

            Examples:
            "Show customers from Germany"
            => reportType Customers, visualization table, country Germany

            "List customers in London"
            => reportType Customers, visualization table, city London

            "Show owners"
            => reportType Customers, visualization table, contactTitle Owner

            "Show customers by country"
            => reportType CustomerCountPerCountry, visualization bar, all filters null

            The Northwind Customers table contains customer/company data with fields such as:
            - CompanyName
            - ContactName
            - ContactTitle
            - City
            - Region
            - Country
            - Phone

            Available report types:
            - {nameof(ReportType.Customers)}: customer count grouped by country. Use this for questions like "show customers by country", "which countries have the most customers", or "Kunden nach L ndern".
            - {nameof(ReportType.CustomerCountPerCity)}: customer count grouped by city. Use this for questions like "show customers by city" or "Kunden nach St dten".
            - {nameof(ReportType.CustomersWithoutRegion)}: list or count customers where Region is empty or null. Use this for questions like "show customers without region".
            - {nameof(ReportType.CustomerCountPerContactTitle)}: customer count grouped by contact title. Use this for questions like "which contact titles occur most often".
            - {nameof(ReportType.Customers)}: list customers, optionally filtered by country, city, region, or contact title. Use this for questions like "show customers from Germany", "list customers in London", or "show owners".
            - {nameof(ReportType.Unknown)}: use this if the request cannot be answered with the available reports.

            Rules:
            - Do not invent new report types.
            - Do not generate SQL.
            - Use Unknown for unrelated questions or unsupported entities such as orders, products, invoices, revenue, employees, or suppliers.
            - Prefer bar visualization for grouped counts.
            - Prefer table visualization for lists.
            - Extract filter parameters only if the user explicitly mentions them.

            Do not generate SQL.
            Return only the structured JSON requested by the schema.
            """),
            new UserChatMessage(message)
        };

        var completion = await chatClient.CompleteChatAsync(messages, options);

        var json = completion.Value.Content[0].Text;

        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;

        var reportTypeText = root.GetProperty("reportType").GetString();
        var visualization = root.GetProperty("visualization").GetString() ?? "table";

        var reportType = Enum.TryParse<ReportType>(
            reportTypeText,
            ignoreCase: true,
            out var parsedReportType)
                ? parsedReportType
                : ReportType.Unknown;

        return new ReportQuery(
            reportType,
            visualization,
            root.GetProperty("country").GetString(),
            root.GetProperty("city").GetString(),
            root.GetProperty("region").GetString(),
            root.GetProperty("contactTitle").GetString()
        );
    }
}