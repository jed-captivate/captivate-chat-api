/**
 * Simple test to observe TypeScript API flow
 */
const { CaptivateChatAPI } = require('./dist/captivate-chat-api');

const API_KEY = 'EZXMGC1-XZ949BB-GRR5QZQ-T4YYHSD';
const MODE = 'prod';
const TEST_USER_ID = 'test-user-' + Date.now();

async function simpleTest() {
    console.log('=== TypeScript API Flow Test ===\n');

    // Enable debug
    CaptivateChatAPI.setDebugMode(true);

    // Step 1: Connect
    console.log('STEP 1: Connecting...');
    const api = await CaptivateChatAPI.create(API_KEY, MODE);
    console.log('✓ Connected with socket_id:', api.getSocketId());
    console.log('');

    // Step 2: Create conversation (bot-first)
    console.log('STEP 2: Creating conversation with bot-first...');
    console.log('NOTE: Watch what happens during this call\n');

    const conversation = await api.createConversation(
        TEST_USER_ID,
        { name: 'Test User' },
        { test: true },
        'bot-first'
    );

    console.log('\n✓ createConversation() returned');
    console.log('  Conversation ID:', conversation.getConversationId());
    console.log('');

    // Step 3: Send a user message
    console.log('STEP 3: Sending user message...');
    console.log('NOTE: Watch the HTTP response\n');

    await conversation.sendMessage({ type: 'text', text: 'Hello!' });

    console.log('\n✓ sendMessage() returned');
    console.log('');

    // Wait a bit to see if any WebSocket messages arrive
    console.log('STEP 4: Waiting 5 seconds for any WebSocket messages...');
    await new Promise(resolve => setTimeout(resolve, 5000));

    console.log('\n=== Test Complete ===');

    if (api.getSocket()) {
        api.getSocket().close();
    }

    process.exit(0);
}

simpleTest().catch(err => {
    console.error('Error:', err);
    process.exit(1);
});
