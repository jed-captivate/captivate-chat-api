using Vienna.Examples;

Console.WriteLine("╔══════════════════════════════════════════════════════╗");
Console.WriteLine("║    Captivate Chat SDK - .NET Examples               ║");
Console.WriteLine("╚══════════════════════════════════════════════════════╝\n");

Console.WriteLine("Available Examples (by API):");
Console.WriteLine("1. CaptivateChatAPI - Connection and conversation management");
Console.WriteLine("2. Conversation - Messaging and events");
Console.WriteLine("3. CaptivateChatFileManager - File upload and management");
Console.WriteLine("4. CaptivateChatManager - Multiple API keys");
Console.WriteLine("0. Exit\n");

Console.Write("Select an example to run (0-4): ");
var choice = Console.ReadLine();

Console.WriteLine();

try
{
    switch (choice)
    {
        case "1":
            await CaptivateChatApiExample.RunAsync();
            break;
        case "2":
            await ConversationExample.RunAsync();
            break;
        case "3":
            await CaptivateChatFileManagerExample.RunAsync();
            break;
        case "4":
            await CaptivateChatManagerExample.RunAsync();
            break;
        case "0":
            Console.WriteLine("Goodbye!");
            return;
        default:
            Console.WriteLine("Invalid choice. Please run again and select 0-4.");
            break;
    }
}
catch (Exception ex)
{
    Console.WriteLine($"\n❌ Fatal Error: {ex.Message}");
    Console.WriteLine($"Stack Trace:\n{ex.StackTrace}");
}

Console.WriteLine("\n\nPress any key to exit...");
Console.ReadKey();
