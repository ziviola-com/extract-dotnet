namespace Ziviola.Extract.Core.Exceptions;

/// <summary>Base exception for all Ziviola SDK errors.</summary>
public class ZiviolaException : Exception
{
    public ZiviolaException(string message, Exception? inner = null)
        : base(message, inner) { }
}

/// <summary>HTTP API error with status code.</summary>
public class ApiException : ZiviolaException
{
    public int StatusCode { get; }
    public string? ErrorCode { get; }

    public ApiException(string message, int statusCode, string? errorCode = null, Exception? inner = null)
        : base(message, inner)
    {
        StatusCode = statusCode;
        ErrorCode = errorCode;
    }
}

public class AuthenticationException : ApiException
{
    public AuthenticationException(string message = "Authentication failed", Exception? inner = null)
        : base(message, 401, "authentication_error", inner) { }
}

public class ForbiddenException : ApiException
{
    public ForbiddenException(string message = "Forbidden", Exception? inner = null)
        : base(message, 403, "forbidden", inner) { }
}

public class NotFoundException : ApiException
{
    public NotFoundException(string message = "Not found", Exception? inner = null)
        : base(message, 404, "not_found", inner) { }
}

public class ValidationException : ApiException
{
    public Dictionary<string, string[]> Errors { get; }

    public ValidationException(string message = "Validation failed",
        Dictionary<string, string[]>? errors = null, Exception? inner = null)
        : base(message, 422, "validation_error", inner)
    {
        Errors = errors ?? new();
    }
}

public class RateLimitException : ApiException
{
    public int? Limit { get; }
    public int? Remaining { get; }
    public DateTimeOffset? ResetAt { get; }

    public RateLimitException(string message = "Rate limit exceeded",
        int? limit = null, int? remaining = null, DateTimeOffset? resetAt = null,
        Exception? inner = null)
        : base(message, 429, "rate_limit_exceeded", inner)
    {
        Limit = limit;
        Remaining = remaining;
        ResetAt = resetAt;
    }
}

public class PayloadTooLargeException : ApiException
{
    public PayloadTooLargeException(string message = "Payload too large", Exception? inner = null)
        : base(message, 413, "payload_too_large", inner) { }
}

public class InternalServerException : ApiException
{
    public InternalServerException(string message = "Internal server error", Exception? inner = null)
        : base(message, 500, "internal_server_error", inner) { }
}

public class ZiviolaTimeoutException : ZiviolaException
{
    public ZiviolaTimeoutException(string message = "Request timed out", Exception? inner = null)
        : base(message, inner) { }
}

public class ConnectionException : ZiviolaException
{
    public ConnectionException(string message = "Connection failed", Exception? inner = null)
        : base(message, inner) { }
}

public class JobFailedException : ZiviolaException
{
    public string JobId { get; }
    public string Product { get; }
    public string ErrorMessage { get; }

    public JobFailedException(string jobId, string product, string errorMessage, Exception? inner = null)
        : base($"Job {jobId} failed: {errorMessage}", inner)
    {
        JobId = jobId;
        Product = product;
        ErrorMessage = errorMessage;
    }
}
