using System.Threading;
using System.Threading.Tasks;
using AmazonHealthimaging.Core.Models;

namespace AmazonHealthimaging.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
