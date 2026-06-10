const { CaptivateChatManager } = require('./dist/captivate-chat-api');

const API_KEY_1 = 'EZXMGC1-XZ949BB-GRR5QZQ-T4YYHSD';
const API_KEY_2 = '6YJ2VXD-18NM244-MAJD2NW-7PVR0DW';

async function testManager() {
    console.log('=== Testing CaptivateChatManager ===\n');

    try {
        // Test 1: Create manager with multiple API keys
        console.log('TEST 1: Creating manager with 2 API keys...');
        const manager = await CaptivateChatManager.create([API_KEY_1, API_KEY_2], 'prod');
        console.log('✓ Manager created successfully');
        console.log('API instances:', Object.keys(manager.apiInstances).length);
        console.log('');

        // Test 2: Get individual API instance
        console.log('TEST 2: Getting individual API instance...');
        const api1 = manager.getApiInstance(API_KEY_1);
        console.log('✓ Retrieved API instance for key 1');
        console.log('API instance exists:', !!api1);
        console.log('Socket ID:', api1.getSocket()?.socketId || 'not available');
        console.log('');

        // Test 3: Create conversation with first API key
        console.log('TEST 3: Creating conversation with first API key...');
        const testUserId = `test-manager-${Date.now()}`;
        const conversation = await api1.createConversation({
            userId: testUserId,
            userBasicInfo: { name: 'Manager Test User' },
            metadata: { test: 'manager-test' },
            botFirst: true
        });
        console.log('✓ Conversation created:', conversation.conversationId);
        console.log('');

        // Wait a bit for bot response
        console.log('Waiting 3 seconds for bot response...');
        await new Promise(resolve => setTimeout(resolve, 3000));
        console.log('');

        // Test 4: Get user conversations with multi-key support
        console.log('TEST 4: Getting user conversations (multi-key)...');
        const result = await manager.getUserConversations({
            userId: testUserId,
            apiKeys: [API_KEY_1, API_KEY_2]
        });

        console.log('✓ Retrieved conversations');
        console.log('Total conversations:', result.conversations.length);
        console.log('Pagination:', result.pagination);

        if (result.conversations.length > 0) {
            const firstConv = result.conversations[0];
            console.log('\nFirst conversation:');
            console.log('  - ID:', firstConv.conversationId);
            console.log('  - API Key:', firstConv.apiKey);
            console.log('  - Has socket:', !!firstConv.socket);
            console.log('  - Metadata:', firstConv.metadata);
        }
        console.log('');

        // Test 5: Get conversations with single API key
        console.log('TEST 5: Getting user conversations (single key)...');
        const result2 = await manager.getUserConversations({
            userId: testUserId,
            apiKeys: [API_KEY_1]
        });
        console.log('✓ Retrieved conversations for single key');
        console.log('Total conversations:', result2.conversations.length);
        console.log('');

        // Test 6: Get conversations without specifying keys (defaults to all)
        console.log('TEST 6: Getting user conversations (all keys)...');
        const result3 = await manager.getUserConversations({
            userId: testUserId
        });
        console.log('✓ Retrieved conversations for all keys');
        console.log('Total conversations:', result3.conversations.length);
        console.log('');

        console.log('=== All Manager Tests Passed! ===');

    } catch (error) {
        console.error('ERROR:', error.message);
        console.error('Stack:', error.stack);
    }
}

testManager();
