using AmazonHealthimaging.Models;

namespace AmazonHealthimaging.Requests.Datastore;

/// <summary>
/// The inputs of the CreateDatastore operation.
/// </summary>
public sealed record CreateDatastoreRequest
{
    public DatastoreRequest? Body { get; init; }
}
