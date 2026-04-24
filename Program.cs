//using Microsoft.Agents.AI;
//using Microsoft.Extensions.AI;
//using OllamaSharp;

//Console.WriteLine("=== Chatbot LOCAL ===");


//IChatClient chatClient = new OllamaApiClient("http://localhost:11434", "llama3.2:1b");

//AIAgent agent = new ChatClientAgent(chatClient);

//AgentRunResponse response = await agent.RunAsync("What is the capital of France?");

//Console.WriteLine(response.Result);

//Console.WriteLine("---------");


using Microsoft.Extensions.AI;
using OllamaSharp;
using System.Text;

//Console.WriteLine("=== Chatbot LOCAL ===");

//var chatClient = new OllamaApiClient("http://localhost:11434", "llama3.2:1b");

//while (true)
//{
//    Console.Write("Tapez votre question : ");
//    var input = Console.ReadLine();

//    if (input == "exit")
//        break;

//    var response = await chatClient.GetResponseAsync(input);

//    Console.WriteLine($"IA : {response.Text}");
//    Console.WriteLine("---------");
//}

Console.WriteLine("=== Chatbot LOCAL (avec mémoire) ===");
var chatClient = new OllamaApiClient("http://localhost:11434", "llama3.2:1b");

var history = new List<ChatMessage>();

const int MaxHistoryMessages = 10;

while (true)
{
    Console.Write("Vous : ");
    var input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input))
        continue;

    if (input.Equals("/exit", StringComparison.OrdinalIgnoreCase))
        break;

    if (input.Equals("/clear", StringComparison.OrdinalIgnoreCase))
    {
        history.Clear();
        Console.WriteLine("Mémoire effacée !");
        continue;
    }

    // Ajouter message utilisateur
    history.Add(new ChatMessage(ChatRole.User, input));

    var prompt = new StringBuilder();
    prompt.AppendLine("Tu es un expert .NET.");

    foreach (var msg in history)
    {
        prompt.AppendLine($"{msg.Role}: {msg.Text}");
    }
    // Appel IA avec contexte complet
    //var response = await chatClient.GetResponseAsync(prompt.ToString());

    //// Ajouter réponse IA
    //history.Add(new ChatMessage(ChatRole.Assistant, response.Text));

    //Console.WriteLine($"IA : {response.Text}");

    //IA : réponse qui s’affiche progressivement...
    var fullResponse = new StringBuilder();

    await foreach (var update in chatClient.GetStreamingResponseAsync(prompt.ToString()))
    {
        Console.Write(update.Text);
        fullResponse.Append(update.Text);
    }

    Console.WriteLine();

    history.Add(new ChatMessage(ChatRole.Assistant, fullResponse.ToString()));

    if (history.Count > MaxHistoryMessages)
    {
        history = history
            .TakeLast(MaxHistoryMessages)
            .ToList();
    }
}