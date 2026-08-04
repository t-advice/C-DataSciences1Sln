// See https://aka.ms/new-console-template for more information

using System;
using System.Diagnostics;
using System.IO;
using System.Text.Json;

namespace CSharpDataScience
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# Data Science: Number Analysis Engine ===");

            int[][] historyData = GetHistoricalData();

            // 1. Export data to JSON for Python interop
            string dataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data.json");
            string jsonString = JsonSerializer.Serialize(historyData);
            File.WriteAllText(dataPath, jsonString);

            // 2. Call Python script
            string pythonScriptPath = Path.Combine(Directory.GetCurrentDirectory(), "..\\..\\..\\PythonEngine\\analyze.py");

            ProcessStartInfo start = new ProcessStartInfo
            {
                FileName = "python",
                Arguments = $"\"{pythonScriptPath}\" \"{dataPath}\"",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using (Process process = Process.Start(start))
            {
                // Read streams
                string result = process.StandardOutput.ReadToEnd();
                string errors = process.StandardError.ReadToEnd();
                process.WaitForExit();

                if (!string.IsNullOrWhiteSpace(errors))
                {
                    Console.WriteLine($"Python Error: {errors}");
                    return;
                }

                if (string.IsNullOrWhiteSpace(result))
                {
                    Console.WriteLine("Error: Python process returned empty output.");
                    return;
                }

                // 3. Output Python Analytics in C# Console
                using JsonDocument doc = JsonDocument.Parse(result);
                var root = doc.RootElement;

                Console.WriteLine("\n--- Python Data Science Output ---");
                Console.WriteLine($"Historical Row Sum Average : {root.GetProperty("historical_mean_sum")}");
                Console.WriteLine($"Standard Deviation of Sums  : {root.GetProperty("historical_std_dev")}");
                Console.WriteLine($"Weighted Recommended Draw : {root.GetProperty("generated_prediction")}");
                Console.WriteLine($"Draw Sum                   : {root.GetProperty("prediction_sum")}");
            }
        }

        static int[][] GetHistoricalData()
        {
            return new int[][]
            {
                new int[] { 5, 19, 24, 25, 31 }, new int[] { 9, 30, 31, 34, 36 },
                new int[] { 16, 21, 23, 24, 25 }, new int[] { 2, 4, 10, 27, 35 },
                new int[] { 8, 17, 20, 24, 29 }, new int[] { 7, 9, 15, 26, 33 },
                new int[] { 11, 15, 28, 30, 32 }, new int[] { 4, 10, 26, 30, 32 },
                new int[] { 2, 6, 9, 20, 34 }, new int[] { 14, 17, 22, 27, 28 },
                new int[] { 3, 6, 11, 16, 25 }, new int[] { 3, 4, 14, 32, 36 },
                new int[] { 3, 13, 19, 25, 31 }, new int[] { 2, 14, 16, 17, 22 },
                new int[] { 22, 23, 25, 33, 36 }, new int[] { 6, 9, 14, 23, 24 },
                new int[] { 3, 12, 25, 28, 32 }, new int[] { 9, 10, 29, 31, 36 },
                new int[] { 3, 7, 19, 29, 34 }, new int[] { 12, 16, 26, 32, 35 },
                new int[] { 1, 13, 16, 18, 34 }, new int[] { 3, 10, 14, 21, 25 },
                new int[] { 10, 16, 23, 32, 34 }, new int[] { 2, 6, 11, 16, 31 },
                new int[] { 6, 20, 21, 28, 30 }, new int[] { 5, 16, 18, 20, 23 },
                new int[] { 10, 12, 13, 25, 30 }, new int[] { 4, 9, 29, 30, 31 },
                new int[] { 16, 17, 25, 28, 36 }, new int[] { 1, 7, 14, 17, 24 },
                new int[] { 2, 6, 7, 13, 27 }, new int[] { 4, 8, 18, 25, 30 },
                new int[] { 2, 3, 16, 21, 36 }, new int[] { 4, 8, 25, 30, 31 },
                new int[] { 2, 8, 20, 28, 34 }, new int[] { 9, 10, 14, 25, 28 },
                new int[] { 1, 3, 13, 20, 25 }, new int[] { 10, 11, 12, 17, 22 },
                new int[] { 5, 7, 19, 24, 35 }, new int[] { 11, 13, 19, 25, 33 },
                new int[] { 5, 7, 9, 31, 32 }
            };
        }
    }
}
