using System;
using System.IO;
using System.IO.Pipes;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        string agentName = args[0];
        string pipeName = args[1];

        using var client = new NamedPipeClientStream(
            ".",
            pipeName,
            PipeDirection.InOut,
            PipeOptions.Asynchronous);

        await client.ConnectAsync();

        StreamReader reader = new StreamReader(client);
        StreamWriter writer = new StreamWriter(client)
        {
            AutoFlush = true
        };

        string? input = await reader.ReadLineAsync();

        if (input == null)
        {
            Console.WriteLine("No data received.");
            return;
        }

        int target = int.Parse(input);

        GuessingEngine engine = new GuessingEngine();

        int guess = await engine.GuessNumberAsync(target);

        await writer.WriteLineAsync(
            $"Agent {agentName} guessed the number {target}");
    }
}