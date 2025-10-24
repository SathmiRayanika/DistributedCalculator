using Grpc.Net.Client;
using CalculatorServer;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CalculatorClient
{
    class Program
    {
        private static VectorClock clientClock = new VectorClock("Client");
        private static List<string> serverUrls = new List<string>
        {
            "https://localhost:5001",
            "https://localhost:5002",
            "https://localhost:5003"
        };

        static async Task Main(string[] args)
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════════════╗");
            Console.WriteLine("║     DISTRIBUTED CALCULATOR CLIENT              ║");
            Console.WriteLine("╚════════════════════════════════════════════════╝\n");

            Console.WriteLine("Available Servers:");
            foreach (var url in serverUrls)
            {
                Console.WriteLine($"  - {url}");
            }
            Console.WriteLine();

            while (true)
            {
                Console.WriteLine("\nSelect operation:");
                Console.WriteLine("  1. Square");
                Console.WriteLine("  2. Cube");
                Console.WriteLine("  3. SlowMultiply");
                Console.WriteLine("  4. Show Vector Clock");
                Console.WriteLine("  0. Exit");
                Console.Write("\nEnter choice: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        await PerformSquare();
                        break;
                    case "2":
                        await PerformCube();
                        break;
                    case "3":
                        await PerformSlowMultiply();
                        break;
                    case "4":
                        ShowVectorClock();
                        break;
                    case "0":
                        Console.WriteLine("\n👋 Goodbye!");
                        return;
                    default:
                        Console.WriteLine("\n⚠ Invalid choice. Please try again.");
                        break;
                }
            }
        }

        static async Task PerformSquare()
        {
            Console.Write("\nEnter a number to square: ");
            if (!int.TryParse(Console.ReadLine(), out int number))
            {
                Console.WriteLine("❌ Invalid number!");
                return;
            }

            Console.WriteLine($"\n🔢 Calculating {number}²...");
            await TryOperationWithFailover(async (client, request) =>
            {
                var response = await client.SquareAsync(request);
                return response;
            }, number);
        }

        static async Task PerformCube()
        {
            Console.Write("\nEnter a number to cube: ");
            if (!int.TryParse(Console.ReadLine(), out int number))
            {
                Console.WriteLine("❌ Invalid number!");
                return;
            }

            Console.WriteLine($"\n🔢 Calculating {number}³...");
            await TryOperationWithFailover(async (client, request) =>
            {
                var response = await client.CubeAsync(request);
                return response;
            }, number);
        }

        static async Task PerformSlowMultiply()
        {
            Console.Write("\nEnter first number: ");
            if (!int.TryParse(Console.ReadLine(), out int num1))
            {
                Console.WriteLine("❌ Invalid number!");
                return;
            }

            Console.Write("Enter second number: ");
            if (!int.TryParse(Console.ReadLine(), out int num2))
            {
                Console.WriteLine("❌ Invalid number!");
                return;
            }

            Console.WriteLine($"\n🔢 Calculating {num1} × {num2} (this will take 5+ seconds)...");
            
            foreach (var serverUrl in serverUrls)
            {
                try
                {
                    Console.WriteLine($"🔄 Trying server: {serverUrl}");
                    
                    var channel = GrpcChannel.ForAddress(serverUrl, new GrpcChannelOptions
                    {
                        HttpHandler = new System.Net.Http.HttpClientHandler
                        {
                            ServerCertificateCustomValidationCallback =
                                System.Net.Http.HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                        }
                    });

                    var client = new CalculatorService.CalculatorServiceClient(channel);

                    clientClock.SaveState();
                    clientClock.Increment();

                    var request = new MultiplyRequest 
                    { 
                        Number1 = num1,
                        Number2 = num2
                    };
                    
                    var clockCopy = clientClock.GetClockCopy();
                    foreach (var kvp in clockCopy)
                    {
                        request.VectorClock.Add(kvp.Key, kvp.Value);
                    }

                    Console.WriteLine($"⏳ Waiting for response (timeout: 15s)...");
                    
                    var cts = new System.Threading.CancellationTokenSource(TimeSpan.FromSeconds(15));
                    var response = await client.SlowMultiplyAsync(request, cancellationToken: cts.Token);

                    if (response.IsSuccess)
                    {
                        clientClock.Merge(response.UpdatedClock.ToDictionary(kvp => kvp.Key, kvp => kvp.Value));
                        Console.WriteLine($"✅ Result: {num1} × {num2} = {response.Result}");
                        Console.WriteLine($"📊 Vector Clock: {ClockToString(clientClock.GetClockCopy())}");
                        await channel.ShutdownAsync();
                        return;
                    }
                    else
                    {
                        Console.WriteLine($"❌ Server failed: {response.Message}");
                        clientClock.Rollback();
                    }

                    await channel.ShutdownAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠ Error: {ex.Message}");
                    clientClock.Rollback();
                }
            }

            Console.WriteLine("❌ All servers failed!");
        }

        static async Task TryOperationWithFailover(
            Func<CalculatorService.CalculatorServiceClient, CalculationRequest, Task<CalculationResponse>> operation,
            int number)
        {
            foreach (var serverUrl in serverUrls)
            {
                try
                {
                    Console.WriteLine($"🔄 Trying server: {serverUrl}");
                    
                    var channel = GrpcChannel.ForAddress(serverUrl, new GrpcChannelOptions
                    {
                        HttpHandler = new System.Net.Http.HttpClientHandler
                        {
                            ServerCertificateCustomValidationCallback =
                                System.Net.Http.HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                        }
                    });

                    var client = new CalculatorService.CalculatorServiceClient(channel);

                    clientClock.SaveState();
                    clientClock.Increment();

                    var request = new CalculationRequest { Number = number };
                    
                    var clockCopy = clientClock.GetClockCopy();
                    foreach (var kvp in clockCopy)
                    {
                        request.VectorClock.Add(kvp.Key, kvp.Value);
                    }

                    var cts = new System.Threading.CancellationTokenSource(TimeSpan.FromSeconds(10));
                    var response = await operation(client, request);

                    if (response.IsSuccess)
                    {
                        clientClock.Merge(response.UpdatedClock.ToDictionary(kvp => kvp.Key, kvp => kvp.Value));
                        Console.WriteLine($"✅ Result: {response.Result}");
                        Console.WriteLine($"📊 Vector Clock: {ClockToString(clientClock.GetClockCopy())}");
                        await channel.ShutdownAsync();
                        return;
                    }
                    else
                    {
                        Console.WriteLine($"❌ Server failed: {response.Message}");
                        clientClock.Rollback();
                    }

                    await channel.ShutdownAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠ Error: {ex.Message}");
                    clientClock.Rollback();
                }
            }

            Console.WriteLine("❌ All servers failed!");
        }

        static void ShowVectorClock()
        {
            Console.WriteLine("\n📊 Current Vector Clock:");
            var clock = clientClock.GetClockCopy();
            foreach (var kvp in clock.OrderBy(c => c.Key))
            {
                Console.WriteLine($"  {kvp.Key}: {kvp.Value}");
            }
        }

        static string ClockToString(Dictionary<string, int> clock)
        {
            return "{" + string.Join(", ", clock.OrderBy(kvp => kvp.Key)
                .Select(kvp => $"{kvp.Key}:{kvp.Value}")) + "}";
        }
    }
}