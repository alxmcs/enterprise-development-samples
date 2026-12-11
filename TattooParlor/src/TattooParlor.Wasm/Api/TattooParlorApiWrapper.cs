namespace TattooParlor.Wasm.Api;

public class TattooParlorApiWrapper(IConfiguration configuration)
{
    private readonly TattooParlorClient _client = CreateClient(configuration);

    private static TattooParlorClient CreateClient(IConfiguration configuration)
    {
        var client = new TattooParlorClient(new HttpClient())
        {
            // В Blazor WASM синхронное чтение ответа через JsonTextReader не поддерживается,
            // поэтому ответы читаются строкой (ReadAsStringAsync)
            ReadResponseAsString = true
        };
        var serverUrl = configuration["services:tattooparlor-api:https:0"]
            ?? configuration["services:tattooparlor-api:http:0"]
            ?? configuration["OpenApi:ServerUrl"];
        if (!string.IsNullOrEmpty(serverUrl))
            client.BaseUrl = serverUrl;
        return client;
    }

    #region Customers
    public async Task<IList<CustomerDto>> GetAllCustomers() => [.. await _client.CustomerAllAsync()];
    public async Task<CustomerDto> GetCustomer(int id) => await _client.CustomerGETAsync(id);
    public async Task<CustomerDto> CreateCustomer(CustomerCreateUpdateDto newCustomer) => await _client.CustomerPOSTAsync(newCustomer);
    public async Task<CustomerDto> UpdateCustomer(int id, CustomerCreateUpdateDto newCustomer) => await _client.CustomerPUTAsync(id, newCustomer);
    public async Task DeleteCustomer(int id) => await _client.CustomerDELETEAsync(id);
    public async Task<IList<TattooSessionDto>> GetCustomerSessions(int id) => [.. await _client.SessionsAsync(id)];
    public async Task<IList<CustomerDto>> GetCustomersWithStyle(TattooStyle style) => [.. await _client.ByStyleAsync(style)];
    public async Task<IList<CustomerVisitsDto>> GetTop5CustomersByVisits(DateTime startDate, DateTime endDate) =>
        [.. await _client.TopByVisitsAsync(DateOnly.FromDateTime(startDate), DateOnly.FromDateTime(endDate))];
    #endregion

    #region TattooArtists
    public async Task<IList<TattooArtistDto>> GetAllTattooArtists() => [.. await _client.TattooArtistAllAsync()];
    public async Task<TattooArtistDto> GetTattooArtist(int id) => await _client.TattooArtistGETAsync(id);
    public async Task<TattooArtistDto> CreateTattooArtist(TattooArtistCreateUpdateDto newArtist) => await _client.TattooArtistPOSTAsync(newArtist);
    public async Task<TattooArtistDto> UpdateTattooArtist(int id, TattooArtistCreateUpdateDto newArtist) => await _client.TattooArtistPUTAsync(id, newArtist);
    public async Task DeleteTattooArtist(int id) => await _client.TattooArtistDELETEAsync(id);
    public async Task<IList<TattooSessionDto>> GetArtistSessions(int id) => [.. await _client.Sessions2Async(id)];
    public async Task<IList<TattooArtistDto>> GetArtistsWithStyle(TattooStyle style) => [.. await _client.ByStyle2Async(style)];
    public async Task<IList<TattooArtistRevenueDto>> GetTop5ArtistsByRevenue(DateTime startDate, DateTime endDate) =>
        [.. await _client.TopByRevenueAsync(DateOnly.FromDateTime(startDate), DateOnly.FromDateTime(endDate))];
    #endregion

    #region TattooSessions
    public async Task<IList<TattooSessionDto>> GetAllSessions() => [.. await _client.TattooSessionAllAsync()];
    public async Task<TattooSessionDto> GetSession(Guid id) => await _client.TattooSessionGETAsync(id);
    public async Task<TattooSessionDto> CreateSession(TattooSessionCreateUpdateDto newSession) => await _client.TattooSessionPOSTAsync(newSession);
    public async Task<TattooSessionDto> UpdateSession(Guid id, TattooSessionCreateUpdateDto newSession) => await _client.TattooSessionPUTAsync(id, newSession);
    public async Task DeleteSession(Guid id) => await _client.TattooSessionDELETEAsync(id);
    public async Task<IList<TattooSessionDto>> GetNonRefundableSessions() => [.. await _client.NonRefundableAsync()];
    public async Task<TattooSessionRange> GetCostRange(TattooStyle style) => await _client.CostRangeAsync(style);
    #endregion

    #region StylePricings
    public async Task<IList<StylePricingDto>> GetAllStylePricings() => [.. await _client.StylePricingAllAsync()];
    public async Task<StylePricingDto> GetStylePricing(int id) => await _client.StylePricingGETAsync(id);
    public async Task<StylePricingDto> CreateStylePricing(StylePricingCreateUpdateDto newPricing) => await _client.StylePricingPOSTAsync(newPricing);
    public async Task<StylePricingDto> UpdateStylePricing(int id, StylePricingCreateUpdateDto newPricing) => await _client.StylePricingPUTAsync(id, newPricing);
    public async Task DeleteStylePricing(int id) => await _client.StylePricingDELETEAsync(id);
    #endregion

    #region BodyZonePricings
    public async Task<IList<BodyZonePricingDto>> GetAllBodyZonePricings() => [.. await _client.BodyZonePricingAllAsync()];
    public async Task<BodyZonePricingDto> GetBodyZonePricing(int id) => await _client.BodyZonePricingGETAsync(id);
    public async Task<BodyZonePricingDto> CreateBodyZonePricing(BodyZonePricingCreateUpdateDto newPricing) => await _client.BodyZonePricingPOSTAsync(newPricing);
    public async Task<BodyZonePricingDto> UpdateBodyZonePricing(int id, BodyZonePricingCreateUpdateDto newPricing) => await _client.BodyZonePricingPUTAsync(id, newPricing);
    public async Task DeleteBodyZonePricing(int id) => await _client.BodyZonePricingDELETEAsync(id);
    #endregion
}
