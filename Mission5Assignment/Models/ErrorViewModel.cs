namespace Mission5Assignment.Models;

/// <summary>
/// View model for the Error page. Holds the request ID so errors can be traced in logs.
/// </summary>
public class ErrorViewModel
{
    /// <summary>Unique ID for this request (from Activity or trace).</summary>
    public string? RequestId { get; set; }

    /// <summary>True when we have a request ID to display.</summary>
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
