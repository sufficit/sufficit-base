using System;

namespace Sufficit.Sales;

/// <summary>Calendar changes that require a review of the issued coverage.</summary>
public sealed class IssuedCalendarConflictException : InvalidOperationException
{
    public IssuedCalendarConflictException(string message) : base(message) { }
}
