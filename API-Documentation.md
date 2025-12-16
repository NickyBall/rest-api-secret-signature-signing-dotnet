# Signature Security API Documentation

## Overview

This API uses HMAC-SHA256 signature-based authentication to secure requests. Each request must include:
- `X-Api-Key`: Your API key
- `X-Timestamp`: Unix timestamp (seconds since epoch)
- `X-Signature`: HMAC-SHA256 signature of the request

## Configuration

Default API credentials (from `appsettings.json`):
- **API Key**: `client-123`
- **Secret Key**: `your-secret-key-here-change-in-production`

## Signature Generation

The signature is generated using HMAC-SHA256 with the following string:

```
{HTTP_METHOD}\n{PATH}\n{TIMESTAMP}\n{BODY}
```

Example:
```
POST\n/api/orders\n1734364800\n{"productName":"Laptop","quantity":2,"price":999.99}
```

## API Endpoint

### Create Order

**POST** `/api/orders`

Creates a new order.

#### Request Headers
- `Content-Type`: `application/json`
- `X-Api-Key`: Your API key
- `X-Timestamp`: Current Unix timestamp
- `X-Signature`: HMAC-SHA256 signature

#### Request Body
```json
{
  "productName": "Laptop",
  "quantity": 2,
  "price": 999.99
}
```

#### Response (200 OK)
```json
{
  "orderId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "productName": "Laptop",
  "quantity": 2,
  "price": 999.99,
  "totalAmount": 1999.98,
  "createdAt": "2024-12-16T10:30:00Z",
  "status": "Pending"
}
```

---

## Testing with cURL

### Option 1: Manual Signature Generation (Bash Script)

Create a file `test-api.sh`:

```bash
#!/bin/bash

API_KEY="client-123"
SECRET_KEY="your-secret-key-here-change-in-production"
BASE_URL="https://localhost:5001"
TIMESTAMP=$(date +%s)

METHOD="POST"
PATH="/api/orders"
BODY='{"productName":"Laptop","quantity":2,"price":999.99}'

STRING_TO_SIGN="${METHOD}\n${PATH}\n${TIMESTAMP}\n${BODY}"

SIGNATURE=$(echo -n -e "${STRING_TO_SIGN}" | openssl dgst -sha256 -hmac "${SECRET_KEY}" | awk '{print $2}')

echo "Timestamp: ${TIMESTAMP}"
echo "String to sign: ${STRING_TO_SIGN}"
echo "Signature: ${SIGNATURE}"
echo ""
echo "Making request..."
echo ""

curl -k -X POST "${BASE_URL}${PATH}" \
  -H "Content-Type: application/json" \
  -H "X-Api-Key: ${API_KEY}" \
  -H "X-Timestamp: ${TIMESTAMP}" \
  -H "X-Signature: ${SIGNATURE}" \
  -d "${BODY}" \
  -v
```

Make it executable and run:
```bash
chmod +x test-api.sh
./test-api.sh
```

### Option 2: Direct cURL with Pre-calculated Values

```bash
# Step 1: Set variables
API_KEY="client-123"
SECRET_KEY="your-secret-key-here-change-in-production"
TIMESTAMP=$(date +%s)
BODY='{"productName":"Laptop","quantity":2,"price":999.99}'

# Step 2: Generate signature
STRING_TO_SIGN="POST\n/api/orders\n${TIMESTAMP}\n${BODY}"
SIGNATURE=$(echo -n -e "${STRING_TO_SIGN}" | openssl dgst -sha256 -hmac "${SECRET_KEY}" | awk '{print $2}')

# Step 3: Make request
curl -k -X POST "https://localhost:5001/api/orders" \
  -H "Content-Type: application/json" \
  -H "X-Api-Key: ${API_KEY}" \
  -H "X-Timestamp: ${TIMESTAMP}" \
  -H "X-Signature: ${SIGNATURE}" \
  -d "${BODY}"
```

---

## Testing with Postman

### Step 1: Create a New Request

1. Create a new POST request
2. URL: `https://localhost:5001/api/orders`
3. Body (raw JSON):
```json
{
  "productName": "Laptop",
  "quantity": 2,
  "price": 999.99
}
```

### Step 2: Set Up Environment Variables

Create a Postman environment with:
- `api_key`: `client-123`
- `secret_key`: `your-secret-key-here-change-in-production`
- `base_url`: `https://localhost:5001`

### Step 3: Add Pre-request Script

Go to the "Pre-request Script" tab and paste:

```javascript
const apiKey = pm.environment.get("api_key");
const secretKey = pm.environment.get("secret_key");

const timestamp = Math.floor(Date.now() / 1000).toString();

const method = pm.request.method;
const path = pm.request.url.getPath();
const body = pm.request.body.raw || "";

const stringToSign = `${method}\n${path}\n${timestamp}\n${body}`;

console.log("String to sign:", stringToSign);

const signature = CryptoJS.HmacSHA256(stringToSign, secretKey).toString(CryptoJS.enc.Hex);

console.log("Timestamp:", timestamp);
console.log("Signature:", signature);

pm.request.headers.add({
    key: "X-Api-Key",
    value: apiKey
});

pm.request.headers.add({
    key: "X-Timestamp",
    value: timestamp
});

pm.request.headers.add({
    key: "X-Signature",
    value: signature
});
```

### Step 4: Send the Request

Click "Send" - the pre-request script will automatically:
1. Generate the current timestamp
2. Build the string to sign
3. Calculate the HMAC-SHA256 signature
4. Add all required headers

### Debugging in Postman

Check the Postman Console (View → Show Postman Console) to see:
- String to sign
- Generated timestamp
- Calculated signature

---

## Running the API

### Step 1: Build and Run

```bash
cd /Users/nickyball/works/projects/SignatureSecurity
dotnet restore
dotnet build
dotnet run
```

### Step 2: Access the API

- **HTTP**: `http://localhost:5000`
- **HTTPS**: `https://localhost:5001`
- **Swagger**: `https://localhost:5001/swagger`

---

## Security Notes

1. **Timestamp Validation**: Requests with timestamps older than 5 minutes (300 seconds) are rejected
2. **HTTPS Only**: Always use HTTPS in production
3. **Secret Key**: Change the default secret key in `appsettings.json`
4. **Signature Replay**: The timestamp prevents replay attacks within the 5-minute window

## Error Responses

### 401 Unauthorized - Missing Headers
```json
{
  "error": "Missing X-Api-Key header"
}
```

### 401 Unauthorized - Invalid Signature
```json
{
  "error": "Invalid signature"
}
```

### 401 Unauthorized - Expired Request
```json
{
  "error": "Request expired. Timestamp too old or too far in future"
}
```

### 400 Bad Request - Validation Error
```json
{
  "error": "ProductName is required"
}
```

---

## Example Signature Calculation (Manual)

Given:
- Method: `POST`
- Path: `/api/orders`
- Timestamp: `1734364800`
- Body: `{"productName":"Laptop","quantity":2,"price":999.99}`
- Secret Key: `your-secret-key-here-change-in-production`

String to sign:
```
POST
/api/orders
1734364800
{"productName":"Laptop","quantity":2,"price":999.99}
```

Using OpenSSL:
```bash
echo -n -e 'POST\n/api/orders\n1734364800\n{"productName":"Laptop","quantity":2,"price":999.99}' | \
  openssl dgst -sha256 -hmac 'your-secret-key-here-change-in-production'
```

Result (example):
```
4f8b5c3e2a1d9f6e8b7c4a3e2f1d9c8b7a6f5e4d3c2b1a0f9e8d7c6b5a4f3e2d
```
