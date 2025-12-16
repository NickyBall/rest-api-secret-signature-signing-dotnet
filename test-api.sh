#!/bin/bash

# Configuration
API_KEY="client-123"
SECRET_KEY="your-secret-key-here-change-in-production"
BASE_URL="https://localhost:5001"

# Request details
METHOD="POST"
PATH="/api/orders"
TIMESTAMP=$(date +%s)
BODY='{"productName":"Laptop","quantity":2,"price":999.99}'

# Build string to sign
STRING_TO_SIGN="${METHOD}\n${PATH}\n${TIMESTAMP}\n${BODY}"

# Generate signature
SIGNATURE=$(echo -n -e "${STRING_TO_SIGN}" | openssl dgst -sha256 -hmac "${SECRET_KEY}" | awk '{print $2}')

# Display info
echo "========================================="
echo "  Signature Security API Test"
echo "========================================="
echo ""
echo "Configuration:"
echo "  API Key:     ${API_KEY}"
echo "  Endpoint:    ${BASE_URL}${PATH}"
echo "  Timestamp:   ${TIMESTAMP}"
echo ""
echo "String to sign:"
echo -e "  ${STRING_TO_SIGN}"
echo ""
echo "Generated signature:"
echo "  ${SIGNATURE}"
echo ""
echo "========================================="
echo "  Making Request..."
echo "========================================="
echo ""

# Make request
curl -k -X POST "${BASE_URL}${PATH}" \
  -H "Content-Type: application/json" \
  -H "X-Api-Key: ${API_KEY}" \
  -H "X-Timestamp: ${TIMESTAMP}" \
  -H "X-Signature: ${SIGNATURE}" \
  -d "${BODY}" \
  -w "\n\nHTTP Status: %{http_code}\n" \
  -s

echo ""
echo "========================================="
echo "  Request Complete"
echo "========================================="
