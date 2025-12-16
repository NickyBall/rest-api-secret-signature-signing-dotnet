namespace SignatureSecurity.Services;

public class ApiKeyService : IApiKeyService
{
    private readonly IConfiguration _configuration;

    public ApiKeyService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string? GetSecretKey(string apiKey)
    {
        return _configuration[$"ApiKeys:{apiKey}"];
    }
}
