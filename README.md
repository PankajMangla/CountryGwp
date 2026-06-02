# CountryGwp

Self-hosted Web API (console app, Kestrel) that returns the average gross written
premium over 2008-2015 for a country and a set of lines of business. Data is
mocked - a CSV is loaded into memory on startup and served via a repository.

## Run

Needs the .NET 8 SDK.

```
dotnet run --project CountryGwp.Api
```

Listens on http://localhost:9091. Swagger UI at http://localhost:9091/swagger.

## Endpoint

`POST http://localhost:9091/server/api/gwp/avg` (application/json)

Request:

```json
{
  "country": "ae",
  "lob": ["property", "transport"]
}
```

Response (avg GWP per LOB):

```json
{
  "property": 460000000,
  "transport": 449000000
}
```

LOBs with no data for that country are left out of the response.

- 400 if the body is missing/invalid (empty country or empty lob list)
- 404 if the country isn't in the data set
- 500 unhandled errors come back as ProblemDetails

Sample data is a small mocked set in `Data/gwp.csv` (country `ae` with property,
transport and liability; `gb` with property).

Quick check:

```
curl -X POST http://localhost:9091/server/api/gwp/avg -H "Content-Type: application/json" -d "{\"country\":\"ae\",\"lob\":[\"property\",\"transport\"]}"
```

## Tests

```
dotnet test
```

NUnit project under `CountryGwp.Tests` - an end-to-end test that spins up the
app via WebApplicationFactory and hits the endpoint.

## Solution layout

Split into the usual layers (Domain / Application / Infrastructure / API):

```
CountryGwp.Api              API host - controllers, Program.cs, appsettings, data file
CountryGwp.Application      service implementations (GwpService)
CountryGwp.Domain           models, interfaces, options, exceptions (no dependencies)
CountryGwp.Infrastructure   data access (InMemoryCsvGwpRepository)
CountryGwp.Tests            NUnit E2E test
```

References point inward: Infrastructure -> Domain, Application -> Domain +
Infrastructure, API -> all three.

## Notes

- Controller -> service -> repository. The repository interface (`IGwpRepository`,
  in Domain) hides the data source, so the CSV could be swapped for SQL/Mongo by
  adding an implementation in Infrastructure without touching the business logic.
- Wired through the built-in DI container; controller/service depend on
  interfaces only.
- Calls are async with a CancellationToken passed through.
- Results cached per request via IMemoryCache; cache key ignores LOB order.
- Data file path and the year window live in the `Gwp` section of appsettings.json.
