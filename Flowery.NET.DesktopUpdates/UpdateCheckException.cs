namespace Flowery.NET.DesktopUpdates;

internal enum UpdateCheckFailure
{
    Http,
    Signature,
    InvalidFeed
}

/// <summary>Identifies the failed update check stage and carries a detail suitable for a local diagnostic log.</summary>
internal sealed class UpdateCheckException : Exception
{
    internal UpdateCheckException(UpdateCheckFailure failure, string detail, Exception? innerException = null)
        : base(detail, innerException) => Failure = failure;

    public UpdateCheckFailure Failure { get; }
}
