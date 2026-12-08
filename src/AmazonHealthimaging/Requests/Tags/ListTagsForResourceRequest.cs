namespace AmazonHealthimaging.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the medical imaging resource to list tags for.
    /// </summary>
    public required string ResourceArn { get; init; }
}
