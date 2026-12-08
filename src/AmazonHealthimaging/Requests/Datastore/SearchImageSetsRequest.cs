using AmazonHealthimaging.Models;

namespace AmazonHealthimaging.Requests.Datastore;

/// <summary>
/// The inputs of the SearchImageSets operation.
/// </summary>
public sealed record SearchImageSetsRequest
{
    /// <summary>
    /// The identifier of the data store where the image sets reside.
    /// </summary>
    public required string DatastoreId { get; init; }

    /// <summary>
    /// The maximum number of results that can be returned in a search.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token used for pagination of results returned in the response. Use the token returned from the previous request to continue results where the previous request ended.
    /// </summary>
    public string? NextToken { get; init; }

    public SearchCriteria? Body { get; init; }
}
