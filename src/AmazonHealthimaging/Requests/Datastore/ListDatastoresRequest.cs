using AmazonHealthimaging.Models.Enums;

namespace AmazonHealthimaging.Requests.Datastore;

/// <summary>
/// The inputs of the ListDatastores operation.
/// </summary>
public sealed record ListDatastoresRequest
{
    /// <summary>
    /// The data store status.
    /// </summary>
    public DatastoreStatusListDatastores? DatastoreStatus { get; init; }

    /// <summary>
    /// The pagination token used to request the list of data stores on the next page.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// Valid Range: Minimum value of 1. Maximum value of 50.
    /// </summary>
    public int? MaxResults { get; init; }
}
