using AmazonHealthimaging.Models;

namespace AmazonHealthimaging.Requests.Datastore;

/// <summary>
/// The inputs of the CopyImageSet operation.
/// </summary>
public sealed record CopyImageSetRequest
{
    /// <summary>
    /// The data store identifier.
    /// </summary>
    public required string DatastoreId { get; init; }

    /// <summary>
    /// The source image set identifier.
    /// </summary>
    public required string SourceImageSetId { get; init; }

    /// <summary>
    /// Providing this parameter will force completion of the CopyImageSet operation, even if there are inconsistent Patient, Study, and/or Series level metadata elements between the sourceImageSet and destinationImageSet.
    /// </summary>
    public bool? Force { get; init; }

    /// <summary>
    /// Providing this parameter will configure the CopyImageSet operation to promote the given image set to the primary DICOM hierarchy. If successful, a new primary image set ID will be returned as the destination image set.
    /// </summary>
    public bool? PromoteToPrimary { get; init; }

    public CopyImageSetInformation? Body { get; init; }
}
