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
using System.Text.Json;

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

//var history = new List<ChatMessage>();
var systemPrompt =
    "Tu es un assistant IA expert en .NET, C#, architecture logicielle et IA. " +
    "Réponds clairement, simplement, avec exemples concrets.";
const int MaxHistoryMessages = 10;
const string HistoryFile = "history.json";

var history = LoadHistory();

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
    if (input.Equals("/history", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("\n--- Historique ---");

        foreach (var message in history)
            Console.WriteLine($"{message.Role} : {message.Text}");

        continue;
    }

    // Ajouter message utilisateur
    history.Add(new ChatMessage(ChatRole.User, input));

    var prompt = BuildPrompt(systemPrompt, history);
    var fullResponse = new StringBuilder();

    await foreach (var update in chatClient.GetStreamingResponseAsync(prompt))
    {
        Console.Write(update.Text);
        fullResponse.Append(update.Text);
    }
    // Appel IA avec contexte complet
    //var response = await chatClient.GetResponseAsync(prompt.ToString());

    //// Ajouter réponse IA
    //history.Add(new ChatMessage(ChatRole.Assistant, response.Text));

    //Console.WriteLine($"IA : {response.Text}");

    //IA : réponse qui s’affiche progressivement...
   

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

    SaveHistory(history);
}

static string BuildPrompt(string systemPrompt, List<ChatMessage> history)
{
    var prompt = new StringBuilder();

    prompt.AppendLine($"Instruction système : {systemPrompt}");
    prompt.AppendLine();
    prompt.AppendLine("Conversation :");

    foreach (var message in history)
    {
        prompt.AppendLine($"{message.Role} : {message.Text}");
    }

    prompt.AppendLine();
    prompt.AppendLine("Assistant :");

    return prompt.ToString();
}

static List<ChatMessage> LoadHistory()
{
    if (!File.Exists("history.json"))
        return new List<ChatMessage>();

    var json = File.ReadAllText("history.json");

    return JsonSerializer.Deserialize<List<ChatMessage>>(json)
           ?? new List<ChatMessage>();
}

static void SaveHistory(List<ChatMessage> history)
{
    var json = JsonSerializer.Serialize(history, new JsonSerializerOptions
    {
        WriteIndented = true
    });

    File.WriteAllText("history.json", json);
}