namespace AmazonHealthimaging.Requests.Datastore;

/// <summary>
/// The inputs of the DeleteDatastore operation.
/// </summary>
public sealed record DeleteDatastoreRequest
{
    /// <summary>
    /// The data store identifier.
    /// </summary>
    public required string DatastoreId { get; init; }
}
