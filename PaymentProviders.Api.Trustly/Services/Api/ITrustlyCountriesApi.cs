using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Trustly.Models;
using Refit;

namespace PaymentProviders.Api.Trustly.Services.Api;

internal interface ITrustlyCountriesApi
{
    [Get("/countries")]
    Task<ApiResponse<CountriesGetCountriesResponse200>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
