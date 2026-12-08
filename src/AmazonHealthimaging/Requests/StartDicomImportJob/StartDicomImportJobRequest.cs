using AmazonHealthimaging.Models;

namespace AmazonHealthimaging.Requests.StartDicomImportJob;

/// <summary>
/// The inputs of the StartDicomImportJobInvoke operation.
/// </summary>
public sealed record StartDicomImportJobRequest
{
    /// <summary>
    /// The data store identifier.
    /// </summary>
    public required string DatastoreId { get; init; }

    public StartDicomImportJobDatastoreRequest? Body { get; init; }
}
