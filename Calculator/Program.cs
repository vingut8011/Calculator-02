using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace CompanyTools.CalculatorApp
{
    /// <summary>
    /// Vincent Y. Gutierrez
    /// Date: 2025-11-02
    /// Assignment: Week 5 Final Calculator Project
    /// Description: Console calculator that supports +, -, *, / across multiple inputs,
    /// two-decimal formatting, exception handling, and a 10-slot memory feature.
    /// </summary>
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            AppController app = new AppController();
            app.Run();
        }
    }

    /// <summary>
    /// Orchestrates UI loop and user flows.
    /// </summary>
    internal sealed class AppController
    {
        private readonly CalcEngine _engine = new();
        private readonly MemoryStore _memory = new(10);

        public void Run()
        {
            while (true)
            {
                PrintHeader();
                PrintMenu();
                Console.Write("\nSelect an option: ");
                string? choice = Console.ReadLine()?.Trim().ToUpperInvariant();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            DoOperation(MathOp.Add);
                            break;
                        case "2":
                            DoOperation(MathOp.Subtract);
                            break;
                        case "3":
                            DoOperation(MathOp.Multiply);
                            break;
                        case "4":
                            DoOperation(MathOp.Divide);
                            break;
                        case "M":
                            MemoryMenu();
                            break;
                        case "Q":
                            Console.WriteLine("\nGoodbye!");
                            return;
                        default:
                            Console.WriteLine("Invalid option. Try again.");
                            Pause();
                            break;
                    }
                }
                catch (DivideByZeroException)
                {
                    Console.WriteLine("\nError: Division by zero is not allowed.");
                    Pause();
                }
                catch (FormatException)
                {
                    Console.WriteLine("\nError: One or more inputs were not valid numbers.");
                    Pause();
                }
                catch (OverflowException)
                {
                    Console.WriteLine("\nError: One or more inputs were too large/small.");
                    Pause();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nUnexpected error: {ex.Message}");
                    Pause();
                }
            }
        }

        private void DoOperation(MathOp op)
        {
            Console.WriteLine();
            Console.WriteLine("Enter numbers separated by spaces (e.g., 5 6 12 3 21):");
            Console.Write("> ");
            var raw = Console.ReadLine() ?? string.Empty;

            double[] values = InputParser.ParseNumbers(raw);
            if (values.Length == 0)
            {
                Console.WriteLine("No numbers provided.");
                Pause();
                return;
            }

            double result = _engine.Compute(op, values);
            Console.WriteLine($"\nResult: {result:F2}");

            // Offer to store in memory
            Console.Write("\nStore result in memory? (Y/N): ");
            var ans = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
            if (ans == "Y")
            {
                int index = AskMemoryIndex();
                _memory.Store(index, result);
                Console.WriteLine($"Stored {result:F2} in M[{index}].");
            }

            Pause();
        }

        private void MemoryMenu()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("=== Memory ===");
                PrintMemory();
                Console.WriteLine("[S] Store  [R] Recall  [C] Clear Slot  [A] Clear All  [B] Back");
                Console.Write("Choose: ");
                var choice = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();

                switch (choice)
                {
                    case "S":
                        // Store a number into a slot
                        Console.Write("Enter a number to store: ");
                        string raw = Console.ReadLine() ?? "";
                        double val = InputParser.ParseSingle(raw);
                        int idx = AskMemoryIndex();
                        _memory.Store(idx, val);
                        Console.WriteLine($"Stored {val:F2} in M[{idx}].");
                        Pause();
                        break;

                    case "R":
                        // Recall a slot and optionally use in an operation
                        int rIdx = AskMemoryIndex();
                        if (_memory.TryRecall(rIdx, out double recalled))
                        {
                            Console.WriteLine($"M[{rIdx}] = {recalled:F2}");
                            Console.Write("Append to a new operation input line? (Y/N): ");
                            var y = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
                            if (y == "Y")
                            {
                                Console.Write("Enter other numbers (optional): ");
                                var extra = Console.ReadLine() ?? "";
                                var nums = new List<double> { recalled };
                                if (!string.IsNullOrWhiteSpace(extra))
                                    nums.AddRange(InputParser.ParseNumbers(extra));

                                var op = AskOperation();
                                double result = _engine.Compute(op, nums.ToArray());
                                Console.WriteLine($"\nResult: {result:F2}");
                            }
                        }
                        else
                        {
                            Console.WriteLine($"M[{rIdx}] is empty.");
                        }
                        Pause();
                        break;

                    case "C":
                        int cIdx = AskMemoryIndex();
                        _memory.Clear(cIdx);
                        Console.WriteLine($"Cleared M[{cIdx}].");
                        Pause();
                        break;

                    case "A":
                        _memory.ClearAll();
                        Console.WriteLine("Cleared all memory slots.");
                        Pause();
                        break;

                    case "B":
                        return;

                    default:
                        Console.WriteLine("Invalid option.");
                        Pause();
                        break;
                }
            }
        }

        private static int AskMemoryIndex()
        {
            while (true)
            {
                Console.Write("Choose memory slot [0-9]: ");
                string? raw = Console.ReadLine();
                if (int.TryParse(raw, out int idx) && idx >= 0 && idx <= 9)
                    return idx;

                Console.WriteLine("Invalid slot. Enter a number 0–9.");
            }
        }

        private static MathOp AskOperation()
        {
            Console.WriteLine("\nSelect operation: [1] Add  [2] Subtract  [3] Multiply  [4] Divide");
            while (true)
            {
                Console.Write("Op: ");
                var s = (Console.ReadLine() ?? "").Trim();
                switch (s)
                {
                    case "1": return MathOp.Add;
                    case "2": return MathOp.Subtract;
                    case "3": return MathOp.Multiply;
                    case "4": return MathOp.Divide;
                    default: Console.WriteLine("Invalid. Pick 1–4."); break;
                }
            }
        }

        private static void PrintHeader()
        {
            Console.Clear();
            Console.WriteLine("===============================================");
            Console.WriteLine("        Company Tools — Console Calculator     ");
            Console.WriteLine("===============================================");
        }

        private static void PrintMenu()
        {
            Console.WriteLine("[1] Add   [2] Subtract   [3] Multiply   [4] Divide");
            Console.WriteLine("[M] Memory   [Q] Quit");
        }

        private static void PrintMemory()
        {
            Console.WriteLine("Slots: M[0]..M[9]  (empty shown as --)");
            Console.WriteLine("--------------------------------------");
        }

        private static void Pause()
        {
            Console.Write("\nPress Enter to continue...");
            Console.ReadLine();
        }
    }

    /// <summary>
    /// Parses user input safely.
    /// </summary>
    internal static class InputParser
    {
        public static double[] ParseNumbers(string input)
        {
            var parts = (input ?? "")
                .Split(new[] { ' ', ',', ';', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            return parts.Select(ParseSingle).ToArray();
        }

        public static double ParseSingle(string token)
        {
            if (!double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
            {
                // Try current culture as a fallback (e.g., commas as decimals)
                if (!double.TryParse(token, NumberStyles.Float, CultureInfo.CurrentCulture, out value))
                    throw new FormatException($"'{token}' is not a valid number.");
            }
            return value;
        }
    }

    /// <summary>
    /// Encapsulates arithmetic operations and validation.
    /// </summary>
    internal sealed class CalcEngine
    {
        public double Compute(MathOp op, params double[] values)
        {
            if (values == null || values.Length == 0)
                throw new ArgumentException("No values provided.");

            return op switch
            {
                MathOp.Add => values.Sum(),
                MathOp.Subtract => values.Skip(1).Aggregate(values[0], (acc, v) => acc - v),
                MathOp.Multiply => values.Aggregate(1.0, (acc, v) => acc * v),
                MathOp.Divide => Divide(values),
                _ => throw new NotSupportedException("Unknown operation.")
            };
        }

        private static double Divide(double[] values)
        {
            double result = values[0];
            for (int i = 1; i < values.Length; i++)
            {
                if (values[i] == 0.0)
                    throw new DivideByZeroException();
                result /= values[i];
            }
            return result;
        }
    }

    internal enum MathOp { Add, Subtract, Multiply, Divide }

    /// <summary>
    /// Fixed-size 10-slot memory store (0–9).
    /// </summary>
    internal sealed class MemoryStore
    {
        private readonly double?[] _slots;

        public MemoryStore(int size)
        {
            if (size != 10) size = 10; // enforce spec
            _slots = new double?[size];
        }

        public void Store(int index, double value) => _slots[index] = value;

        public bool TryRecall(int index, out double value)
        {
            if (_slots[index].HasValue)
            {
                value = _slots[index]!.Value;
                return true;
            }
            value = default;
            return false;
        }

        public void Clear(int index) => _slots[index] = null;

        public void ClearAll()
        {
            for (int i = 0; i < _slots.Length; i++) _slots[i] = null;
        }
    }
}

