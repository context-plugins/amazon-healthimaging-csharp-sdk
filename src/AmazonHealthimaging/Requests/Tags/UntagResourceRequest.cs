using System.Collections.Generic;

namespace AmazonHealthimaging.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the medical imaging resource that tags are being removed from.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// The keys for the tags to be removed from the medical imaging resource.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
