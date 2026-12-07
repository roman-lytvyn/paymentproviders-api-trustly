using System;
using System.Net.Http;
using PaymentProviders.Api.Trustly.Services.Api;
using Refit;

namespace PaymentProviders.Api.Trustly.Transport;

internal sealed partial class TrustlyTransport
{
    internal ITrustlyAccountDataApi AccountDataApi { get; private set; } = null!;
    internal ITrustlyAccountsApi AccountsApi { get; private set; } = null!;
    internal ITrustlyCountriesApi CountriesApi { get; private set; } = null!;
    internal ITrustlyCustomersApi CustomersApi { get; private set; } = null!;
    internal ITrustlyDisputesApi DisputesApi { get; private set; } = null!;
    internal ITrustlyIdentityApi IdentityApi { get; private set; } = null!;
    internal ITrustlyPaymentProvidersApi PaymentProvidersApi { get; private set; } = null!;
    internal ITrustlyPaymentsApi PaymentsApi { get; private set; } = null!;
    internal ITrustlyTransactionsApi TransactionsApi { get; private set; } = null!;

    private void CreateApis(Func<string, HttpClient> client, RefitSettings refitSettings)
    {
        AccountDataApi = RestService.For<ITrustlyAccountDataApi>(client("default"), refitSettings);
        AccountsApi = RestService.For<ITrustlyAccountsApi>(client("default"), refitSettings);
        CountriesApi = RestService.For<ITrustlyCountriesApi>(client("default"), refitSettings);
        CustomersApi = RestService.For<ITrustlyCustomersApi>(client("default"), refitSettings);
        DisputesApi = RestService.For<ITrustlyDisputesApi>(client("default"), refitSettings);
        IdentityApi = RestService.For<ITrustlyIdentityApi>(client("default"), refitSettings);
        PaymentProvidersApi = RestService.For<ITrustlyPaymentProvidersApi>(client("default"), refitSettings);
        PaymentsApi = RestService.For<ITrustlyPaymentsApi>(client("default"), refitSettings);
        TransactionsApi = RestService.For<ITrustlyTransactionsApi>(client("default"), refitSettings);
    }
}
