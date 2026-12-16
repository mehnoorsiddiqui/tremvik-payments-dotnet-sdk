using System.Threading;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
