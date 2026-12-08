namespace AmazonHealthimaging.Requests.Datastore;

/// <summary>
/// The inputs of the GetDatastore operation.
/// </summary>
public sealed record GetDatastoreRequest
{
    /// <summary>
    /// The data store identifier.
    /// </summary>
    public required string DatastoreId { get; init; }
}
