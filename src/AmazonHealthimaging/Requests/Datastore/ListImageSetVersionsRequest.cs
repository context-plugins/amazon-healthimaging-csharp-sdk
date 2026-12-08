namespace AmazonHealthimaging.Requests.Datastore;

/// <summary>
/// The inputs of the ListImageSetVersions operation.
/// </summary>
public sealed record ListImageSetVersionsRequest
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
    /// The pagination token used to request the list of image set versions on the next page.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The max results count.
    /// </summary>
    public int? MaxResults { get; init; }
}
