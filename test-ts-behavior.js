/**
 * Test script to understand TypeScript API behavior
 * Run with: node test-ts-behavior.js
 */

// Import required modules
const { CaptivateChatAPI } = require('./dist/captivate-chat-api');

// Configuration
const API_KEY = 'EZXMGC1-XZ949BB-GRR5QZQ-T4YYHSD';
const MODE = 'prod';
const TEST_USER_ID = 'test-user-' + Date.now();

async function testTypescriptBehavior() {
    console.log('=== Testing TypeScript CaptivateChatAPI Behavior ===\n');

    try {
        // Test 1: Create API instance and connect
        console.log('1. Creating API instance and connecting...');
        const api = await CaptivateChatAPI.create(API_KEY, MODE);
        console.log('   ✓ Connected successfully');
        console.log('   Socket ID:', api.getSocketId());
        console.log('   Socket Active:', api.isSocketActive());
        console.log('');

        // Test 2: Create conversation with bot-first
        console.log('2. Creating conversation with bot-first...');
        const startTime = Date.now();

        const conversation = await api.createConversation(
            TEST_USER_ID,
            { name: 'Test User' },
            { test: true },
            'bot-first'
        );

        const createDuration = Date.now() - startTime;
        console.log(`   ✓ Conversation created in ${createDuration}ms`);
        console.log('   Conversation ID:', conversation.getConversationId());
        console.log('');

        // Test 3: Wait for bot-first message
        console.log('3. Waiting for bot-first message...');
        const messagePromise = new Promise((resolve) => {
            const timeout = setTimeout(() => {
                resolve({ timeout: true });
            }, 15000);

            const handler = (message) => {
                clearTimeout(timeout);
                conversation.removeListener('MessageReceived', handler);
                resolve({ message, timeout: false });
            };

            conversation.addEventListener('MessageReceived', handler);
        });

        const result = await messagePromise;
        if (result.timeout) {
            console.log('   ✗ No message received after 15 seconds');
        } else {
            console.log('   ✓ Message received:', JSON.stringify(result.message, null, 2));
        }
        console.log('');

        // Test 4: Send user message
        console.log('4. Sending user message...');
        const sendStartTime = Date.now();

        await conversation.sendMessage({ type: 'text', text: 'Hello, this is a test message!' });

        const sendDuration = Date.now() - sendStartTime;
        console.log(`   ✓ Message sent in ${sendDuration}ms`);
        console.log('');

        // Test 5: Wait for bot response
        console.log('5. Waiting for bot response...');
        const responsePromise = new Promise((resolve) => {
            const timeout = setTimeout(() => {
                resolve({ timeout: true });
            }, 15000);

            const handler = (message) => {
                clearTimeout(timeout);
                conversation.removeListener('MessageReceived', handler);
                resolve({ message, timeout: false });
            };

            conversation.addEventListener('MessageReceived', handler);
        });

        const response = await responsePromise;
        if (response.timeout) {
            console.log('   ✗ No response received after 15 seconds');
        } else {
            console.log('   ✓ Response received:', JSON.stringify(response.message, null, 2));
        }
        console.log('');

        // Test 6: Get chat history
        console.log('6. Getting chat history...');
        const history = await conversation.getChatHistory();
        console.log(`   ✓ Retrieved ${history.length} messages`);
        console.log('   History:', JSON.stringify(history, null, 2));
        console.log('');

        console.log('=== All tests completed ===');

        // Close socket
        if (api.getSocket()) {
            api.getSocket().close();
        }

        process.exit(0);

    } catch (error) {
        console.error('Error during test:', error);
        process.exit(1);
    }
}

// Enable debug mode
CaptivateChatAPI.setDebugMode(true);

// Run tests
testTypescriptBehavior();
