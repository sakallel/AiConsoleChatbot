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

Console.WriteLine("=== Chatbot LOCAL ===");

var chatClient = new OllamaApiClient("http://localhost:11434", "llama3.2:1b");

while (true)
{
    Console.Write("Tapez votre question : ");
    var input = Console.ReadLine();

    if (input == "exit")
        break;

    var response = await chatClient.GetResponseAsync(input);

    Console.WriteLine($"IA : {response.Text}");
    Console.WriteLine("---------");
}