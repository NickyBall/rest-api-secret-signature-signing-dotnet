# Signature Security API

A .NET 8 REST API demonstrating HMAC-SHA256 signature-based request authentication.

## Features

- HMAC-SHA256 signature validation for all POST requests
- Timestamp-based replay attack prevention (5-minute window)
- API key management via configuration
- Comprehensive error handling and logging
- Swagger/OpenAPI documentation

## Prerequisites

- .NET 8 SDK
- bash (for test scripts)
- curl or Postman (for testing)

## Quick Start

### 1. Build and Run

```bash
dotnet restore
dotnet build
dotnet run
```

The API will be available at:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`
- Swagger UI: `https://localhost:5001/swagger`

### 2. Test the API

#### Using the Test Script

```bash
chmod +x test-api.sh
./test-api.sh
```

#### Using curl manually

See [API-Documentation.md](API-Documentation.md) for detailed curl examples.

#### Using Postman

See [API-Documentation.md](API-Documentation.md) for Postman setup with pre-request script.

## Project Structure

```
SignatureSecurity/
├── Controllers/
│   └── OrdersController.cs          # API endpoint
├── Middleware/
│   └── SignatureValidationMiddleware.cs  # Signature validation logic
├── Models/
│   ├── CreateOrderRequest.cs        # Request DTO
│   └── CreateOrderResponse.cs       # Response DTO
├── Services/
│   ├── IApiKeyService.cs            # API key service interface
│   └── ApiKeyService.cs             # API key management
├── Program.cs                        # Application entry point
├── appsettings.json                 # Configuration (API keys)
├── API-Documentation.md             # Detailed API documentation
└── test-api.sh                      # Test script
```

## How It Works

### Signature Generation

1. Construct the string to sign:
   ```
   {HTTP_METHOD}\n{PATH}\n{TIMESTAMP}\n{BODY}
   ```

2. Compute HMAC-SHA256:
   ```
   HMAC-SHA256(stringToSign, secretKey)
   ```

3. Convert to lowercase hex string

### Request Validation

The middleware validates:
1. Required headers presence (`X-Api-Key`, `X-Timestamp`, `X-Signature`)
2. API key validity
3. Timestamp freshness (within 5 minutes)
4. Signature correctness

## Configuration

Edit `appsettings.json` to manage API keys:

```json
{
  "ApiKeys": {
    "client-123": "your-secret-key-here-change-in-production",
    "client-456": "another-secret-key"
  }
}
```

## Security Considerations

- **HTTPS Required**: Always use HTTPS in production
- **Secret Key Rotation**: Regularly rotate secret keys
- **Timestamp Window**: 5-minute window balances security and clock skew
- **Request Logging**: All authentication attempts are logged

## Documentation

For complete API documentation, examples, and Postman setup, see [API-Documentation.md](API-Documentation.md).

## Testing

Default test credentials:
- **API Key**: `client-123`
- **Secret Key**: `your-secret-key-here-change-in-production`

## License

MIT
