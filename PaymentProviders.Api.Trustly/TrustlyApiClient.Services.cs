using PaymentProviders.Api.Trustly.Services;
using PaymentProviders.Api.Trustly.Transport;

namespace PaymentProviders.Api.Trustly;

public sealed partial class TrustlyApiClient
{
    public AccountDataService AccountData { get; private set; } = null!;

    public AccountsService Accounts { get; private set; } = null!;

    public CountriesService Countries { get; private set; } = null!;

    public CustomersService Customers { get; private set; } = null!;

    public DisputesService Disputes { get; private set; } = null!;

    public IdentityService Identity { get; private set; } = null!;

    public PaymentProvidersService PaymentProviders { get; private set; } = null!;

    public PaymentsService Payments { get; private set; } = null!;

    public TransactionsService Transactions { get; private set; } = null!;

    private void CreateServices(TrustlyTransport transport)
    {
        AccountData = new AccountDataService(transport);
        Accounts = new AccountsService(transport);
        Countries = new CountriesService(transport);
        Customers = new CustomersService(transport);
        Disputes = new DisputesService(transport);
        Identity = new IdentityService(transport);
        PaymentProviders = new PaymentProvidersService(transport);
        Payments = new PaymentsService(transport);
        Transactions = new TransactionsService(transport);
    }
}
