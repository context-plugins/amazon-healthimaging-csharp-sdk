using AmazonHealthimaging.Models;

namespace AmazonHealthimaging.Requests.Datastore;

/// <summary>
/// The inputs of the UpdateImageSetMetadata operation.
/// </summary>
public sealed record UpdateImageSetMetadataRequest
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
    /// The latest image set version identifier.
    /// </summary>
    public required string LatestVersion { get; init; }

    /// <summary>
    /// Setting this flag will force the UpdateImageSetMetadata operation for the following attributes: Tag.StudyInstanceUID, Tag.SeriesInstanceUID, Tag.SOPInstanceUID, and Tag.StudyID Adding, removing, or updating private tags for an individual SOP Instance
    /// </summary>
    public bool? Force { get; init; }

    /// <summary>
    /// Flag to apply the metadata updates to all image sets in the same Study as the requested image set ID.
    /// </summary>
    public bool? IncludeStudyImageSets { get; init; }

    public MetadataUpdates? Body { get; init; }
}
