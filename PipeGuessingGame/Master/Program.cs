using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        int numberOfAgents = 2;

        if (args.Length > 0)
            int.TryParse(args[0], out numberOfAgents);

        int target = new Random().Next(1, 1001);

        Console.WriteLine($"Target number: {target}");
        Console.WriteLine();

        List<Task> tasks = new();

        bool winnerFound = false;
        object locker = new();

        for (int i = 1; i <= numberOfAgents; i++)
        {
            string pipeName = $"pipe{i}";

            Stopwatch sw = new Stopwatch();

            var server = new NamedPipeServerStream(
                pipeName,
                PipeDirection.InOut,
                1,
                PipeTransmissionMode.Byte,
                PipeOptions.Asynchronous);

            Process process = new Process();

            process.StartInfo.FileName = "dotnet";

            process.StartInfo.Arguments =
                $"Agent/bin/Debug/net10.0/Agent.dll {i} {pipeName}";

            process.Start();

            tasks.Add(
                HandleAgentAsync(
                    server,
                    target,
                    sw,
                    locker,
                    () => winnerFound,
                    () => winnerFound = true));
        }

        await Task.WhenAll(tasks);

        Console.WriteLine("\nAll agents finished.");
    }

    static async Task HandleAgentAsync(
        NamedPipeServerStream server,
        int target,
        Stopwatch stopwatch,
        object locker,
        Func<bool> winnerCheck,
        Action setWinner)
    {
        await server.WaitForConnectionAsync();

        stopwatch.Start();

        StreamWriter writer = new StreamWriter(server)
        {
            AutoFlush = true
        };

        StreamReader reader = new StreamReader(server);

        await writer.WriteLineAsync(target.ToString());

        string? result = await reader.ReadLineAsync();

        if (result == null)
        {
            Console.WriteLine("No response from agent.");
            return;
        }

        stopwatch.Stop();

        lock (locker)
        {
            Console.WriteLine(result);
            Console.WriteLine($"Time: {stopwatch.ElapsedMilliseconds} ms");

            if (!winnerCheck())
            {
                setWinner();

                Console.WriteLine();
                Console.WriteLine($"WINNER DETECTED -> {result}");
            }
        }

        server.Dispose();
    }
}