const { CaptivateChatFileManager } = require('./dist/captivate-chat-api');
const fs = require('fs');

async function testFileManager() {
    console.log('=== Testing CaptivateChatFileManager ===\n');

    try {
        // Create a test file
        const testFilePath = './test-file.txt';
        const testContent = 'This is a test file for CaptivateChatFileManager.\nIt has multiple lines.\nLine 3 here.';
        fs.writeFileSync(testFilePath, testContent);
        console.log('✓ Created test file:', testFilePath);
        console.log('');

        // Test 1: Create file manager with storage enabled (default)
        console.log('TEST 1: Create with storage enabled...');
        const fileBuffer = fs.readFileSync(testFilePath);
        const blob = new Blob([fileBuffer], { type: 'text/plain' });

        const fileManager1 = await CaptivateChatFileManager.create({
            file: blob,
            fileName: 'test-file.txt',
            fileType: 'text/plain',
            storage: true
        });

        console.log('✓ File manager created');
        console.log('Type:', fileManager1.type);
        console.log('Files count:', fileManager1.files.length);
        console.log('First file:');
        console.log('  - Filename:', fileManager1.getFilename());
        console.log('  - Type:', fileManager1.getFileType());
        console.log('  - Text length:', fileManager1.getTextContent().length);
        console.log('  - Text preview:', fileManager1.getTextContent().substring(0, 50) + '...');

        const firstFile = fileManager1.getFirstFile();
        if (firstFile.storage) {
            console.log('  - Storage info:');
            console.log('    - File key:', firstFile.storage.fileKey);
            console.log('    - Presigned URL length:', firstFile.storage.presignedUrl.length);
            console.log('    - Expires in:', firstFile.storage.expiresIn);
            console.log('    - File size:', firstFile.storage.fileSize);
            console.log('    - Processing time:', firstFile.storage.processingTime, 'ms');
        }
        console.log('');

        // Test 2: Create with storage disabled
        console.log('TEST 2: Create with storage disabled...');
        const fileManager2 = await CaptivateChatFileManager.create({
            file: blob,
            fileName: 'test-file-2.txt',
            fileType: 'text/plain',
            storage: false,
            url: 'https://example.com/test-file.txt'
        });

        console.log('✓ File manager created without storage');
        const file2 = fileManager2.getFirstFile();
        console.log('  - Has storage:', !!file2.storage);
        console.log('  - URL:', file2.url);
        console.log('  - Text extracted:', file2.textContent.text.length > 0);
        console.log('');

        // Test 3: Create single file object
        console.log('TEST 3: Create single file object...');
        const singleFile = await CaptivateChatFileManager.createFile({
            file: blob,
            fileName: 'single-file.txt',
            storage: true
        });

        console.log('✓ Single file object created');
        console.log('  - Filename:', singleFile.filename);
        console.log('  - Type:', singleFile.type);
        console.log('  - Has text content:', !!singleFile.textContent);
        console.log('  - Has storage:', !!singleFile.storage);
        console.log('');

        // Test 4: Create multiple files
        console.log('TEST 4: Create multiple files...');
        const file1Blob = new Blob(['File 1 content'], { type: 'text/plain' });
        const file2Blob = new Blob(['File 2 content with more text'], { type: 'text/plain' });

        const multiFileManager = await CaptivateChatFileManager.createMultiple({
            files: [file1Blob, file2Blob],
            storage: true
        });

        console.log('✓ Multiple files created');
        console.log('  - Total files:', multiFileManager.files.length);
        console.log('  - Length property:', multiFileManager.length);

        // Test iteration
        console.log('  - Iterating files:');
        for (const file of multiFileManager) {
            console.log(`    - ${file.filename}: ${file.textContent.text.substring(0, 20)}...`);
        }
        console.log('');

        // Test 5: Refresh secure URL (if we have storage)
        if (firstFile.storage) {
            console.log('TEST 5: Refresh secure URL...');
            const newUrl = await fileManager1.refreshSecureUrl(3600); // 1 hour
            console.log('✓ Secure URL refreshed');
            console.log('  - New URL length:', newUrl?.length || 0);
            console.log('  - URL starts with https:', newUrl?.startsWith('https://'));
            console.log('');
        }

        // Test 6: Get secure URL for a file key
        if (firstFile.storage) {
            console.log('TEST 6: Get secure URL by file key...');
            const secureUrl = await CaptivateChatFileManager.getSecureFileUrl(
                firstFile.storage.fileKey,
                7200 // 2 hours
            );
            console.log('✓ Secure URL retrieved');
            console.log('  - URL length:', secureUrl.length);
            console.log('  - URL starts with https:', secureUrl.startsWith('https://'));
            console.log('');
        }

        // Test 7: Array-like behavior
        console.log('TEST 7: Array-like behavior...');
        console.log('  - fileManager1[0] exists:', !!fileManager1[0]);
        console.log('  - fileManager1.length:', fileManager1.length);
        console.log('  - Can spread:', [...multiFileManager].length === 2);
        console.log('');

        // Test 8: toFilesArray method
        console.log('TEST 8: toFilesArray method...');
        const filesArray = fileManager1.toFilesArray();
        console.log('  - Array returned:', Array.isArray(filesArray));
        console.log('  - Array length:', filesArray.length);
        console.log('');

        // Clean up
        fs.unlinkSync(testFilePath);
        console.log('✓ Cleaned up test file');
        console.log('');

        console.log('=== All File Manager Tests Passed! ===');

    } catch (error) {
        console.error('ERROR:', error.message);
        console.error('Stack:', error.stack);

        // Clean up on error
        try {
            if (fs.existsSync('./test-file.txt')) {
                fs.unlinkSync('./test-file.txt');
            }
        } catch (e) {
            // Ignore cleanup errors
        }
    }
}

testFileManager();
