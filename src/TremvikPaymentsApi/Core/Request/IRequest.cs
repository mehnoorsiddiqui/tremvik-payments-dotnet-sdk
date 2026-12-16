using System.Net.Http;

namespace TremvikPaymentsApi.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
