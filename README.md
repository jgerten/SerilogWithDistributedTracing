# Serilog Nesting Middleware POC

A proof-of-concept demonstrating advanced exception handling in ASP.NET Core 8 with Serilog, featuring:
- ✅ Nested exception logging (full exception chain capture)
- ✅ AggregateException handling (multiple concurrent failures)
- ✅ Correlation IDs for request tracking (distributed tracing ready)
- ✅ Exception.Data dictionary logging
- ✅ Security best practices (only correlation ID sent to frontend)

## Features

### Global Exception Handler
- Captures all unhandled exceptions
- Logs complete exception details including:
  - Exception type, message, and stack trace
  - Inner exceptions (all levels)
  - AggregateException inner exceptions
  - Exception.Data dictionary contents
- Returns only correlation ID to frontend (security best practice)
- Adds `X-Correlation-Id` header to responses

### Correlation IDs
- Uses `Activity.Current?.Id` for distributed tracing compatibility
- Falls back to `Guid.NewGuid()` for guaranteed uniqueness
- Works seamlessly with Application Insights, OpenTelemetry, etc.
- Globally unique across distributed/load-balanced environments

### Serilog Integration
- Structured logging with console output
- Request logging with elapsed time
- Context enrichment (UserAgent, RemoteIP)
- Clean, readable log format

## Quick Start

### Prerequisites
- .NET 8 SDK

### Run the Application

```bash
cd SerilogNestingMiddlewarePOC
dotnet run
```

The application will start on `http://localhost:5194`

### Access Points

1. **Test Dashboard**: http://localhost:5194
   - Interactive UI for testing all exception scenarios
   - Shows correlation IDs from response headers
   - Browser console shows detailed responses

2. **Swagger UI**: http://localhost:5194/swagger
   - API documentation
   - Try all endpoints directly

## Test Endpoints

### 1. Simple Exception
```
GET /api/TestException/simple
```
Throws a basic `InvalidOperationException`

### 2. Nested Exceptions (3 levels)
```
GET /api/TestException/inner
```
Demonstrates exception chaining with 3 levels:
- Outer: `ApplicationException`
- Middle: `InvalidOperationException`
- Inner: `ArgumentException`

### 3. Aggregate Exception
```
GET /api/TestException/aggregate
```
Throws `AggregateException` with 3 concurrent failures:
- `InvalidOperationException`
- `ArgumentNullException`
- `TimeoutException`

### 4. Deep Nesting (5 levels)
```
GET /api/TestException/deep
```
Deeply nested exception chain with 5 levels

### 5. Successful Request
```
GET /api/TestException/success
```
Returns 200 OK - demonstrates successful request logging

### 6. Exception with Custom Data
```
GET /api/TestException/with-data
```
Throws exception with custom `Exception.Data` dictionary:
- UserId
- Operation
- Timestamp
- RequestId

## Response Format

All exceptions return:

```json
{
  "Error": "Internal Server Error",
  "CorrelationId": "00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01",
  "Message": "An unexpected error occurred. Please contact support with the correlation ID if the issue persists."
}
```

**Response Header:**
```
X-Correlation-Id: 00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01
```

## Log Output Example

```
[14:23:45 INF] Starting Serilog Nesting Middleware POC
[14:23:45 INF] Serilog Nesting Middleware POC started successfully
[14:23:45 INF] Navigate to http://localhost:5194 for the test dashboard
[14:23:45 INF] Navigate to http://localhost:5194/swagger for API documentation
[14:23:52 INF] About to throw nested exceptions
[14:23:52 ERR] Unhandled exception: System.ApplicationException | CorrelationId: 00-abc123... | Path: /api/TestException/inner
System.ApplicationException: This is the outer exception
 ---> System.InvalidOperationException: This is the middle exception
 ---> System.ArgumentException: This is the innermost exception
[14:23:52 INF] HTTP GET /api/TestException/inner responded 500 in 45.2341ms
```

## Project Structure

```
SerilogNestingMiddlewarePOC/
├── Controllers/
│   └── TestExceptionController.cs    # Test endpoints
├── Middleware/
│   └── GlobalExceptionHandler.cs     # Exception handler
├── wwwroot/
│   └── exception-test.html            # Test dashboard UI
├── Program.cs                          # App configuration
├── appsettings.json                    # Configuration
├── SerilogNestingMiddlewarePOC.csproj # Project file
└── README.md                           # This file
```

## Key Technologies

- **ASP.NET Core 8**: Web API framework
- **Serilog.AspNetCore**: Structured logging
- **Swashbuckle**: Swagger/OpenAPI documentation
- **IExceptionHandler**: ASP.NET Core exception handling interface

## Security Best Practices Demonstrated

1. **No Stack Traces to Frontend**
   - Full exception details only logged server-side
   - Prevents information leakage (file paths, internal architecture)

2. **Correlation IDs for Debugging**
   - Frontend receives correlation ID only
   - Developers search logs with correlation ID for full details

3. **Distributed Tracing Ready**
   - Uses `Activity.Current?.Id` for W3C Trace Context standard
   - Compatible with Application Insights, OpenTelemetry, Jaeger, etc.

## Use Cases

This POC demonstrates patterns useful for:
- Production exception handling
- Distributed/microservices logging
- Troubleshooting with correlation IDs
- Security-conscious error responses
- Audit trail and compliance logging

## Extending This POC

To add more test scenarios:

1. Add new endpoint in `TestExceptionController.cs`
2. Add button in `wwwroot/exception-test.html`
3. Test via dashboard or Swagger

## License

This is a proof-of-concept for demonstration purposes.
