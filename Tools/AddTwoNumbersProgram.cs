using System;
using Serilog;

namespace gorgai_mcp.Tools
{
    public static class AddTwoNumbersProgram
    {
        public static int Add(int input1, int input2)
        {
            Log.Information($"Adding {input1} and {input2}");
            return input1 + input2;
        }

        public static void Main(string[] args)
        {
            Log.Logger = new LoggerConfiguration()
                .WriteTo.Console()
                .CreateLogger();

            if (args.Length < 2)
            {
                Log.Error("Please provide two integer arguments.");
                Console.WriteLine("Usage: AddTwoNumbers <input1> <input2>");
                return;
            }

            if (int.TryParse(args[0], out int input1) && int.TryParse(args[1], out int input2))
            {
                int sum = Add(input1, input2);
                Log.Information($"Result: {sum}");
                Console.WriteLine($"Sum: {sum}");
            }
            else
            {
                Log.Error("Invalid input. Please provide two integers.");
                Console.WriteLine("Invalid input. Please provide two integers.");
            }
        }
    }
}
