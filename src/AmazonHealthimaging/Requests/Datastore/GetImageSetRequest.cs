namespace AmazonHealthimaging.Requests.Datastore;

/// <summary>
/// The inputs of the GetImageSet operation.
/// </summary>
public sealed record GetImageSetRequest
{
    /// <summary>
    /// The data store identifier.
    /// </summary>
    public required string DatastoreId { get; init; }

    /// <summary>
    /// The image set identifier.
    /// </summary>
    public required string ImageSetId { get; init; }

    /// <summary>
    /// The image set version identifier.
    /// </summary>
    public string? Version { get; init; }
}
