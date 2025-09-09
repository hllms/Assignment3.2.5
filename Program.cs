namespace Assignment3._2._5
{
    internal class Program
    {
        static int FindIndex(int[] array, int target)
        {
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] == target) 
                { 
                    return i;
                }
            }
            return -1;
        }
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>();

            Console.WriteLine("Enter numbers one by one. Press ENTER to stop.");
            while (true)
            {
                Console.WriteLine("Enter a number (or press Enter to exit)");
                string input = Console.ReadLine();

                if (string.IsNullOrEmpty(input))
                {
                    break;
                }

                if (int.TryParse(input, out int value))
                {
                    numbers.Add(value);
                }
                else
                {
                    Console.WriteLine("Invalid entry please try again.");
                }
            }
            Console.WriteLine("enter the number you are looking for");
            int target = Convert.ToInt32(Console.ReadLine());
            int index = FindIndex(numbers.ToArray(), target);
            if (index != -1)
            {
                Console.WriteLine($"{target} is at index {index}");
            }
            else
            {
                Console.WriteLine($"{target} not found in array.");
            }

        }
    }
}
