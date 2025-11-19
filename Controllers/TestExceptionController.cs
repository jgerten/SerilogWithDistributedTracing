using Microsoft.AspNetCore.Mvc;

namespace SerilogNestingMiddlewarePOC.Controllers;

/// <summary>
/// Test controller for demonstrating exception logging and correlation IDs
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TestExceptionController : ControllerBase
{
    private readonly ILogger<TestExceptionController> _logger;

    public TestExceptionController(ILogger<TestExceptionController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Test 1: Simple exception
    /// </summary>
    [HttpGet("simple")]
    public IActionResult ThrowSimpleException()
    {
        _logger.LogInformation("About to throw a simple exception");
        throw new InvalidOperationException("This is a simple test exception");
    }

    /// <summary>
    /// Test 2: Exception with single inner exception
    /// </summary>
    [HttpGet("inner")]
    public IActionResult ThrowNestedExceptions()
    {
        _logger.LogInformation("About to throw nested exceptions");

        try
        {
            try
            {
                throw new ArgumentException("This is the innermost exception");
            }
            catch (Exception innerEx)
            {
                throw new InvalidOperationException("This is the middle exception", innerEx);
            }
        }
        catch (Exception ex)
        {
            throw new ApplicationException("This is the outer exception", ex);
        }
    }

    /// <summary>
    /// Test 3: AggregateException with multiple inner exceptions
    /// </summary>
    [HttpGet("aggregate")]
    public IActionResult ThrowAggregateException()
    {
        _logger.LogInformation("About to throw an AggregateException with multiple failures");

        var exceptions = new List<Exception>
        {
            new InvalidOperationException("First concurrent failure"),
            new ArgumentNullException("paramName", "Second concurrent failure"),
            new TimeoutException("Third concurrent failure - operation timed out")
        };

        throw new AggregateException("Multiple operations failed concurrently", exceptions);
    }

    /// <summary>
    /// Test 4: Deep nesting (5 levels)
    /// </summary>
    [HttpGet("deep")]
    public IActionResult ThrowDeeplyNestedExceptions()
    {
        _logger.LogInformation("About to throw deeply nested exceptions (5 levels)");

        try
        {
            try
            {
                try
                {
                    try
                    {
                        throw new ArgumentException("Level 5: Innermost exception - invalid argument");
                    }
                    catch (Exception ex5)
                    {
                        throw new InvalidOperationException("Level 4: Invalid operation state", ex5);
                    }
                }
                catch (Exception ex4)
                {
                    throw new TimeoutException("Level 3: Operation timed out", ex4);
                }
            }
            catch (Exception ex3)
            {
                throw new UnauthorizedAccessException("Level 2: Access denied", ex3);
            }
        }
        catch (Exception ex2)
        {
            throw new ApplicationException("Level 1: Application error at top level", ex2);
        }
    }

    /// <summary>
    /// Test 5: Successful request (should log with 200 status)
    /// </summary>
    [HttpGet("success")]
    public IActionResult TestSuccessfulRequest()
    {
        _logger.LogInformation("Processing a successful test request");

        return Ok(new
        {
            Message = "Request completed successfully",
            Timestamp = DateTime.UtcNow,
            TestData = new
            {
                Id = Guid.NewGuid(),
                Status = "Success",
                Description = "This request should be logged with 200 status code"
            }
        });
    }

    /// <summary>
    /// Test 6: Exception with custom data
    /// </summary>
    [HttpGet("with-data")]
    public IActionResult ThrowExceptionWithData()
    {
        _logger.LogInformation("About to throw exception with custom data");

        var exception = new InvalidOperationException("Exception with additional context data");
        exception.Data["UserId"] = "test-user-123";
        exception.Data["Operation"] = "TestOperation";
        exception.Data["Timestamp"] = DateTime.UtcNow;
        exception.Data["RequestId"] = Guid.NewGuid();

        throw exception;
    }
}
