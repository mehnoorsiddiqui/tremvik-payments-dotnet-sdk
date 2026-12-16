using System.Net.Http;
using TremvikPaymentsApi.Api;
using TremvikPaymentsApi.Core;
using TremvikPaymentsApi.Core.Configuration;
using TremvikPaymentsApi.Core.Logging;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi;

/// <summary>
/// The Tremvik Payments API covers accounts, payment methods, card and bank payments, refunds, disputes and payouts. Requests and responses are JSON over HTTPS; errors use standard HTTP status codes.
/// </summary>
public sealed class TremvikPaymentsApiClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public TremvikPaymentsApiClient(HttpClient httpClient, TremvikPaymentsApiClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "TremvikPaymentsApiClient/2.0.0 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2.0.0"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("TREMVIK_PAYMENTS_API_LOG"),
            "TremvikPaymentsApiClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options, _server, _rawClient);
    }

    public AccountReaderApps AccountReaderApps => field ??= new AccountReaderApps(_rawClient, _server, _auth);

    public Accounts Accounts => field ??= new Accounts(_rawClient, _server, _auth);

    public Adjustments Adjustments => field ??= new Adjustments(_rawClient, _server, _auth);

    public ApplePay ApplePay => field ??= new ApplePay(_rawClient, _server, _auth);

    public AugmentedAddress AugmentedAddress => field ??= new AugmentedAddress(_rawClient, _server, _auth);

    public AugmentedProfile AugmentedProfile => field ??= new AugmentedProfile(_rawClient, _server, _auth);

    public AuthenticationApi AuthenticationApi => field ??= new AuthenticationApi(_rawClient, _server, _auth);

    public Avatars Avatars => field ??= new Avatars(_rawClient, _server, _auth);

    public BankAccounts BankAccounts => field ??= new BankAccounts(_rawClient, _server, _auth);

    public Branding Branding => field ??= new Branding(_rawClient, _server, _auth);

    public CardProgramApi CardProgramApi => field ??= new CardProgramApi(_rawClient, _server, _auth);

    public Cards Cards => field ??= new Cards(_rawClient, _server, _auth);

    public DepositView DepositView => field ??= new DepositView(_rawClient, _server, _auth);

    public Disputes Disputes => field ??= new Disputes(_rawClient, _server, _auth);

    public EndToEndEncryption EndToEndEncryption => field ??= new EndToEndEncryption(_rawClient, _server, _auth);

    public Features Features => field ??= new Features(_rawClient, _server, _auth);

    public FeePlans FeePlans => field ??= new FeePlans(_rawClient, _server, _auth);

    public Files Files => field ??= new Files(_rawClient, _server, _auth);

    public GooglePay GooglePay => field ??= new GooglePay(_rawClient, _server, _auth);

    public Images Images => field ??= new Images(_rawClient, _server, _auth);

    public Industries Industries => field ??= new Industries(_rawClient, _server, _auth);

    public Institutions Institutions => field ??= new Institutions(_rawClient, _server, _auth);

    public Invoices Invoices => field ??= new Invoices(_rawClient, _server, _auth);

    public Onboarding Onboarding => field ??= new Onboarding(_rawClient, _server, _auth);

    public PaymentConfigApi PaymentConfigApi => field ??= new PaymentConfigApi(_rawClient, _server, _auth);

    public PaymentLinks PaymentLinks => field ??= new PaymentLinks(_rawClient, _server, _auth);

    public PaymentMethods PaymentMethods => field ??= new PaymentMethods(_rawClient, _server, _auth);

    public Payments Payments => field ??= new Payments(_rawClient, _server, _auth);

    public Ping Ping => field ??= new Ping(_rawClient, _server, _auth);

    public Principals Principals => field ??= new Principals(_rawClient, _server, _auth);

    public Products Products => field ??= new Products(_rawClient, _server, _auth);

    public PurseTransactions PurseTransactions => field ??= new PurseTransactions(_rawClient, _server, _auth);

    public Purses Purses => field ??= new Purses(_rawClient, _server, _auth);

    public ReaderApps ReaderApps => field ??= new ReaderApps(_rawClient, _server, _auth);

    public Receipts Receipts => field ??= new Receipts(_rawClient, _server, _auth);

    /// <summary>
    /// Refund a card payment in full or in part, and read its refunds. Refunds have their own client, separate from Payments.
    /// </summary>
    public Refunds Refunds => field ??= new Refunds(_rawClient, _server, _auth);

    public Remits Remits => field ??= new Remits(_rawClient, _server, _auth);

    public ResolutionLinks ResolutionLinks => field ??= new ResolutionLinks(_rawClient, _server, _auth);

    public Scheduling Scheduling => field ??= new Scheduling(_rawClient, _server, _auth);

    public SpendTransactions SpendTransactions => field ??= new SpendTransactions(_rawClient, _server, _auth);

    public Statements Statements => field ??= new Statements(_rawClient, _server, _auth);

    public Support Support => field ??= new Support(_rawClient, _server, _auth);

    public VettingApi VettingApi => field ??= new VettingApi(_rawClient, _server, _auth);

    public WebhooksApi WebhooksApi => field ??= new WebhooksApi(_rawClient, _server, _auth);
}
