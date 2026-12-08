using AmazonHealthimaging.Models.Enums;

namespace AmazonHealthimaging.Requests.ListDicomImportJobs;

/// <summary>
/// The inputs of the ListDicomImportJobsInvoke operation.
/// </summary>
public sealed record ListDicomImportJobsRequest
{
    /// <summary>
    /// The data store identifier.
    /// </summary>
    public required string DatastoreId { get; init; }

    /// <summary>
    /// The filters for listing import jobs based on status.
    /// </summary>
    public JobStatusListDicomImportJobs? JobStatus { get; init; }

    /// <summary>
    /// The pagination token used to request the list of import jobs on the next page.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The max results count. The upper bound is determined by load testing.
    /// </summary>
    public int? MaxResults { get; init; }
}
