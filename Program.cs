namespace AddDigits
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter number");
            string number = Console.ReadLine();

            // Initialize the sum
            int sum = 0;

            // Loop through each character in the string
            for (int i = 0; i < number.Length; i++)
            {
                // Convert each character to its numeric value and add it to the sum
                int digit = int.Parse(number[i].ToString());
                sum += digit;
            }

            // Print the sum
            Console.WriteLine("Sum of digits: " + sum);
        }
    }

}
