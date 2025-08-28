internal class Program
{
    private static void Main(string[] args)
    {
        while (true)
        {
            Console.Write("How many numbers would you like to store in an array? ");
            if (int.TryParse(Console.ReadLine(), out int n) && n > 0)
            {
                int[] arr = new int[n];
                while (true)
                {
                    Console.WriteLine($"\nInput {n} elements in the array:");
                    for (int i = 0; i < n; i++)
                    {
                        Console.Write($"Element {i + 1}: ");
                        if (!int.TryParse(Console.ReadLine(), out arr[i]))
                        {
                            Console.WriteLine("Invalid input. Please enter an integer.");
                            i--; // Decrement i to repeat this iteration
                            continue;
                        } else
                        {
                            continue;
                        }
                    }
                    Console.Write("\nOriginal values of array: ");
                    foreach (int num in arr)
                    {
                        Console.Write($"{num}   ");
                    }

                    Console.Write("\n\nReverse order: ");
                    for (int h = n - 1; h >= 0; h--)
                    {
                        Console.Write($"{arr[h]}  ");
                    }
                    Console.WriteLine();
                }
                break;
            }
            else
            {
                Console.WriteLine("Please enter a valid positive integer.");
            }
        }
    }
}
