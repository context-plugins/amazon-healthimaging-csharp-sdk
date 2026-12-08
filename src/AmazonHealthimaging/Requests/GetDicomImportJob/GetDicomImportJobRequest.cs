namespace AmazonHealthimaging.Requests.GetDicomImportJob;

/// <summary>
/// The inputs of the GetDicomImportJobInvoke operation.
/// </summary>
public sealed record GetDicomImportJobRequest
{
    /// <summary>
    /// The data store identifier.
    /// </summary>
    public required string DatastoreId { get; init; }

    /// <summary>
    /// The import job identifier.
    /// </summary>
    public required string JobId { get; init; }
}
