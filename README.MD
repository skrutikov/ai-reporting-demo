# AI Reporting Demo

This project uses the Northwind SQLite sample database:

- Source: https://github.com/jpwhite3/northwind-SQLite3
- License: MIT License
- Copyright (c) 2016 JP White

The database is used solely for demonstration and evaluation purposes.

## Overview

This demo demonstrates an AI-assisted reporting system.

Users can ask questions in natural language, such as:

- "Show customers by country"
- "Show customers from Germany"
- "List customers in London"
- "Show customers without region"

The system uses an LLM to convert user requests into structured report definitions. The backend executes predefined reports and returns data that is automatically visualized in the frontend.

## Architecture

![Architektur](Architecture.png)

## Technology Stack

### Frontend
- Angular
- Chart.js
- ng2-charts

### Backend
- ASP.NET Core
- Entity Framework Core
- SQLite
- OpenAI API

### Data Source
- Northwind sample database

## Current Features
- Supported Reports
- Customer Count per Country

#### Example 1:

"Show customers by country"

Result:

- Bar chart
- Number of customers grouped by country
- Customer Count per City

#### Example 2:

"Show customers by city"

Result:

- Bar chart
- Number of customers grouped by city
- Customer Count per Contact Title

#### Example 3:

"Which contact titles occur most often?"

Result:

- Bar chart
- Customers Without Region

#### Example 4:

"Show customers without region"

Result:

- Table
- Customer List

#### Examples 5:

"Show customers from Germany, list customers in London, show owners"

Result:

- Table
- Filtered customer list

## AI Approach

The LLM does not generate SQL.

Instead, it converts user input into a structured ReportQuery.

#### Example:

User input:

"Show customers from Germany"

Generated query:

```json
{
  "reportType": "Customers",
  "visualization": "table",
  "country": "Germany",
  "city": null,
  "region": null,
  "contactTitle": null
}
```

The backend validates the response against a JSON schema and maps it to a strongly typed ReportQuery object.

This approach was chosen because it is:

- safer than AI-generated SQL
- easier to test
- easier to extend
- predictable and controllable

## Dashboard

Reports can be saved to a personal dashboard.

Saved reports are currently stored in browser local storage and automatically restored after reopening the application.

## Running the Project

### Backend

Configure OpenAI API Key:

```bash
dotnet user-secrets set "OpenAI:ApiKey" "YOUR_KEY_HERE"
```

Run:

```bash
dotnet run
```

Backend endpoints:

```bash
GET  /api/health

GET  /api/test-db

POST /api/chat
```

The backend uses Entity Framework Core with SQLite and the Northwind database.

### Frontend

Install dependencies:

```bash
npm install
```

Run:

```bash
ng serve
```

Open:

http://localhost:4200

## Design Decisions

Why predefined report types?

- The goal of this prototype is reliability.

- Instead of allowing the LLM to generate arbitrary SQL, the AI selects one of several predefined report types and extracts parameters.

Benefits:

- safer
- easier to maintain
- prevents invalid SQL
- easier to validate

### Why JSON Schema?

- JSON Schema guarantees that the LLM returns a predictable structure.

- This reduces parsing errors and improves robustness.

- Why SQLite and Northwind?

- Northwind provides a realistic dataset while keeping the prototype simple and self-contained.

