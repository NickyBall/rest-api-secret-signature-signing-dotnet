namespace SignatureSecurity.Services;

public interface IApiKeyService
{
    string? GetSecretKey(string apiKey);
}
