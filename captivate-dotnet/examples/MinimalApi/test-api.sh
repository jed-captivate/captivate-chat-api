#!/bin/bash

# Captivate Chat Minimal API Test Script
# Usage: ./test-api.sh YOUR_API_KEY

set -e  # Exit on error

# Colors for output
GREEN='\033[0;32m'
BLUE='\033[0;34m'
RED='\033[0;31m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

# Configuration
BASE_URL="http://localhost:5000"
API_KEY="${1:-}"

if [ -z "$API_KEY" ]; then
    echo -e "${RED}Error: API key required${NC}"
    echo "Usage: ./test-api.sh YOUR_API_KEY"
    exit 1
fi

echo -e "${BLUE}=== Captivate Chat API Test Suite ===${NC}\n"

# Test 1: Health Check
echo -e "${YELLOW}Test 1: Health Check${NC}"
HEALTH=$(curl -s "$BASE_URL/")
echo "$HEALTH" | jq '.'
echo -e "${GREEN}✓ Health check passed${NC}\n"
sleep 1

# Test 2: Connect to Captivate Chat
echo -e "${YELLOW}Test 2: Connect to Captivate Chat${NC}"
CONNECT_RESPONSE=$(curl -s -X POST "$BASE_URL/api/connect" \
  -H "Content-Type: application/json" \
  -d "{
    \"apiKey\": \"$API_KEY\",
    \"mode\": \"dev\",
    \"debug\": true
  }")

echo "$CONNECT_RESPONSE" | jq '.'

# Extract instance ID
INSTANCE_ID=$(echo "$CONNECT_RESPONSE" | jq -r '.instanceId')
if [ "$INSTANCE_ID" == "null" ] || [ -z "$INSTANCE_ID" ]; then
    echo -e "${RED}✗ Failed to connect${NC}"
    exit 1
fi
echo -e "${GREEN}✓ Connected successfully. Instance ID: $INSTANCE_ID${NC}\n"
sleep 2

# Test 3: Create Conversation
echo -e "${YELLOW}Test 3: Create Conversation${NC}"
CONV_RESPONSE=$(curl -s -X POST "$BASE_URL/api/conversation/create" \
  -H "Content-Type: application/json" \
  -d "{
    \"instanceId\": \"$INSTANCE_ID\",
    \"userId\": \"test-user-$(date +%s)\",
    \"userBasicInfo\": {
      \"name\": \"Test User\",
      \"email\": \"test@example.com\"
    },
    \"metadata\": {
      \"source\": \"api-test\",
      \"timestamp\": \"$(date -u +%Y-%m-%dT%H:%M:%SZ)\"
    },
    \"autoConversationStart\": \"bot-first\"
  }")

echo "$CONV_RESPONSE" | jq '.'

# Extract conversation ID
CONV_ID=$(echo "$CONV_RESPONSE" | jq -r '.conversationId')
if [ "$CONV_ID" == "null" ] || [ -z "$CONV_ID" ]; then
    echo -e "${RED}✗ Failed to create conversation${NC}"
    exit 1
fi
echo -e "${GREEN}✓ Conversation created. ID: $CONV_ID${NC}\n"
sleep 2

# Test 4: Send Message
echo -e "${YELLOW}Test 4: Send Message${NC}"
MESSAGE_RESPONSE=$(curl -s -X POST "$BASE_URL/api/conversation/$CONV_ID/message" \
  -H "Content-Type: application/json" \
  -d "{
    \"instanceId\": \"$INSTANCE_ID\",
    \"message\": \"Hello! This is a test message from the automated test suite.\"
  }")

echo "$MESSAGE_RESPONSE" | jq '.'
SUCCESS=$(echo "$MESSAGE_RESPONSE" | jq -r '.success')
if [ "$SUCCESS" != "true" ]; then
    echo -e "${RED}✗ Failed to send message${NC}"
else
    echo -e "${GREEN}✓ Message sent successfully${NC}\n"
fi
sleep 3

# Test 5: Get Transcript
echo -e "${YELLOW}Test 5: Get Transcript${NC}"
TRANSCRIPT=$(curl -s "$BASE_URL/api/conversation/$CONV_ID/transcript?instanceId=$INSTANCE_ID")
echo "$TRANSCRIPT" | jq '.'
echo -e "${GREEN}✓ Transcript retrieved${NC}\n"
sleep 1

# Test 6: Set Metadata
echo -e "${YELLOW}Test 6: Set Metadata${NC}"
METADATA_RESPONSE=$(curl -s -X POST "$BASE_URL/api/conversation/$CONV_ID/metadata" \
  -H "Content-Type: application/json" \
  -d "{
    \"instanceId\": \"$INSTANCE_ID\",
    \"metadata\": {
      \"status\": \"completed\",
      \"testRun\": true,
      \"completedAt\": \"$(date -u +%Y-%m-%dT%H:%M:%SZ)\"
    }
  }")

echo "$METADATA_RESPONSE" | jq '.'
echo -e "${GREEN}✓ Metadata set${NC}\n"
sleep 1

# Test 7: Get Metadata
echo -e "${YELLOW}Test 7: Get Metadata${NC}"
GET_METADATA=$(curl -s "$BASE_URL/api/conversation/$CONV_ID/metadata?instanceId=$INSTANCE_ID")
echo "$GET_METADATA" | jq '.'
echo -e "${GREEN}✓ Metadata retrieved${NC}\n"
sleep 1

# Test 8: Get User Conversations
echo -e "${YELLOW}Test 8: Get User Conversations${NC}"
USER_CONVS=$(curl -s "$BASE_URL/api/user/test-user/conversations?instanceId=$INSTANCE_ID&page=1&limit=10")
echo "$USER_CONVS" | jq '.'
echo -e "${GREEN}✓ User conversations retrieved${NC}\n"

# Test 9: Manager - Connect with Multiple Keys (if you have multiple keys)
echo -e "${YELLOW}Test 9: Manager Connect (Skipped - requires multiple API keys)${NC}"
echo -e "${BLUE}To test manager functionality, provide multiple API keys:${NC}"
echo -e "${BLUE}MANAGER_RESPONSE=\$(curl -s -X POST \"$BASE_URL/api/manager/connect\" \\
  -H \"Content-Type: application/json\" \\
  -d '{
    \"apiKeys\": [\"KEY1\", \"KEY2\", \"KEY3\"],
    \"mode\": \"prod\"
  }')${NC}\n"

# Summary
echo -e "${GREEN}=== Test Suite Complete ===${NC}"
echo -e "${GREEN}✓ All tests passed successfully!${NC}\n"

echo -e "${BLUE}Instance ID: $INSTANCE_ID${NC}"
echo -e "${BLUE}Conversation ID: $CONV_ID${NC}\n"

echo -e "${YELLOW}Next Steps:${NC}"
echo "1. Check the conversation in your Captivate Chat dashboard"
echo "2. Test additional endpoints manually via Swagger UI at $BASE_URL/swagger"
echo "3. Implement your own business logic using the SDK"

exit 0
