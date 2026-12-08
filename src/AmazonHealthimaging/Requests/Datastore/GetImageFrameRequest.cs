using AmazonHealthimaging.Models;

namespace AmazonHealthimaging.Requests.Datastore;

/// <summary>
/// The inputs of the GetImageFrame operation.
/// </summary>
public sealed record GetImageFrameRequest
{
    /// <summary>
    /// The data store identifier.
    /// </summary>
    public required string DatastoreId { get; init; }

    /// <summary>
    /// The image set identifier.
    /// </summary>
    public required string ImageSetId { get; init; }

    public ImageFrameInformation? Body { get; init; }
}
