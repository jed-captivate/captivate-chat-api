/**
 * Test to see transcript structure
 */
const { CaptivateChatAPI } = require('./dist/captivate-chat-api');

const API_KEY = 'EZXMGC1-XZ949BB-GRR5QZQ-T4YYHSD';
const MODE = 'prod';

async function testTranscript() {
    console.log('=== Testing Transcript Structure ===\n');

    CaptivateChatAPI.setDebugMode(false);

    const api = await CaptivateChatAPI.create(API_KEY, MODE);
    console.log('✓ Connected');

    const userId = 'test-user-' + Date.now();
    const conversation = await api.createConversation(userId, {}, {}, 'bot-first');
    console.log('✓ Conversation created:', conversation.getConversationId());

    // Wait a bit for bot response
    await new Promise(resolve => setTimeout(resolve, 3000));

    // Send a message
    await conversation.sendMessage({ type: 'text', text: 'Hello from transcript test!' });
    console.log('✓ Message sent');

    // Wait for response
    await new Promise(resolve => setTimeout(resolve, 3000));

    // Get transcript
    const transcript = await conversation.getTranscript();
    console.log('\n=== TRANSCRIPT ===');
    console.log(JSON.stringify(transcript, null, 2));

    if (api.getSocket()) {
        api.getSocket().close();
    }

    process.exit(0);
}

testTranscript().catch(err => {
    console.error('Error:', err);
    process.exit(1);
});
