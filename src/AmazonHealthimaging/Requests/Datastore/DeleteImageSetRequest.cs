namespace AmazonHealthimaging.Requests.Datastore;

/// <summary>
/// The inputs of the DeleteImageSet operation.
/// </summary>
public sealed record DeleteImageSetRequest
{
    /// <summary>
    /// The data store identifier.
    /// </summary>
    public required string DatastoreId { get; init; }

    /// <summary>
    /// The image set identifier.
    /// </summary>
    public required string ImageSetId { get; init; }
}
