using OllamaSharp;

class Program
{
    static async Task Main(string[] args)
    {
        var ollama = new OllamaApiClient("http://localhost:11434");

        ollama.SelectedModel = "llama3.2:1b";

        var chat = new Chat(ollama);

        var prompt = Console.ReadLine();

        await foreach (string answer in chat.SendAsync(prompt))
        {
            Console.Write(answer);
        }

        Console.WriteLine();
        Console.WriteLine("--");
    }
}