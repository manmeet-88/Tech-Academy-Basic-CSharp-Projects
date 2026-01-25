using System; // Gives access to basic system functions like Console

namespace PackageExpress
{
    class Program
    {
        static void Main(string[] args)
        {
            // Display welcome message as required
            Console.WriteLine("Welcome to Package Express. Please follow the instructions below.");

            // Ask the user to enter the package weight
            Console.WriteLine("Please enter the package weight:");
            int weight = Convert.ToInt32(Console.ReadLine());

            // Check if the package is too heavy
            if (weight > 50)
            {
                // Display error message and end the program
                Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day.");
                return;
            }

            // Ask the user to enter the package width
            Console.WriteLine("Please enter the package width:");
            int width = Convert.ToInt32(Console.ReadLine());

            // Ask the user to enter the package height
            Console.WriteLine("Please enter the package height:");
            int height = Convert.ToInt32(Console.ReadLine());

            // Ask the user to enter the package length
            Console.WriteLine("Please enter the package length:");
            int length = Convert.ToInt32(Console.ReadLine());

            // Calculate the total dimensions
            int dimensionTotal = width + height + length;

            // Check if the package dimensions are too large
            if (dimensionTotal > 50)
            {
                // Display error message and end the program
                Console.WriteLine("Package too big to be shipped via Package Express.");
                return;
            }

            // Calculate the shipping quote
            // Multiply dimensions together, then multiply by weight, then divide by 100
            decimal quote = (width * height * length * weight) / 100m;

            // Display the final shipping quote formatted as currency
            Console.WriteLine($"Your estimated total for shipping this package is: ${quote:0.00}");

            // Thank the user
            Console.WriteLine("Thank you!");

            // Keep the console window open until the user presses Enter
            Console.ReadLine();
        }
    }
}
